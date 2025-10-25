Console.WriteLine("=== Welcome to the Bank System ===");

        string accountNumber;
        while (true)
        {
            Console.Write("Enter account number (26 digits): ");
            accountNumber = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(accountNumber) &&
                accountNumber.All(char.IsDigit) &&
                accountNumber.Length == 26)
            {
                break;
            }

            Console.WriteLine("Invalid account number! It must contain exactly 26 digits.");
        }

        decimal initialBalance = 0;
        while (true)
        {
            Console.Write("Enter initial balance: ");
            if (decimal.TryParse(Console.ReadLine(), out initialBalance) && initialBalance >= 0)
                break;
            Console.WriteLine("Invalid amount. Please enter a positive number.");
        }

        BankAccount account = new BankAccount(accountNumber, initialBalance);

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Show account info");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Convert currency");
            Console.WriteLine("5. Exit");
            Console.Write("Select option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"Account: {account.GetAccountNumber()}");
                    Console.WriteLine($"Balance: {account.GetBalance():F2} {account.GetCurrency()}");
                    break;

                case "2":
                    Console.Write("Enter deposit amount: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                        account.Deposit(depositAmount);
                    else
                        Console.WriteLine("Invalid amount.");
                    break;

                case "3":
                    Console.Write("Enter withdrawal amount: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                        account.Withdraw(withdrawAmount);
                    else
                        Console.WriteLine("Invalid amount.");
                    break;

                case "4":
                    Console.Write("Enter target currency (PLN / EUR / USD): ");
                    string newCurrency = Console.ReadLine();
                    account.ConvertCurrency(newCurrency);
                    break;

                case "5":
                    Console.WriteLine("Exiting the system...");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please choose 1-5.");
                    break;
            }
        }