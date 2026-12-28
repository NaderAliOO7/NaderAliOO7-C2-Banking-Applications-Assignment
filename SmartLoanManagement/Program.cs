using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// ========== INPUT ==========
Console.Write("Application date (DD/MM/YYYY): ");
DateTime appDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Full name: ");
string rawName = Console.ReadLine()!;

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!.Trim();

Console.Write("Email: ");
string rawEmail = Console.ReadLine()!;

Console.Write("Date of birth (DD/MM/YYYY): ");
DateTime birthDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Employment start date (DD/MM/YYYY): ");
DateTime employmentStart = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal income = decimal.Parse(Console.ReadLine()!);

Console.Write("Monthly living expenses: ");
decimal expenses = decimal.Parse(Console.ReadLine()!);

Console.Write("Existing monthly debt payments: ");
decimal debts = decimal.Parse(Console.ReadLine()!);

Console.Write("Requested amount: ");
decimal amount = decimal.Parse(Console.ReadLine()!);

Console.Write("Duration in months: ");
int months = int.Parse(Console.ReadLine()!);

Console.Write("Annual interest rate: ");
decimal annualRate = decimal.Parse(Console.ReadLine()!);


// ========== VALIDATION ==========
bool idIsDigits = true;
for (int i = 0; i < nationalId.Length; i++)
{
    if (!char.IsDigit(nationalId[i]))
    {
        idIsDigits = false;
    }
}

string error = "";
if (nationalId.Length != 14 || !idIsDigits)
    error = "Error: National identification number must contain exactly 14 digits.";
else if (birthDate > appDate)
    error = "Error: Date of birth cannot be in the future.";
else if (employmentStart > appDate)
    error = "Error: Employment start date cannot be in the future.";
else if (employmentStart < birthDate)
    error = "Error: Employment start date cannot be earlier than the date of birth.";
else if (income <= 0)
    error = "Error: Monthly net income must be greater than zero.";
else if (expenses < 0)
    error = "Error: Monthly living expenses cannot be negative.";
else if (debts < 0)
    error = "Error: Existing monthly debt payments cannot be negative.";
else if (amount <= 0)
    error = "Error: Requested financing amount must be greater than zero.";
else if (months <= 0)
    error = "Error: Financing duration must be greater than zero.";
else if (annualRate < 0)
    error = "Error: Annual interest rate cannot be negative.";

if (error != "")
{
    Console.WriteLine(error);
    return;
}

// ========== CUSTOMER PROFILE ==========
string fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(rawName.Trim().ToLower());
string email = rawEmail.Trim().ToLower();
string provider = email.Substring(email.IndexOf('@') + 1);
string maskedId = "**********" + nationalId.Substring(10);
string reference = "LN-" + appDate.ToString("yyyyMMdd") + "-" + nationalId.Substring(10);

int age = appDate.Year - birthDate.Year;
if (appDate.Month < birthDate.Month ||
    (appDate.Month == birthDate.Month && appDate.Day < birthDate.Day))
{
    age--;
}

int employmentMonths = (appDate.Year - employmentStart.Year) * 12 + appDate.Month - employmentStart.Month;
if (appDate.Day < employmentStart.Day)
{
    employmentMonths--;
}


