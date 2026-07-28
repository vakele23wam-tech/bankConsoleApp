using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Encapsultion
{
    internal class EncapsulationSample
    {
        public static void Run()
        {
            {
                ConsoleColor defaultColor = Console.ForegroundColor;
                DateTime expiryDate = new DateTime(2030, 10, 31);
                //Console.WriteLine("Hello, World!");
                BankAccount bankAccount = new BankAccount(123456, "Vakele Ntshudu", AccountType.Savings, 680000, 67890123, expiryDate);

                Console.WriteLine($"FUTURE INNOVATION LAB BANK");
                Console.WriteLine($".............................");
                Console.WriteLine($"Welcome {bankAccount.AccountHolder}");
                Console.WriteLine($"Current Balance: {bankAccount.Balance}");
                
                Console.WriteLine(".......................");

                bool exitApp = false;
                while (!exitApp)
                {


                    Console.WriteLine("Would you like to make a transaction? (Y/N)");
                    string userInput = Console.ReadLine();

                    if (userInput.ToUpper() == "Y")
                    { 
                        if (bankAccount.Transactions.Count > 0)
                        { // e.e to show last transaction, we can use the Transactions property of the BankAccount class to access the list of transactions and display the most recent one.
                          // e.g  bankcoount.transactions.Length - 1 to get the index of the last transaction in the list, and then use that index to access the last transaction and display its details.
                            Transaction lastTransaction = bankAccount.Transactions[bankAccount.Transactions.Count - 1];
                            Console.WriteLine($"Last Transaction: Amount {lastTransaction.Amount} " +
                                $"Descreption {lastTransaction.Description}");
                        }
                        else
                        {
                            Console.WriteLine("No transactions have been made yet.");
                        }

                    Console.WriteLine("1. Deposit");
                    Console.WriteLine("2. Withdrawal");
                    Console.WriteLine("3. Bank Statement");
                    userInput = Console.ReadLine();

                        if (userInput == "1")
                        {
                            Console.WriteLine("How much do you want to Deposit?");
                            string userAmount = Console.ReadLine();

                            Console.WriteLine("What is your reference?");
                            string userReference = Console.ReadLine();

                            Console.WriteLine("What is your description?");
                            string userDescription = Console.ReadLine();

                            TransactionResult transactionResult = bankAccount.MakeDeposit(decimal.Parse(userAmount), userReference, userDescription);

                            if (transactionResult == TransactionResult.Successful)
                            {
                                Console.WriteLine($"Transaction Successful, your new balance is {bankAccount.Balance}:C");
                            }
                            else
                            {
                                Console.WriteLine("Transaction denied, please try again later");
                            }
                        }
                        else if (userInput == "2")
                        {
                            Console.WriteLine("How much do you want to Withdraw?");
                            string userAmount = Console.ReadLine();

                            Console.WriteLine("What is your reference?");
                            string userReference = Console.ReadLine();

                            Console.WriteLine("What is your description?");
                            string userDescription = Console.ReadLine();

                            TransactionResult transactionResult = bankAccount.MakeWithdrawal(decimal.Parse(userAmount), userReference, userDescription);

                            if (transactionResult == TransactionResult.Successful)
                            {
                                Console.WriteLine($"Transaction Successful, your new balance is {bankAccount.Balance}:C");
                            }
                            else if (transactionResult == TransactionResult.InsufficientFunds)
                            {
                                Console.WriteLine($"Insufficient Funds, your current balance is {bankAccount.Balance}:C");
                            }
                            else
                            {
                                Console.WriteLine("Transaction denied!");
                            }
                        }
                        else if (userInput == "3")
                        {
                            Console.WriteLine("Bank Statement");

                            foreach (Transaction transaction in bankAccount.Transactions)
                            {
                                if (transaction.TransactionType == TransactionType.Deposit)
                                {
                                    Console.ForegroundColor = ConsoleColor.Magenta;
                                }
                                else if (transaction.TransactionType == TransactionType.Withdrawal)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.White;
                                }


                                Console.WriteLine($"Transaction Date: {transaction.TransactionDateTime}, " +
                                    $"Amount: {transaction.Amount}, " +
                                    $"Description: {transaction.Description}," +
                                    $" Reference: {transaction.Reference}, " +
                                    $"Type: {transaction.TransactionType}, TransactionType: {transaction.TransactionType}");

                                Console.ForegroundColor = defaultColor;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Goodbye, have a nice day {bankAccount.AccountHolder}");
                        exitApp = true;
                    }
                    Console.WriteLine(); Console.WriteLine();
                    // bankAccount.MakeDeposit(4700, "Stipend", "UWC");
                    // Console.WriteLine(bankAccount.MakeDeposit(10000, "Salary", "Luvos"));

                }
            }
        }
    }
}
