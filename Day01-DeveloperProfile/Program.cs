
/* Create a program called:
DeveloperProfileApp
The program must ask for:
Name
City
Previous company
Previous role
Years of experience
Reason for career break
Technology currently learning
Target position
It should display a profile in this format:
*/

Console.WriteLine("Developer Profile Application");
Console.WriteLine("-----------------------------");
Console.Write("Enter your name: ");
string? name = Console.ReadLine();
Console.Write("Enter your city: ");
string? city = Console.ReadLine();
Console.Write("Enter your previous company: ");
string? company = Console.ReadLine();
Console.Write("Enter your previous role: ");
string? previousRole = Console.ReadLine();
Console.Write("Enter your years of experience: ");
string? experience2 = Console.ReadLine();
Console.Write("Enter the reason for your career break: ");
string? careerBreakReason = Console.ReadLine();
Console.Write("Enter the technology you are currently learning: ");
string? technology = Console.ReadLine();
Console.Write("Enter your target position: ");
string? targetPosition = Console.ReadLine();
Console.WriteLine();
Console.WriteLine("Developer Profile");
Console.WriteLine("-----------------");
Console.WriteLine($"Name: {name}");
Console.WriteLine($"Location: {city}");
Console.WriteLine($"Previous experience: {previousRole} at {company}");
Console.WriteLine($"Experience: {experience2} years");
Console.WriteLine($"Career break reason: {careerBreakReason}");
Console.WriteLine($"Currently learning: {technology}");
Console.WriteLine($"Target position: {targetPosition}");