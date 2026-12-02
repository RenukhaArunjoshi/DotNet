using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeManagement
{
    public partial class Default : Page
    {
        private readonly EmployeeRepository repository = new EmployeeRepository();
        private int? EditingId
        {
            get { return ViewState["EditingId"] as int?; }
            set { ViewState["EditingId"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) RunDatabaseAction(BindGrid);
        }
        private void BindGrid()
        {
            EmployeeGrid.DataSource = repository.GetAll();
            EmployeeGrid.DataBind();
        }
        protected void SaveButton_Click(object sender, EventArgs e)
        {
            string name = NameInput.Text.Trim(), email = EmailInput.Text.Trim();
            decimal salary;
            if (name.Length == 0 || name.Length > 100 || email.Length > 254 || !IsEmail(email) || DepartmentInput.SelectedIndex <= 0 ||
                !decimal.TryParse(SalaryInput.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out salary) ||
                salary < 0 || salary > 9999999999999999.99m || decimal.Round(salary, 2) != salary)
            {
                ShowMessage("Enter a name, valid email, department and non-negative salary (up to two decimal places; use a dot).", false);
                return;
            }
            RunDatabaseAction(() =>
            {
                bool editing = EditingId.HasValue;
                int affected = repository.Save(EditingId, name, email, DepartmentInput.SelectedValue, salary);
                ClearFields();
                BindGrid();
                ShowMessage(affected == 0 ? "Employee no longer exists." : editing ? "Employee updated." : "Employee added.", affected > 0);
            });
        }
        private static bool IsEmail(string email)
        {
            try { return new MailAddress(email).Address == email && email.Contains("@"); }
            catch (FormatException) { return false; }
            catch (ArgumentException) { return false; }
        }
        protected void ClearButton_Click(object sender, EventArgs e) { ClearFields(); }
        private void ClearFields()
        {
            EditingId = null;
            NameInput.Text = EmailInput.Text = SalaryInput.Text = "";
            DepartmentInput.SelectedIndex = 0;
            FormTitle.Text = SaveButton.Text = "Add employee";
        }
        protected void EmployeeGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            RunDatabaseAction(() =>
            {
                if (e.CommandName == "EditEmployee")
                {
                    var employee = repository.GetById(id);
                    if (employee == null) { ShowMessage("Employee not found.", false); BindGrid(); return; }
                    EditingId = id;
                    NameInput.Text = Convert.ToString(employee["EmployeeName"]);
                    EmailInput.Text = Convert.ToString(employee["Email"]);
                    var department = DepartmentInput.Items.FindByValue(Convert.ToString(employee["Department"]));
                    DepartmentInput.ClearSelection();
                    if (department != null) department.Selected = true; else DepartmentInput.SelectedIndex = 0;
                    SalaryInput.Text = Convert.ToDecimal(employee["Salary"]).ToString("0.00", CultureInfo.InvariantCulture);
                    FormTitle.Text = "Edit employee #" + id;
                    SaveButton.Text = "Update employee";
                }
                else if (e.CommandName == "DeleteEmployee")
                {
                    int affected = repository.Delete(id);
                    if (EditingId == id) ClearFields();
                    BindGrid();
                    ShowMessage(affected > 0 ? "Employee deleted." : "Employee not found.", affected > 0);
                }
            });
        }
        private void RunDatabaseAction(Action action)
        {
            try { action(); }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowMessage("Database operation failed. Check EmployeeDB and the connection string in Web.config.", false);
            }
        }
        private void ShowMessage(string text, bool success)
        {
            Message.Text = text;
            Message.CssClass = success ? "message success" : "message error";
        }
    }
}
