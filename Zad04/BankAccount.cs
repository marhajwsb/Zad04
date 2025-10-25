public class BankAccount
{
    private string accountNumber;
    private decimal balance;
    private string currency;

    private readonly decimal eurRate = 4.3m;
    private readonly decimal usdRate = 4.0m;

    private const int RequiredAccountNumberLength = 26;

    public BankAccount(string accountNumber, decimal initialBalance, string currency = "PLN")
    {
        if (!IsValidAccountNumber(accountNumber))
            throw new ArgumentException($"Account number must contain exactly {RequiredAccountNumberLength} digits.");

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance can't be negative.");

        this.accountNumber = accountNumber;
        this.balance = initialBalance;
        this.currency = currency.ToUpper();
    }

    private bool IsValidAccountNumber(string accountNumber)
    {
        return !string.IsNullOrWhiteSpace(accountNumber)
               && accountNumber.All(char.IsDigit)
               && accountNumber.Length == RequiredAccountNumberLength;
    }

    public string GetAccountNumber() => accountNumber;
    public decimal GetBalance() => balance;
    public string GetCurrency() => currency;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be > than zero.");
            return;
        }

        balance += amount;
        Console.WriteLine($"Deposited {amount} {currency}. New balance: {balance} {currency}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be > than zero.");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine("Insufficient funds");
            return;
        }

        balance -= amount;
        Console.WriteLine($"Withdrew {amount} {currency}. Remaining balance: {balance} {currency}");
    }

    public void ConvertCurrency(string newCurrency)
    {
        newCurrency = newCurrency.ToUpper();

        if (newCurrency == currency)
        {
            Console.WriteLine($"Account is already in {currency}.");
            return;
        }

        decimal balanceInPln = currency switch
        {
            "EUR" => balance * eurRate,
            "USD" => balance * usdRate,
            _ => balance
        };

        balance = newCurrency switch
        {
            "EUR" => balanceInPln / eurRate,
            "USD" => balanceInPln / usdRate,
            "PLN" => balanceInPln,
            _ => throw new ArgumentException("Unsupported currency. Use PLN, EUR, or USD.")
        };

        currency = newCurrency;
        Console.WriteLine($"Account converted to {currency}. New balance: {balance:F2} {currency}");
    }
}