using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace SmartCampusSystem.Dashboards
{
    // Department In-charge (Faculty) and HOD both manage their own department's
    // students (attendance/CGPA) and can see who else is on staff there.
    public partial class ManageDepartment : SecurePage
    {
        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            // Allow both Faculty (dept in-charge) and HOD to manage their department —
            // don't lock RequiredRole to a single value here.
            if (CurrentRole != "Faculty" && CurrentRole != "HOD")
                Response.Redirect(AuthHelper.GetDashboardUrl(CurrentRole));
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudents();
                LoadFaculty();
            }
        }

        private void LoadStudents()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT s.StudentId, s.RollNumber, u.FullName, s.Year, s.AttendancePct, s.CGPA
                FROM Students s
                INNER JOIN Users u ON s.UserId = u.UserId
                WHERE u.DepartmentId = @DeptId
                ORDER BY s.RollNumber", conn))
            {
                cmd.Parameters.AddWithValue("@DeptId", (object)CurrentDepartmentId ?? DBNull.Value);
                conn.Open();
                gvStudents.DataSource = cmd.ExecuteReader();
                gvStudents.DataBind();
            }
        }

        private void LoadFaculty()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT u.FullName, u.Email, r.RoleName
                FROM Users u
                INNER JOIN Roles r ON u.RoleId = r.RoleId
                WHERE u.DepartmentId = @DeptId AND r.RoleName IN ('Faculty', 'HOD') AND u.UserId <> @CurrentUserId
                ORDER BY r.RoleName, u.FullName", conn))
            {
                cmd.Parameters.AddWithValue("@DeptId", (object)CurrentDepartmentId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CurrentUserId", CurrentUserId);
                conn.Open();
                gvFaculty.DataSource = cmd.ExecuteReader();
                gvFaculty.DataBind();
            }
        }

        protected void gvStudents_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;
            LoadStudents();
        }

        protected void gvStudents_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;
            LoadStudents();
        }

        protected void gvStudents_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int studentId = (int)gvStudents.DataKeys[e.RowIndex].Value;
            var row = gvStudents.Rows[e.RowIndex];
            var txtAttendance = (TextBox)row.FindControl("txtAttendance");
            var txtCgpa = (TextBox)row.FindControl("txtCgpa");

            decimal? attendance = null, cgpa = null;
            decimal parsedAttendance, parsedCgpa;
            string attText = txtAttendance.Text.Trim(), cgpaText = txtCgpa.Text.Trim();

            if (attText.Length > 0)
            {
                if (!decimal.TryParse(attText, out parsedAttendance) || parsedAttendance < 0 || parsedAttendance > 100)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Attendance must be a number between 0 and 100.</div>";
                    return;
                }
                attendance = parsedAttendance;
            }
            if (cgpaText.Length > 0)
            {
                if (!decimal.TryParse(cgpaText, out parsedCgpa) || parsedCgpa < 0 || parsedCgpa > 10)
                {
                    litMessage.Text = "<div class='alert alert-danger'>CGPA must be a number between 0 and 10.</div>";
                    return;
                }
                cgpa = parsedCgpa;
            }

            // The student must belong to the editor's own department.
            int rows;
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                UPDATE s SET AttendancePct = @Attendance, CGPA = @Cgpa
                FROM Students s
                INNER JOIN Users u ON s.UserId = u.UserId
                WHERE s.StudentId = @StudentId AND u.DepartmentId = @DeptId", conn))
            {
                cmd.Parameters.AddWithValue("@Attendance", (object)attendance ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cgpa", (object)cgpa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@DeptId", (object)CurrentDepartmentId ?? DBNull.Value);
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            if (rows == 0)
            {
                litMessage.Text = "<div class='alert alert-danger'>You can only update students in your own department.</div>";
                return;
            }

            gvStudents.EditIndex = -1;
            litMessage.Text = "<div class='alert alert-success alert-dismissible fade show'>Updated.</div>";
            LoadStudents();
        }
    }
}
