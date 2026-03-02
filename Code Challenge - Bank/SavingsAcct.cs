using System;
using System.Collections.Generic;
using System.Text;

namespace Code_Challenge___Bank
{
    internal class SavingsAcct : BaseClass
    {
        private int _withdrawcount = 0;                 //counts how many withdrawals we have so far
        private const decimal WITHDRAW_CHARGE = 2.0m;   //the charge if there are more than 3 withdrawals
        private const int WITHDRAW_LIMIT = 3;           //number of withdrawals that are free

        public decimal InterestRate                    //auto-generated property (no visible backing-field)
        { get; set; }

        public SavingsAcct(string fname, string lname, decimal initial, decimal interestRate)
            : base(fname, lname, initial)
        {
            InterestRate = interestRate;            //after calling the base class constructor we initialize the interestrate property.
        }
       
        public void ApplyInterest()
        {
            Balance += (Balance * InterestRate);
        }
        public override void Withdraw(decimal withdraw)
        {
            if (withdraw > Balance)
            {               //Don't allow overdraw - print a denial message
                Console.WriteLine("Attempt to overdraw savings - Denied");
            }
            else
            {
                base.Withdraw(withdraw);

                _withdrawcount++;                   //charge for more than 3 withdrawals
                if (_withdrawcount > WITHDRAW_LIMIT)
                {
                    Console.WriteLine("More than 3 withdrawals - extra charge");
                    base.Withdraw(WITHDRAW_CHARGE);
                }
            }
        }

        
    }
}
