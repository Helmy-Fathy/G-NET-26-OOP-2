using G_NET_26_OOP_1;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_NET_26_OOP_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 02 : Practical (Extending the Movie Ticket Booking System)

            Cinema cinema = new Cinema();

            Console.WriteLine("========== Ticket Booking ==========");

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\nEnter data for Ticket {i}:");

                Console.Write("Movie Name: ");
                string movieName = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                int typeInput = int.Parse(Console.ReadLine());
                TicketType type = (TicketType)typeInput;

                Console.Write("Seat Row (A-Z): ");
                char row = Console.ReadLine()[0];

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                SeatLocation seat = new SeatLocation(row, number);
                Ticket ticket = new Ticket(movieName, type, seat, price);
                cinema.AddTicket(ticket);
            }

            Console.WriteLine("\n========== All Tickets ==========");
            for (int i = 0; i < 3; i++)
            {
                Ticket t = cinema[i];
                Console.WriteLine($"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat} | Price: {t.Price} EGP | After Tax: {t.PriceAfterTax} EGP ");
            }

            Console.WriteLine("\n========== Search by Movie ==========");
            Console.Write("Enter movie name to search: ");
            string searchName = Console.ReadLine();

            Ticket found = cinema[searchName];
            if (found != null)
                Console.WriteLine($"Found: Ticket #{found.TicketId} | {found.MovieName} | {found.Type} | Seat: {found.Seat} | Price: {found.Price} EGP");
            else
                Console.WriteLine("Not found.");

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine($"\nBooking Reference 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}");

            double groupTotal = BookingHelper.CalcGroupDiscount(5, 80.0);
            Console.WriteLine($"\nGroup Discount (5 tickets x 80 EGP): {groupTotal} EGP (10% off applied)");

            #endregion


        }


        #region Part 01 : Theoretical Questions
        #region Q1
        //Q1 : Consider the following class:
        //public class BankAccount
        //{
        //    public string Owner;
        //    public double Balance;

        //    public void Withdraw(double amount)
        //    {
        //        Balance -= amount;
        //    }
        //}
        //a) Identify at least two problems with this design from an encapsulation perspective.
        //a)=> - Both Owner and Balance fields are public, meaning any external code can read or modify them freely without any control or validation. 
        //    - The Withdraw method has no validation. it performs no checks before modifying Balance.It allows withdrawing a negative amount(effectively depositing),withdrawing more than the available balance, or withdrawing zero . 

        //b) Describe how you would fix this class to follow proper encapsulation principles. You do not need to write the full code.
        //b)=> - I would make Owner and Balance private fields ,Expose them through public properties with controlled access .
        //     - Add validation logic inside Withdraw: check that amount > 0 and that amount <= Balance before performing the subtraction .

        //c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
        //c)=> Exposing public fields is bad because it removes the class's ability to control, validate, or protect its own data.
        //     Any external code can freely read or modify internal state, breaking the object's data integrity.

        #endregion

        #region Q2
        //Q02 : What is the difference between a field and a property in C#?
        //Can a property contain logic? Give an example of a read-only property that returns a calculated value.
        // - Field : Direct data storage , No validation , Breaks encapsulation .
        // - Property : Controlled access , Can validate , Enforces encapsulation .
        // - Yes,a property can contain logic
        //private int quantity;
        //private decimal unitPrice;
        //public decimal TotalPrice          
        //{
        //    get { return quantity * unitPrice; }  
        //}

        #endregion

        #region Q3
        //Q3 : Look at the following code and answer the questions below:
        //public class StudentRegister 
        //{
        //    private string[] names = new string[5];
        //    public string this[int index]
        //    {
        //        get { return names[index]; }
        //        set { names[index] = value; }
        //    }
        //}
        //a) What is `this[int index]` called? Explain its purpose.
        //a)=> It's a special type of propertied called 'Indexer' ,An indexer lets an object be accessed using array-like syntax ([]), just like lists or arrays.

        //b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
        //b)=> It would throw an IndexOutOfRangeException since the array only has 5 Items . To make it safer,i would add a bounds check in the setter :
        // set { if (index >= 0 && index<names.Length) names[index] = value; }

        //c) Can a class have more than one indexer? If yes, give an example of when that would be useful.
        //c)=> Yes, a class can have multiple indexers as long as they have different parameter list (method overloading). 
        //c)=> StudentRegister could have one indexer that takes an int (access by position) and another that takes a string (access by student name),
        // which would be useful when we want to look up a student either by their index or by their name. 

        #endregion

        #region Q4
        //Q4 : Consider the following code and answer the questions below:
        //public class Order
        //{
        //    public static int TotalOrders = 0;
        //    public string Item;
        //    public Order(string item) 
        //    {
        //        Item = item;
        //        TotalOrders++;
        //    }
        //}

        //a) What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?
        //a)=>The static keyword means that `TotalOrders` belongs to the class itself, not to a specific object instance.
        //- `TotalOrders`(Static member):Belongs to the class , One shared copy for all , Lives as long as the app 
        //- `Item` field(Instance member):Belongs to an object , Each object has its own copy , Lives as long as the object

        //b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
        //b)=> No, a static method inside the Order class cannot access the Item field directly.
        // This is because a static method belongs to the class itself, not to any specific instance.
        // The Item field (non-static) belongs to a specific object , it only exists when an Order object is created.
        #endregion
        #endregion



    }
}
