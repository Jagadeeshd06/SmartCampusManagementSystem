using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SmartCampusSystem
{
    public class ComplaintRow
    {
        public int ComplaintId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Building { get; set; }
        public string Room { get; set; }
        public string PhotoUrl { get; set; }
        public string WorkProofUrl { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }      // Submitted / InReview / Resolved / Rejected
        public string Stage { get; set; }       // DeptInCharge / HOD / Principal / CE / Admin / Closed
        public DateTime CreatedAt { get; set; }
        public DateTime? AdminVerifiedAt { get; set; }
        public string SubmittedByName { get; set; }
        public int? Rating { get; set; }
    }

    public class StageHistoryRow
    {
        public string Stage { get; set; }
        public string Remarks { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string ActedByName { get; set; }   // null if not yet actioned by a specific person
        public bool IsOngoing { get; set; }        // true only for the most recent (current) row
    }

    /// <summary>
    /// All data access for the complaint approval + repair workflow:
    ///   Student submits -> Faculty (Dept in-charge) -> HOD -> Principal
    ///   -> CE (Chief Executor: tracks the process, uploads work-completion
    ///      proof, gives final operational approval)
    ///   -> Admin (final verification - "Verified / Completed") -> Closed.
    /// Every stage change writes a notification back to the student.
    /// Every stage change is an INSERT into MaintenanceRequests, never an
    /// UPDATE - so the complete history is always reconstructable.
    /// </summary>
    public static class ComplaintHelper
    {
        private static string ConnStr => ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        public static int CreateComplaint(int studentUserId, int categoryId, int? departmentId,
            string title, string description, string building, string room, string priority, string photoUrl)
        {
            using (var conn = new SqlConnection(ConnStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    var cmd = new SqlCommand(@"
                        INSERT INTO Complaints (UserId, CategoryId, DepartmentId, Title, Description, Building, Room, PhotoUrl, Priority, Status, CreatedAt)
                        OUTPUT INSERTED.ComplaintId
                        VALUES (@UserId, @CategoryId, @DepartmentId, @Title, @Description, @Building, @Room, @PhotoUrl, @Priority, 'Submitted', GETDATE())", conn, tx);
                    cmd.Parameters.AddWithValue("@UserId", studentUserId);
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@DepartmentId", (object)departmentId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Building", (object)building ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Room", (object)room ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhotoUrl", (object)photoUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Priority", priority ?? "Medium");
                    int complaintId = (int)cmd.ExecuteScalar();

                    var stageCmd = new SqlCommand(@"
                        INSERT INTO MaintenanceRequests (ComplaintId, AssignedToUserId, Stage, Remarks, UpdatedAt)
                        VALUES (@ComplaintId, NULL, 'DeptInCharge', 'Complaint submitted - awaiting department in-charge review', GETDATE())", conn, tx);
                    stageCmd.Parameters.AddWithValue("@ComplaintId", complaintId);
                    stageCmd.ExecuteNonQuery();

                    tx.Commit();
                    return complaintId;
                }
            }
        }

        // Complaints submitted by one student - used on the Student Dashboard
        public static List<ComplaintRow> GetComplaintsForStudent(int studentUserId)
        {
            return QueryComplaints("WHERE c.UserId = @UserId ORDER BY c.CreatedAt DESC",
                cmd => cmd.Parameters.AddWithValue("@UserId", studentUserId));
        }

        // The action queue for a given stage (only complaints currently AT that stage)
        public static List<ComplaintRow> GetQueueForStage(string stage, int? departmentId)
        {
            string sql = "WHERE mr.Stage = @Stage" + (departmentId.HasValue ? " AND c.DepartmentId = @DeptId" : "") + " ORDER BY c.CreatedAt ASC";
            return QueryComplaints(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Stage", stage);
                if (departmentId.HasValue) cmd.Parameters.AddWithValue("@DeptId", departmentId.Value);
            });
        }

        /// <summary>
        /// Full visibility list - EVERY complaint in scope, regardless of what
        /// stage it's currently at. This is what Faculty/HOD/Principal/CE/Admin
        /// dashboards show in their "All Complaints" tracking table, so every
        /// role can see a complaint from the moment it's submitted, not just
        /// when it reaches their action queue.
        /// Faculty/HOD are scoped to their department; Principal/CE/Admin see
        /// the whole college (pass departmentId: null).
        /// </summary>
        public static List<ComplaintRow> GetComplaintsInScope(int? departmentId)
        {
            string sql = departmentId.HasValue
                ? "WHERE c.DepartmentId = @DeptId ORDER BY c.CreatedAt DESC"
                : "ORDER BY c.CreatedAt DESC";
            return QueryComplaints(sql, cmd =>
            {
                if (departmentId.HasValue) cmd.Parameters.AddWithValue("@DeptId", departmentId.Value);
            });
        }

        public static List<ComplaintRow> GetAllComplaints()
        {
            return QueryComplaints("ORDER BY c.CreatedAt DESC", cmd => { });
        }

        public static ComplaintRow GetComplaintById(int complaintId)
        {
            var results = QueryComplaints("WHERE c.ComplaintId = @ComplaintId",
                cmd => cmd.Parameters.AddWithValue("@ComplaintId", complaintId));
            return results.Count > 0 ? results[0] : null;
        }

        private static List<ComplaintRow> QueryComplaints(string whereClause, Action<SqlCommand> bindParams)
        {
            var list = new List<ComplaintRow>();
            string sql = @"
                SELECT c.ComplaintId, c.UserId, c.Title, c.Description, cat.CategoryName, c.DepartmentId, d.DepartmentName,
                       c.Building, c.Room, c.PhotoUrl, c.WorkProofUrl, c.Priority, c.Status, mr.Stage,
                       c.CreatedAt, c.AdminVerifiedAt, u.FullName, c.Rating
                FROM Complaints c
                INNER JOIN ComplaintCategory cat ON c.CategoryId = cat.CategoryId
                LEFT JOIN Departments d ON c.DepartmentId = d.DepartmentId
                INNER JOIN Users u ON c.UserId = u.UserId
                INNER JOIN (
                    SELECT ComplaintId, Stage, ROW_NUMBER() OVER (PARTITION BY ComplaintId ORDER BY UpdatedAt DESC) rn
                    FROM MaintenanceRequests
                ) mr ON mr.ComplaintId = c.ComplaintId AND mr.rn = 1
                " + whereClause;

            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                bindParams(cmd);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ComplaintRow
                        {
                            ComplaintId = (int)reader["ComplaintId"],
                            UserId = (int)reader["UserId"],
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"] as string,
                            CategoryName = reader["CategoryName"].ToString(),
                            DepartmentId = reader["DepartmentId"] as int?,
                            DepartmentName = reader["DepartmentName"] as string,
                            Building = reader["Building"] as string,
                            Room = reader["Room"] as string,
                            PhotoUrl = reader["PhotoUrl"] as string,
                            WorkProofUrl = reader["WorkProofUrl"] as string,
                            Priority = reader["Priority"].ToString(),
                            Status = reader["Status"].ToString(),
                            Stage = reader["Stage"].ToString(),
                            CreatedAt = (DateTime)reader["CreatedAt"],
                            AdminVerifiedAt = reader["AdminVerifiedAt"] as DateTime?,
                            SubmittedByName = reader["FullName"].ToString(),
                            Rating = reader["Rating"] as int?
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Full stage-by-stage timeline for one complaint - every row already
        /// written (completed stages) plus the current/ongoing one, in
        /// chronological order. Deliberately shows nothing about stages that
        /// haven't happened yet, since we don't know who will action them.
        /// </summary>
        public static List<StageHistoryRow> GetStageHistory(int complaintId)
        {
            var list = new List<StageHistoryRow>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"
                SELECT mr.Stage, mr.Remarks, mr.UpdatedAt, u.FullName
                FROM MaintenanceRequests mr
                LEFT JOIN Users u ON mr.AssignedToUserId = u.UserId
                WHERE mr.ComplaintId = @ComplaintId
                ORDER BY mr.UpdatedAt ASC", conn))
            {
                cmd.Parameters.AddWithValue("@ComplaintId", complaintId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new StageHistoryRow
                        {
                            Stage = reader["Stage"].ToString(),
                            Remarks = reader["Remarks"] as string,
                            UpdatedAt = (DateTime)reader["UpdatedAt"],
                            ActedByName = reader["FullName"] as string
                        });
                    }
                }
            }
            if (list.Count > 0) list[list.Count - 1].IsOngoing = true;
            return list;
        }

        private static readonly Dictionary<string, string> NextStage = new Dictionary<string, string>
        {
            { "DeptInCharge", "HOD" },
            { "HOD", "Principal" },
            { "Principal", "CE" },
            { "CE", "Admin" },
            { "Admin", "Closed" },
        };

        /// <summary>
        /// Moves a complaint to the next stage in the chain, updates status text,
        /// and notifies the student. Called from Faculty/HOD/Principal/Admin
        /// dashboards. CE's forward action goes through UploadWorkProofAndAdvance
        /// instead, since that stage also attaches the completed-work photo.
        /// </summary>
        public static void AdvanceStage(int complaintId, string currentStage, int actingUserId, string remarks)
        {
            if (!NextStage.ContainsKey(currentStage))
                throw new InvalidOperationException("Complaint is already closed.");

            string nextStage = NextStage[currentStage];
            string newStatus = nextStage == "Closed" ? "Resolved" : "InReview";
            InsertStageTransition(complaintId, nextStage, actingUserId, remarks, newStatus,
                closeComplaint: nextStage == "Closed", verifyByAdmin: false);
        }

        /// <summary>
        /// CE's action: attach the completed-work photo, add remarks, and
        /// forward to Admin for final verification - all in one step.
        /// </summary>
        public static void UploadWorkProofAndAdvance(int complaintId, string workProofUrl, int actingUserId, string remarks)
        {
            using (var conn = new SqlConnection(ConnStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    if (!string.IsNullOrEmpty(workProofUrl))
                    {
                        var updatePhoto = new SqlCommand(
                            "UPDATE Complaints SET WorkProofUrl = @Url WHERE ComplaintId = @ComplaintId", conn, tx);
                        updatePhoto.Parameters.AddWithValue("@Url", workProofUrl);
                        updatePhoto.Parameters.AddWithValue("@ComplaintId", complaintId);
                        updatePhoto.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
            AdvanceStage(complaintId, "CE", actingUserId, remarks);
        }

        /// <summary>
        /// Admin's final action: "Verified / Completed". Records the
        /// verification timestamp and closes the complaint (Status=Resolved),
        /// which is what unlocks the rating control on the Student Dashboard.
        /// </summary>
        public static void VerifyAndComplete(int complaintId, int adminUserId, string remarks)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "UPDATE Complaints SET AdminVerifiedAt = GETDATE() WHERE ComplaintId = @ComplaintId", conn))
            {
                cmd.Parameters.AddWithValue("@ComplaintId", complaintId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            AdvanceStage(complaintId, "Admin", adminUserId, remarks);
        }

        public static void RejectComplaint(int complaintId, int actingUserId, string reason)
        {
            InsertStageTransition(complaintId, "Closed", actingUserId, "Rejected: " + reason, "Rejected",
                closeComplaint: false, verifyByAdmin: false);
        }

        private static void InsertStageTransition(int complaintId, string nextStage, int actingUserId,
            string remarks, string newStatus, bool closeComplaint, bool verifyByAdmin)
        {
            using (var conn = new SqlConnection(ConnStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    var insertStage = new SqlCommand(@"
                        INSERT INTO MaintenanceRequests (ComplaintId, AssignedToUserId, Stage, Remarks, UpdatedAt)
                        VALUES (@ComplaintId, @ActingUserId, @Stage, @Remarks, GETDATE())", conn, tx);
                    insertStage.Parameters.AddWithValue("@ComplaintId", complaintId);
                    insertStage.Parameters.AddWithValue("@ActingUserId", actingUserId);
                    insertStage.Parameters.AddWithValue("@Stage", nextStage);
                    insertStage.Parameters.AddWithValue("@Remarks", (object)remarks ?? DBNull.Value);
                    insertStage.ExecuteNonQuery();

                    var updateComplaint = new SqlCommand(closeComplaint
                        ? "UPDATE Complaints SET Status = @Status, ResolvedAt = GETDATE() WHERE ComplaintId = @ComplaintId"
                        : "UPDATE Complaints SET Status = @Status WHERE ComplaintId = @ComplaintId", conn, tx);
                    updateComplaint.Parameters.AddWithValue("@Status", newStatus);
                    updateComplaint.Parameters.AddWithValue("@ComplaintId", complaintId);
                    updateComplaint.ExecuteNonQuery();

                    var getStudent = new SqlCommand("SELECT UserId, Title FROM Complaints WHERE ComplaintId = @ComplaintId", conn, tx);
                    getStudent.Parameters.AddWithValue("@ComplaintId", complaintId);
                    int studentUserId; string title;
                    using (var reader = getStudent.ExecuteReader())
                    {
                        reader.Read();
                        studentUserId = (int)reader["UserId"];
                        title = reader["Title"].ToString();
                    }

                    string message = BuildNotificationMessage(nextStage, title, newStatus);

                    var notify = new SqlCommand(@"
                        INSERT INTO Notifications (UserId, Message, IsRead, CreatedAt)
                        VALUES (@UserId, @Message, 0, GETDATE())", conn, tx);
                    notify.Parameters.AddWithValue("@UserId", studentUserId);
                    notify.Parameters.AddWithValue("@Message", message);
                    notify.ExecuteNonQuery();

                    tx.Commit();
                }
            }
        }

        private static string BuildNotificationMessage(string nextStage, string title, string newStatus)
        {
            if (newStatus == "Rejected")
                return $"Your complaint \"{title}\" was rejected.";
            switch (nextStage)
            {
                case "HOD": return $"Your complaint \"{title}\" was reviewed by the department in-charge and moved to HOD.";
                case "Principal": return $"Your complaint \"{title}\" was approved by HOD and moved to Principal.";
                case "CE": return $"Your complaint \"{title}\" received Principal sign-off and was assigned to the Chief Executor for work.";
                case "Admin": return $"Your complaint \"{title}\" - work is complete and it's now awaiting final Admin verification.";
                case "Closed": return $"Your complaint \"{title}\" has been verified and marked Completed.";
                default: return $"Your complaint \"{title}\" moved to {nextStage}.";
            }
        }

        public static void RateComplaint(int complaintId, int studentUserId, int rating)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "UPDATE Complaints SET Rating = @Rating WHERE ComplaintId = @ComplaintId AND UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@Rating", rating);
                cmd.Parameters.AddWithValue("@ComplaintId", complaintId);
                cmd.Parameters.AddWithValue("@UserId", studentUserId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Status counts used by every dashboard's stat cards
        public static Dictionary<string, int> GetStatusCounts(int? departmentId = null)
        {
            var counts = new Dictionary<string, int> { { "Submitted", 0 }, { "InReview", 0 }, { "Resolved", 0 }, { "Rejected", 0 } };
            string sql = "SELECT Status, COUNT(*) AS Cnt FROM Complaints" +
                         (departmentId.HasValue ? " WHERE DepartmentId = @DeptId" : "") +
                         " GROUP BY Status";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (departmentId.HasValue) cmd.Parameters.AddWithValue("@DeptId", departmentId.Value);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        counts[reader["Status"].ToString()] = (int)reader["Cnt"];
                }
            }
            return counts;
        }
    }
}
