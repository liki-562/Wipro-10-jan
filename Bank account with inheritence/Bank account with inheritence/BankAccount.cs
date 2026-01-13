using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_account_with_inheritence
{
    internal class BankAccount
    {
            private string accountPIN;
            public string accountNumber;
            protected internal decimal interestRate;
            internal string bankBranchCode;
            protected decimal balance;
            public BankAccount(string accNumber, string pin, decimal interest, string branchCode)
            {
                accountNumber = accNumber;
                accountPIN = pin;
                interestRate = interest;
                bankBranchCode = branchCode;
            }

            public void Deposit(decimal amount)
            {
                balance += amount;


            }
    }
}
}
