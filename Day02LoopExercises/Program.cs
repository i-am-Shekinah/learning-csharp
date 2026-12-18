for (int i = 0; i <= 10; i++)
{
    Console.WriteLine($"Employee Number: {i}");
}

Console.WriteLine("\n--------------------------------------------------\n");

// even numbers
for (int i = 0; i <= 20; i +=2 )
{
    Console.WriteLine($"Even Number: {i}");
}


Console.WriteLine("\n--------------------------------------------------\n");

// while loop
int j = 10;
while (j >= 0)
{
    Console.WriteLine($"Countdown: {j}");
    j--;
}


Console.WriteLine("\n--------------------------------------------------\n");

// atm
string pin = "1234";
string pinInput;
int remainingAttempts = 3;
do
{
    Console.Write("Enter your pin: ");
    pinInput = Console.ReadLine() ?? "";

    if (pinInput == pin)
    {
        Console.WriteLine("Access granted.");
        break;
    }
    else
    {
        Console.WriteLine($"Incorrect pin. You have {remainingAttempts - 1} attempts remaining.");
    }

    remainingAttempts--;
    
} while (pinInput != "1234" && remainingAttempts > 0);


// ATM PIN Simulation

// string correctPin = "1234";
// string enteredPin;
// int maxAttempts = 3;
// int attemptsUsed = 0;

// do
// {
//     Console.Write("Enter your PIN: ");
//     enteredPin = Console.ReadLine() ?? "";

//     attemptsUsed++;

//     if (enteredPin == correctPin)
//     {
//         Console.WriteLine("Access granted.");
//         break;
//     }

//     int remainingAttempts = maxAttempts - attemptsUsed;

//     if (remainingAttempts > 0)
//     {
//         Console.WriteLine(
//             $"Incorrect PIN. You have {remainingAttempts} attempt(s) remaining.\n"
//         );
//     }
//     else
//     {
//         Console.WriteLine("Maximum attempts reached. Access denied.");
//     }

// } while (enteredPin != correctPin && attemptsUsed < maxAttempts);