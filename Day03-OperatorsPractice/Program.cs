/*MonthlyBudgetCalculator
Create a new Console App project MonthlyBudgetCalculator. This project uses only the topics
learned so far: input, variables, data types, operators, and output.
Requirements
1. Ask for monthly income.
2. Ask for rent or mortgage.
3. Ask for groceries.
4. Ask for transport.
5. Ask for utilities.
6. Ask for other expenses.
Renu .NET Re-entry Journey - Week 1 Day 3
7. Calculate total expenses.
8. Calculate remaining balance.
9. Calculate annual income.
10. Calculate annual expenses.
11. Display all results with two decimal places */

Console.WriteLine("Welcome to the Monthly Budget Calculator!");
Console.WriteLine("---------------------------------------------");
Console.Write("Please enter your monthly income: ");
decimal monthlyIncome = Convert.ToDecimal(Console.ReadLine());
Console.Write("Enter rent or mortgage: ");
decimal housing = Convert.ToDecimal(Console.ReadLine());
Console.Write("Enter groceries: ");
decimal groceries = Convert.ToDecimal(Console.ReadLine());
Console.Write("Enter transport cost: ");
decimal transport = Convert.ToDecimal(Console.ReadLine());
Console.Write("Enter utilities cost: ");
decimal utilities = Convert.ToDecimal(Console.ReadLine());
Console.Write("Enter other expenses: ");
decimal otherExpenses = Convert.ToDecimal(Console.ReadLine());

decimal totalexpenses= housing + groceries + transport + utilities + otherExpenses;
decimal remainingBalance = monthlyIncome - totalexpenses;
decimal annualIncome = monthlyIncome * 12;
decimal annualExpenses = totalexpenses * 12;
Console.WriteLine("\nMonthly Budget Summary:");
Console.WriteLine($"Monthly Income: ${monthlyIncome:F2}");
Console.WriteLine($"Total Expenses: ${totalexpenses:F2}");
Console.WriteLine($"Remaining Balance: ${remainingBalance:F2}");
Console.WriteLine($"Annual Income: ${annualIncome:F2}");
Console.WriteLine($"Annual Expenses: ${annualExpenses:F2}");
