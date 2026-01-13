using System;
using System.Net.NetworkInformation;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;


Console.WriteLine("Welcome to Bank account management Sysytem");

Bank_account_with_inheritence.SavingAccount savingAcc = new Bank_account_with_inheritence.SavingAccount("SA123", "1234", 5.0m, "BR001");
savingAcc.Deposit(1000);
decimal interest = savingAcc.CalculateInterest();
Console.WriteLine($"Interest for Saving Account: {interest}");

BankAudit.CorporateAccount corpAcc = new BankAudit.CorporateAccount("CA123", "5678", 7.0m, "BR002");
corpAcc.Deposit(5000);
corpAcc.ApplyCorporateInterest();
Console.WriteLine("Corporate Account interest applied successfully.");