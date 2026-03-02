using System;
using System.Collections.Generic;
using System.Text;

namespace Code_Challenge___Bank
{
    public class BaseClass              //can use protected here because then the code can be accessed by subclasses. 
    {
        private string _firstName;       //instance variables to hold data
        private string _lastName;
       
        public decimal Balance
        {
            get;set;
        }
       
        public BaseClass(string fname, string lname, decimal initial = 0.0m)      //constructor. 
        {
            _firstName = fname;
            _lastName = lname;
            Balance = initial;                        
        }
      
        public string AccountOwner          //this property is read-only. Therefore no setter.
        {
            get { return $"{_firstName} {_lastName}"; }
            //or write it like get=> $"{_firstName} {_lastName}";
        }
        public virtual void Deposit(decimal deposit)     // function that accepts a dec. arg (amount to deposit)
        {
            Balance += deposit;
        }
        public virtual void Withdraw(decimal withdraw) //function that accepts a dec. arg (amount to withdraw)
        {
            Balance -= withdraw;
        }
    }
}
