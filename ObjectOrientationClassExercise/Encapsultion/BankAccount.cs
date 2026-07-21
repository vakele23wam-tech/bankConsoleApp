using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Encapsultion
{
    internal class BankAccount
    {
        public int AccountNumber { get; set; }
        public string AccountHolder { get; set; }
        public AccountType AccountType { get; set; }
        public decimal Balance { get; set; }
        public int CardNumber { get; set; }
        public DateTime CardExpiryDate { get; set; }

        // A list of transactions associated with the bank account. This property is used to store the history of transactions made on the account.
        public List<Transaction> Transactions { get; set; }

        // constructor: is a special method that is called when an object is created. It is used to initialize the object's properties.
        public BankAccount(int accountNumber, string accountHolder, AccountType accountType, decimal balance, int CardNumber, DateTime CardExiryDate)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            AccountType = accountType;
            Balance = balance;
            this.CardNumber = CardNumber;
            this.CardExpiryDate = CardExiryDate;

            Transactions = new List<Transaction>();
        }

        public TransactionResult MakeDeposit(decimal amount, string reference, string description)
        {
            Balance = Balance + amount;

            Transaction transaction = new Transaction(amount, description, reference, TransactionType.Deposit, DateTime.Now);

            Transactions.Add(transaction);
            return TransactionResult.Successful;
        }

        public TransactionResult MakeWithdrawal(decimal amount, string reference, string description)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Transaction transaction = new Transaction(amount, description, reference, TransactionType.Withdrawal, DateTime.Now);


                Transactions.Add(transaction);
                return TransactionResult.Successful;
            }
            else
            {
                // enum TransactionResult is used to indicate the result of a transaction. In this case, it indicates that the withdrawal was unsuccessful due to insufficient funds.
                /*TransactionResult result =*/ return TransactionResult.InsufficientFunds;
            }
        }
    }
}
