using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_account_with_inheritence
{
    public class SavingAccount : BankAccount 
    {
        public SavingAccount(string accNumber, string pin, decimal interest, string branchCode)
            : base(accNumber, pin, interest, branchCode)
        {
        }
        
        public decimal CalculateInterest()
        {
            return balance * interestRate / 100;
        }

    }
}
