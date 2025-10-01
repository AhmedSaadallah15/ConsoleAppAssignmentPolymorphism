using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class PayPalPayment : Payment
    {

        public string? Email { get; set; }


        public PayPalPayment(decimal amount ,string? email) : base(amount)
        {
            Email = email;
        }


        public override bool Validate()
        {
            if (base.Validate() && !string.IsNullOrWhiteSpace(Email) && Email.Contains("@"))
            {
                return true;
            }

            return false;


        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"paypal with an email { Email } is in process ");
        }



    }
}
