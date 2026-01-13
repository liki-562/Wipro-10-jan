using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAudit
{
    
    public class CorporateAccount : Bank_account_with_inheritence.BankAccount
        {
            public CorporateAccount(string accNumber, string pin, decimal interest, string branchCode)
                : base(accNumber, pin, interest, branchCode)
            {
                

            }

            public void ApplyCorporateInterest()
            {
                balance += balance * interestRate / 100;
            }

            



        
    }
}
