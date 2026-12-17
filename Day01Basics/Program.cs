using System.Globalization;
// string fullName = "Michael Olatunji";
// int age = 25;
// string country = "Nigeria";
// bool isEmployed = true;
// int yearsOfExperience = 3;
// string programmingLanguage = "C#";

// Console.WriteLine($"Full Name: {fullName}");
// Console.WriteLine($"Age: {age}");
// Console.WriteLine($"Country: {country}");
// Console.WriteLine($"Is Employed: {isEmployed}");
// Console.WriteLine($"Years of Experience: {yearsOfExperience}");
// Console.WriteLine($"Programming Language: {programmingLanguage}");


// Calculator
CultureInfo culture = CultureInfo.GetCultureInfo("en-NG");

decimal basicSalary = 200_000m;
decimal housingAllowance = 50_000m;
decimal transportAllowance = 25_000m;

decimal monthlyEarnings = basicSalary + housingAllowance + transportAllowance;
decimal annualEarnings = monthlyEarnings * 12;
decimal taxRate = 0.1m; // 10% tax rate
decimal taxAmount = monthlyEarnings * taxRate;
decimal netMonthlyEarnings = monthlyEarnings - taxAmount;

bool exceedsThreshold = netMonthlyEarnings > 250_000m;

Console.WriteLine("===== EMPLOYEE SALARY REPORT =====\n");
Console.WriteLine($"Basic Salary: {basicSalary.ToString("C", culture)}");
Console.WriteLine($"Housing Allowance: {housingAllowance.ToString("C", culture)}");
Console.WriteLine($"Transport Allowance: {transportAllowance.ToString("C", culture)}\n");

Console.WriteLine($"Total Monthly Earnings: {monthlyEarnings.ToString("C", culture)}");
Console.WriteLine($"Annual Earnings: {annualEarnings.ToString("C", culture)}");
Console.WriteLine($"Monthly Earnings After Deduction: {netMonthlyEarnings.ToString("C", culture)}\n");

Console.WriteLine($"Exceeds ₦250,000: {exceedsThreshold}");

// netMonthlyEarnings = 180_000m; // Example value for testing
if (netMonthlyEarnings < 200_000m)
{
    Console.WriteLine("No benefit");
}
else if (netMonthlyEarnings >= 200_000m && netMonthlyEarnings < 250_000m)
{
    Console.WriteLine("Basic benefit.");
}
else
{
    Console.WriteLine("Premium benefit.");
}

// Currency formatting for Nigerian Naira
// using System.Globalization;

// CultureInfo culture = CultureInfo.GetCultureInfo("en-NG");

// Console.WriteLine($"Basic Salary: {basicSalary.ToString("C", culture)}");