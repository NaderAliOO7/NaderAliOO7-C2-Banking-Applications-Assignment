using System.Data;

decimal openingBalance = 15000m;
decimal balance = openingBalance;
decimal dailyLimit = 10000m;
decimal dailyWithdrawn = 0m;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;

int notes200 = 20;
int notes100 = 30;



int attemptsLeft = 3;
bool isAuthenticated = false;

while (attemptsLeft > 0 && !isAuthenticated)
{
    Console.Write("Enter your PIN: ");
    String? pin = Console.ReadLine();

    if (pin == "1234")
    {
        isAuthenticated = true;
        Console.WriteLine("Authentication successful!");
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine($"Incorrect PIN. Attempts left: {attemptsLeft}");
    }
}

if (!isAuthenticated)
{
    Console.WriteLine("Too many incorrect attempts. Exiting...");
    return;
}