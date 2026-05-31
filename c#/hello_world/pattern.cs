
string bankRecords = """
DEPOSIT, 10000, Initial balance 
DEPOSIT, 500, regular deposit 
WITHDRAWAL, 1000, rent 
DEPOSIT, 2000, freelance payment 
WITHDRAWAL, 300, groceries 
DEPOSIT, 700, gift from friend 
WITHDRAWAL, 150, utility bill 
DEPOSIT, 1200, tax refund 
WITHDRAWAL, 500, car maintenance 
DEPOSIT, 400, cashback reward 
WITHDRAWAL, 250, dining out 
DEPOSIT, 3000, bonus payment 
WITHDRAWAL, 800, loan repayment 
DEPOSIT, 600, stock dividends 
WITHDRAWAL, 100, subscription fee 
DEPOSIT, 1500, side hustle income 
WITHDRAWAL, 200, fuel expenses 
DEPOSIT, 900, refund from store
""";
double currentBalance = 0.0;
var reader = new StringReader(bankRecords);
string? line;
while ((line = reader.ReadLine()) is not null)
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    // split the line based on delimiter and trim each part
    string[] parts = line.Split(',');
    Console.WriteLine($"{parts[0]}");

    string? transactionType = parts[0]?.Trim();

    if (double.TryParse(parts[1].Trim(), out double amount))
    {
        if (transactionType?.ToUpper() is "DEPOSIT")
           currentBalance += amount;
        else if (transactionType?.ToUpper() is "WITHDRAWL")
           currentBalance -= amount;

        //Console.WriteLine($"{line.Trim()} => Parsed Amount: {amount}, New balance: {currentBalance}");
    }
}