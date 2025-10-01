using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class CashOnDeliveryPayment : Payment
    {
        public string Address { get; set; }


        public CashOnDeliveryPayment(decimal amount,string address) : base (amount)
        {
            Address = address;
        }


        public override bool Validate()
        {
            if(base.Validate() && !string.IsNullOrWhiteSpace(Address))
            {
                return true;
            }

            return false;   
        }


        public override void ProcessPayment()
        {
            Console.WriteLine($"cash will be collected the amount : {Amount} on delivery with address {Address}");
        }


    }
}
