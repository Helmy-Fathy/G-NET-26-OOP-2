using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_1
{
    public class Ticket
    {
        private string _movieName;
        private double _price;
        private static int ticketCounter = 0;
        public int TicketId { get; private set; }
        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }
        public string MovieName
        {
            get { return _movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _movieName = value;
            }
        }
        public double Price
        {
            get { return _price; }
            set
            {
                if (value > 0)
                    _price = value;
            }
        }
        public double PriceAfterTax
        {
            get { return _price + (_price * 0.14); }
        }


        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;      
            TicketId = ticketCounter;  

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public Ticket(string movieName) : this(movieName, TicketType.Standard, new SeatLocation('A', 1), 50.0)
        {
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        //public double CalcTotal(double taxPercent)
        //{
        //    return Price + (Price * (taxPercent / 100));
        //}

        //public void ApplyDiscount(ref double discountAmount)
        //{
        //    if (discountAmount > 0 && discountAmount <= Price)
        //    {
        //        Price -= discountAmount;
        //        discountAmount = 0;
        //    }
        //}

        public void PrintTicket()
        {
            Console.WriteLine($"Movie: {MovieName}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine($"Seat: {Seat}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Price After Tax (14%): {PriceAfterTax}");
        }

    }
}
