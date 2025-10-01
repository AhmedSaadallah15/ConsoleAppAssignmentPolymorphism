using ConsoleAppAssignmentPolymorphism.Classes;

namespace ConsoleAppAssignmentPolymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Num1

            static void Calc()
            {

                Calculator c1 = new Calculator ();

                c1.Add(1,2); // two int
                c1.Add (2,3,4); // three int 
                c1.Add(1.5 , 2.5); // two double


            }

            // Calc();

            #endregion

            #region Num2

            static void Rectangle()
            {

                Rectangle R1 = new Rectangle (); // default  =0
                Rectangle R2 = new Rectangle(10,20); // width = 10 and height = 20
                Rectangle R3 = new Rectangle(10); // both of them  = 10 


            }

            //Rectangle();

            #endregion

            #region Num3

            static void Complex()
            {
                Complex c1 = new Complex(10,20); 
                Complex c2 = new Complex(30,40);

                Complex c3 = c1 + c2;

                Console.WriteLine(c3); // real = 40 and imag = 60 



            }
            //  Complex();


            #endregion

            #region Num4

            static void EmployeeManager()
            {

                Employee emp1 = new Employee ("Ahmed" , 25) ;

                emp1.Work();

                Manager M1 = new Manager("Ali" , 26);

                M1.Work();


            }


            //EmployeeManager();

            #endregion


            #region Num5

            static void BaseClass ()
            {
                BaseClass b = new BaseClass ();
                b.DisplayMessage();

                DerivedClass1 d = new DerivedClass1 ();
                // here we made override on the method in the BaseClass to be have a new behiver
                // run time and diffrent singture 
                d.DisplayMessage();

                DerivedClass2 e = new DerivedClass2 ();
                // here we hide the method in the BaseClass and call the DerivedClass2 method 
                //compile time and same singture
                e.DisplayMessage();


            }

            // BaseClass();


            #endregion


            #region Num6

            static void Duration()
            {

                Duration D1 = new Duration(1, 10, 15);

                Console.WriteLine(D1);


                Duration D2 = new Duration(3600);

                Console.WriteLine(D2);

                Duration D3 = new Duration(7800);
                Console.WriteLine(D3);

                Duration D4 = new Duration(666);

                Console.WriteLine(D4);

                // operator + 

                D3 = D1 + D2;

                Console.WriteLine(D3);

                D3 = D1 + 7800;
                D3 = 666 + D2;


                D3++;
                D2--;
                D1 = D3 - D2;

                if(D1 > D2)
                {
                    Console.WriteLine($"{D1} is bigger");
                }


                DateTime Obj = (DateTime)D1;
                Console.WriteLine(Obj);

            }

            // Duration();
            #endregion


            #region Num7

            static void UserAndUserDTO()
            {

                User user1 = new User(1 , "ahmed", "ahmed@gmail.com" , "1234");

                // to dto 
                Console.WriteLine(user1.ToDTO());


                UserDTO userDto = new UserDTO(1, "ahmed", "ahmed@gmail.com");

                // to user 
                Console.WriteLine(userDto.FromDTO(userDto));





            }

            // UserAndUserDTO();

            #endregion

            #region Num8

            static void Payment()
            {

                Payment[] payments =
                {
                    new CreditCardPayment (100 , "1234-5678-9012"),
                    new CreditCardPayment (200,"123"),
                    new PayPalPayment (75 , "ahmed@gmail.com"),
                    new PayPalPayment(500 , "mai"),
                    new CashOnDeliveryPayment (1000 , "123 Main street"),
                    new CashOnDeliveryPayment (600," ")

                };


                foreach (var x in payments )
                {
                    Console.WriteLine( "payment ");

                    if (x.Validate())
                    {
                        x.ProcessPayment();
                    }else
                    {
                        Console.WriteLine("ERROR");
                    }

                }


            }



            //Payment();

            #endregion



            // polymorphism with this classe make use use all of them as payment 
            // paymet (the parent) make you in the run time find out the override in the child and call the child methods 
            // if we dont make polymorphism we had to deal with all classe alone and its not going to be dynamic 


        }
    }
}
