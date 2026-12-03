<%@ Page Language="C#" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Loan Management System</title>
    <link rel="stylesheet" href="Content/loans.css" />
</head>
<body>
<header class="header"><div class="shell brand"><span class="logo" aria-hidden="true">LM</span><div><h1>Loan Management System</h1><p>Application management portal</p></div><span class="demo">Learning project</span></div></header>
<main class="shell">
    <div class="intro"><div><h2>Overview</h2><p>Manage and track fictional loan applications.</p></div><button type="button" id="refresh" class="secondary">Refresh records</button></div>
    <section class="stats" aria-label="Loan statistics">
        <article><span>Total loans</span><strong id="total">-</strong></article>
        <article><span>Approved</span><strong id="approved" class="green">-</strong></article>
        <article><span>Pending</span><strong id="pending" class="amber">-</strong></article>
        <article><span>Rejected</span><strong id="rejected" class="red">-</strong></article>
    </section>
    <div id="message" role="status" aria-live="polite" hidden></div>
    <section class="panel" aria-labelledby="formTitle">
        <h2 id="formTitle">New loan application</h2>
        <form id="loanForm">
            <div class="fields">
                <label>Customer name<input id="customerName" required maxlength="100" placeholder="e.g. Taylor Fiction" /></label>
                <label>Email address<input id="email" type="email" required maxlength="150" placeholder="name@example.test" /></label>
                <label>Loan amount (?)<input id="amount" type="number" min="0.01" max="1000000" step="0.01" required placeholder="15000" /></label>
                <label>Loan term (months)<input id="term" type="number" min="1" max="360" step="1" required placeholder="48" /></label>
                <label>Application status<select id="status"><option>Pending</option><option>Approved</option><option>Rejected</option></select></label>
            </div>
            <div class="actions"><button id="save" type="submit">Submit application</button><button type="button" id="cancel" class="secondary" hidden>Cancel edit</button></div>
        </form>
    </section>
    <section class="panel" aria-labelledby="listTitle">
        <div class="list-head"><div><h2 id="listTitle">Loan applications</h2><p id="count">Loading records.</p></div><div class="filters"><label>Search customer<input type="search" id="search" placeholder="Search by name or email" /></label><label>Filter status<select id="filter"><option value="">All statuses</option><option>Pending</option><option>Approved</option><option>Rejected</option></select></label></div></div>
        <div class="table-wrap"><table><thead><tr><th>ID</th><th>Customer</th><th>Amount</th><th>Term</th><th>Status</th><th>Actions</th></tr></thead><tbody id="records"><tr><td colspan="6">Loading records.</td></tr></tbody></table></div>
    </section>
    <footer>ASP.NET Web API 2 � .NET Framework 4.8 � SQL Server LocalDB � Fictional data only</footer>
</main>
<script src="Scripts/loans.js" defer></script>
</body>
</html>
