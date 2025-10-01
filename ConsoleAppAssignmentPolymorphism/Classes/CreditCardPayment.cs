using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class CreditCardPayment : Payment
    {

        public string CardNumber { get; set; }

        public CreditCardPayment(decimal amount ,string cardNumber) : base (amount)
        {
            CardNumber = cardNumber;
        }


        public override bool Validate()
        {
            if(base.Validate() && !string.IsNullOrWhiteSpace(CardNumber) && CardNumber.Length > 12)
            {
                return true;
            }


            return false;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"The Payment Credit number {CardNumber} is working");
        }

    }
}
