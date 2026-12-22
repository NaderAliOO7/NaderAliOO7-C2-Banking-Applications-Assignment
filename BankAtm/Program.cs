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


bool running = true;
while (running)
{
    Console.WriteLine("1. Check Balance  2. Withdraw Cash  3. Deposit Cash  4. Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.WriteLine($"Balance: {balance:N2} EGP");
    }
    else if (choice == "2")
    {
        Console.Write("Amount to withdraw: ");
        string? text = Console.ReadLine();

        if (!decimal.TryParse(text, out decimal amount))
        {
            Console.WriteLine("Invalid amount.");
        }
        else if (amount % 100 != 0)
        {
            Console.WriteLine("Amount must be a multiple of 100.");
        }
        else if (amount < 100)
        {
            Console.WriteLine("Minimum withdrawal is 100 EGP.");
        }
        else if (amount > 5000)
        {
            Console.WriteLine("Maximum per withdrawal is 5,000 EGP.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else if (amount > dailyLimit - dailyWithdrawn)
        {
            Console.WriteLine("Daily withdrawal limit exceeded.");
        }
        else
        {

            int need200 = (int)(amount / 200);
            if (need200 > notes200) need200 = notes200;
            decimal rest = amount - need200 * 200;
            int need100 = (int)(rest / 100);

            if (need100 > notes100)
            {
                Console.WriteLine("The ATM cannot provide this exact amount.");
            }
            else
            {
                notes200 -= need200;
                notes100 -= need100;
                balance -= amount;
                dailyWithdrawn += amount;
                totalWithdrawn += amount;
                Console.WriteLine($"Take: {need200} x 200, {need100} x 100");
            }
        }
    }
    else if (choice == "3")
    {
        Console.Write("How many banknotes? ");
        string? countText = Console.ReadLine();

        if (!int.TryParse(countText, out int count) || count <= 0)
        {
            Console.WriteLine("Invalid number of banknotes. No deposit was made.");
        }
        else
        {
            decimal depositTotal = 0m;
            int accepted200 = 0;
            int accepted100 = 0;

            for (int i = 1; i <= count; i++)
            {
                Console.Write($"Banknote {i}: ");
                string? noteText = Console.ReadLine();

                if (noteText != "100" && noteText != "200")
                {
                    Console.WriteLine("Rejected. Only 100 and 200 EGP are accepted.");
                    continue;
                }

                int note = int.Parse(noteText);

                if (depositTotal + note > 20000)
                {
                    Console.WriteLine("Deposit limit reached. No more banknotes accepted.");
                    break;
                }

                depositTotal += note;
                if (note == 200) accepted200++; else accepted100++;
            }

            if (depositTotal == 0)
            {
                Console.WriteLine("No deposit was made.");
            }
            else
            {
                balance += depositTotal;
                totalDeposited += depositTotal;
                notes200 += accepted200;
                notes100 += accepted100;
                Console.WriteLine($"Deposited: {depositTotal:N2} EGP");
            }
        }
    }
    else if (choice == "4")
    {
        running = false;
        Console.WriteLine("===== SESSION SUMMARY =====");
        Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
        Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
        Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
        Console.WriteLine($"Final balance   : {balance:N2} EGP");

        string status;
        if (balance > openingBalance) status = "Increased";
        else if (balance < openingBalance) status = "Decreased";
        else status = "Unchanged";
        Console.WriteLine($"Balance status  : {status}");
    }


    else
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }
}