// ========== FINANCING PLANS ==========
decimal flatInterest = Math.Round(amount * annualRate / 100m * months / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatRepayment = amount + flatInterest;
decimal flatInstallment = Math.Round(flatRepayment / months, 2, MidpointRounding.AwayFromZero);

decimal r = annualRate / 100m / 12m;
decimal reducingInstallment;

if (r == 0m)
{
    reducingInstallment = amount / months;
}
else
{
    decimal factor = 1m;
    for (int i = 0; i < months; i++)
    {
        factor *= (1 + r);
    }
    reducingInstallment = amount * r * factor / (factor - 1);
}

reducingInstallment = Math.Round(reducingInstallment, 2, MidpointRounding.AwayFromZero);


// ========== REPAYMENT SCHEDULE ==========
string schedule = "";
decimal opening = amount;
decimal reducingInterest = 0m;

for (int i = 1; i <= months; i++)
{
    decimal interest = Math.Round(opening * r, 2, MidpointRounding.AwayFromZero);
    decimal payment = reducingInstallment;
    if (i == months)
    {
        payment = opening + interest;
    }
    decimal principal = payment - interest;
    decimal closing = opening - principal;
    DateTime dueDate = appDate.AddMonths(i);

    reducingInterest += interest;
    schedule += $"{i,-5}{dueDate:dd/MM/yyyy}  {opening,16:N2}{payment,14:N2}{interest,12:N2}{principal,14:N2}{closing,16:N2}" + Environment.NewLine;

    opening = closing;
}

decimal reducingRepayment = amount + reducingInterest;


// ========== COMPARISON ==========
decimal installmentDiff = Math.Abs(flatInstallment - reducingInstallment);
decimal interestDiff = Math.Abs(flatInterest - reducingInterest);
decimal repaymentDiff = Math.Abs(flatRepayment - reducingRepayment);

string cheaperPlan;
if (flatRepayment < reducingRepayment) cheaperPlan = "Flat Interest";
else if (reducingRepayment < flatRepayment) cheaperPlan = "Reducing Balance";
else cheaperPlan = "Both plans cost the same";

// ========== FINANCIAL ASSESSMENT ==========
decimal disposableIncome = income - expenses - debts;
decimal currentDti = debts / income * 100;
decimal totalDebtAfter = debts + reducingInstallment;
decimal updatedDti = totalDebtAfter / income * 100;
decimal remainingIncome = income - expenses - totalDebtAfter;


// ========== ELIGIBILITY AND RISK ==========
string reasons = "";

if (age < 21 || age > 60)
    reasons += "Customer age must be between 21 and 60 years." + Environment.NewLine;
if (income < 5000m)
    reasons += "Monthly net income must be at least 5,000.00 EGP." + Environment.NewLine;
if (employmentMonths < 6)
    reasons += "Employment duration must be at least 6 completed months." + Environment.NewLine;
if (months < 6 || months > 60)
    reasons += "Financing duration must be between 6 and 60 months." + Environment.NewLine;
if (amount > 500000m)
    reasons += "Requested financing amount must not exceed 500,000.00 EGP." + Environment.NewLine;
if (updatedDti > 40m)
    reasons += "Updated debt-to-income ratio must not exceed 40.00%." + Environment.NewLine;
if (remainingIncome < 2000m)
    reasons += "Remaining monthly income must be at least 2,000.00 EGP." + Environment.NewLine;

bool approved = reasons == "";

string riskLevel;
if (updatedDti <= 20m) riskLevel = "Low Risk";
else if (updatedDti <= 30m) riskLevel = "Medium Risk";
else if (updatedDti <= 40m) riskLevel = "High Risk";
else riskLevel = "Unacceptable Risk";



// ========== REPORT ==========
string line = new string('=', 94);
string dash = new string('-', 94);

Console.WriteLine(line);
Console.WriteLine("SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine(line);
Console.WriteLine($"Customer Reference : {reference}");
Console.WriteLine($"Application Date : {appDate:dd/MM/yyyy}");
Console.WriteLine(dash);
Console.WriteLine("CUSTOMER PROFILE");
Console.WriteLine($"Full Name : {fullName}");
Console.WriteLine($"National ID : {maskedId}");
Console.WriteLine($"Email : {email}");
Console.WriteLine($"Email Provider : {provider}");
Console.WriteLine($"Date of Birth : {birthDate:dd/MM/yyyy}");
Console.WriteLine($"Age : {age} years");
Console.WriteLine($"Employment Start Date : {employmentStart:dd/MM/yyyy}");
Console.WriteLine($"Employment Duration : {employmentMonths} months");
Console.WriteLine(dash);
Console.WriteLine("REQUESTED FINANCING");
Console.WriteLine($"Financing Amount : {amount:N2} EGP");
Console.WriteLine($"Financing Duration : {months} months");
Console.WriteLine($"Annual Interest Rate : {annualRate:N2}%");
Console.WriteLine(dash);
Console.WriteLine("FINANCIAL POSITION");
Console.WriteLine($"Monthly Net Income : {income:N2} EGP");
Console.WriteLine($"Monthly Living Expenses : {expenses:N2} EGP");
Console.WriteLine($"Existing Monthly Debt Payments : {debts:N2} EGP");
Console.WriteLine($"Disposable Income Before Financing : {disposableIncome:N2} EGP");
Console.WriteLine($"Current Debt-to-Income Ratio : {currentDti:N2}%");
Console.WriteLine($"Total Monthly Debt After Financing : {totalDebtAfter:N2} EGP");
Console.WriteLine($"Updated Debt-to-Income Ratio : {updatedDti:N2}%");
Console.WriteLine($"Remaining Monthly Income : {remainingIncome:N2} EGP");
Console.WriteLine(dash);
Console.WriteLine("FINANCING PLANS COMPARISON");
Console.WriteLine($"{"EGP",-22}{"Flat Interest",18}{"Reducing Balance",20}{"Difference",16}");
Console.WriteLine($"{"Monthly Installment",-22}{flatInstallment,18:N2}{reducingInstallment,20:N2}{installmentDiff,16:N2}");
Console.WriteLine($"{"Total Interest",-22}{flatInterest,18:N2}{reducingInterest,20:N2}{interestDiff,16:N2}");
Console.WriteLine($"{"Total Repayment",-22}{flatRepayment,18:N2}{reducingRepayment,20:N2}{repaymentDiff,16:N2}");
Console.WriteLine($"Lower Total Cost : {cheaperPlan}");
Console.WriteLine(dash);
Console.WriteLine("RISK AND ELIGIBILITY");
Console.WriteLine($"Risk Classification : {riskLevel}");

if (approved)
{
    Console.WriteLine("Application Decision : APPROVED");
    Console.WriteLine($"First Payment Date : {appDate.AddMonths(1):dd/MM/yyyy}");
    Console.WriteLine($"Final Payment Date : {appDate.AddMonths(months):dd/MM/yyyy}");
    Console.WriteLine(dash);
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine($"{"No.",-5}{"Due Date",-12}{"Opening Balance",16}{"Payment",14}{"Interest",12}{"Principal",14}{"Closing Balance",16}");
    Console.Write(schedule);
}
else
{
    Console.WriteLine("Application Decision : REJECTED");
    Console.WriteLine("Rejection Reasons :");
    Console.Write(reasons);
}

Console.WriteLine(line);