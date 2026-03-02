using System;
using System.Collections.Generic;
using System.Text;

namespace Code_Challenge___Bank
{
    internal class CheckingAcct : BaseClass
    {
        private const decimal OVERDRAW_CHARGE = 35.0m;
        //declaring a constant value. Allows me to change the value in just one place in the future if needed.
        public CheckingAcct(string fname, string lname, decimal initial)    //the constructor calls the base class 
            : base(fname, lname, initial)                                   //and doesnt need to do any further initialization here.
        {           
        }

        public override void Withdraw(decimal withdraw) //override the withdraw function because if the user overdraws the account I need to 
        {                                               //add an extra charge. Then I call the base function to actually withdraw the money
            if (withdraw > Balance)
            { withdraw += OVERDRAW_CHARGE; }
            base.Withdraw(withdraw);
            Console.WriteLine("Overdraw - extra charge");
        }
    }
}
