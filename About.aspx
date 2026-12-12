<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="About.aspx.cs" Inherits="SmartCampusSystem.About" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="card p-4" style="max-width:760px;">
        <h4 class="mb-3">About Smart Campus</h4>
        <p>Smart Campus Management and Student Experience System is a single platform for
           students, faculty, and administration to manage academic activities, report
           campus issues, and track them through to resolution.</p>

        <h5 class="mt-4">How a complaint moves through the system</h5>
        <p class="text-muted">Student &rarr; Department In-charge &rarr; HOD &rarr; Principal &rarr; Chief Executor (CE) &rarr; Admin &rarr; Completed</p>
        <p>Every stage is visible to every role involved from the moment a complaint is
           submitted &mdash; not just when it's your turn to act. Use "Show Tracking" on any
           complaint to see exactly what's been completed and what's currently in progress.</p>

        <h5 class="mt-4">Roles</h5>
        <ul>
            <li><strong>Student</strong> &mdash; raises complaints, tracks their status, rates the outcome.</li>
            <li><strong>Department In-charge (Faculty)</strong> &mdash; first review for their department; manages department students' attendance/CGPA.</li>
            <li><strong>HOD</strong> &mdash; department head; second-level approval.</li>
            <li><strong>Principal</strong> &mdash; college-wide administrative sign-off.</li>
            <li><strong>Chief Executor (CE)</strong> &mdash; tracks the work getting done and gives final operational approval.</li>
            <li><strong>Admin</strong> &mdash; full rights across the system; final verification on every complaint.</li>
        </ul>

        <h5 class="mt-4">Session &amp; Security</h5>
        <p>For your security, you'll be automatically logged out after 5 minutes of
           inactivity. Passwords are never stored in plain text, and new accounts must
           verify their email address before they can log in.</p>
    </div>
</asp:Content>
