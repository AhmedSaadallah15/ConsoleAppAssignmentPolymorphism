using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class Payment
    {

        public decimal Amount { get; set; }

        public Payment(decimal amount)
        {
            Amount = amount;
        }


        public virtual bool Validate()
        {
            if (Amount > 0)
            {
                return true;
            }else
            {
                return false;
            }
        }



        public virtual void ProcessPayment()
        {
            Console.WriteLine("Processing a generic payment...");
        }





    }
}
