<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EmployeeManagement.Default" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server"><title>Employee Management</title><meta name="viewport" content="width=device-width, initial-scale=1" /><link href="Site.css" rel="stylesheet" /></head>
<body><form id="form1" runat="server">
<header><div class="brand">EMPLOYEE / MANAGEMENT</div><h1>Employee directory</h1><p>Add, update and manage your team records.</p></header>
<main>
<section class="panel"><h2><asp:Label ID="FormTitle" runat="server" Text="Add employee" /></h2>
<asp:Label ID="Message" runat="server" EnableViewState="false" CssClass="message" role="status" />
<div class="fields">
<div><asp:Label runat="server" AssociatedControlID="NameInput" Text="Employee name" /><asp:TextBox ID="NameInput" runat="server" MaxLength="100" placeholder="Full name" /></div>
<div><asp:Label runat="server" AssociatedControlID="EmailInput" Text="Email" /><asp:TextBox ID="EmailInput" runat="server" MaxLength="254" TextMode="Email" placeholder="name@example.com" /></div>
<div><asp:Label runat="server" AssociatedControlID="DepartmentInput" Text="Department" /><asp:DropDownList ID="DepartmentInput" runat="server"><asp:ListItem Value="">Select department</asp:ListItem><asp:ListItem>IT</asp:ListItem><asp:ListItem>HR</asp:ListItem><asp:ListItem>Finance</asp:ListItem><asp:ListItem>Sales</asp:ListItem><asp:ListItem>Operations</asp:ListItem></asp:DropDownList></div>
<div><asp:Label runat="server" AssociatedControlID="SalaryInput" Text="Salary" /><asp:TextBox ID="SalaryInput" runat="server" placeholder="e.g. 45000.00" /></div>
</div>
<div class="actions"><asp:Button ID="SaveButton" runat="server" Text="Add employee" OnClick="SaveButton_Click" CssClass="primary" /><asp:Button ID="ClearButton" runat="server" Text="Clear" OnClick="ClearButton_Click" CausesValidation="false" CssClass="secondary" formnovalidate="formnovalidate" /></div></section>
<section class="panel"><h2>All employees</h2><div class="table-wrap">
<asp:GridView ID="EmployeeGrid" runat="server" AutoGenerateColumns="false" DataKeyNames="EmployeeID" OnRowCommand="EmployeeGrid_RowCommand" CssClass="employees" GridLines="None" EmptyDataText="No employees yet. Add your first employee above.">
<Columns>
<asp:BoundField DataField="EmployeeID" HeaderText="ID" />
<asp:BoundField DataField="EmployeeName" HeaderText="Name" />
<asp:BoundField DataField="Email" HeaderText="Email" />
<asp:BoundField DataField="Department" HeaderText="Department" />
<asp:BoundField DataField="Salary" HeaderText="Salary" DataFormatString="{0:N2}" />
<asp:TemplateField HeaderText="Actions"><ItemTemplate>
<asp:LinkButton runat="server" Text="Edit" CommandName="EditEmployee" CommandArgument='<%# Eval("EmployeeID") %>' CausesValidation="false" CssClass="edit" />
<asp:LinkButton runat="server" Text="Delete" CommandName="DeleteEmployee" CommandArgument='<%# Eval("EmployeeID") %>' CausesValidation="false" OnClientClick="return confirm('Delete this employee? This cannot be undone.');" CssClass="delete" />
</ItemTemplate></asp:TemplateField>
</Columns></asp:GridView></div></section>
</main><footer>ASP.NET Web Forms &middot; Employee Management System</footer></form></body></html>
