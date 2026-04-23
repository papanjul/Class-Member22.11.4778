using System;

namespace LatihanMemberClass
{
    public class PlaneTicket
    {
        private string _origin = string.Empty;
        private string _destination = string.Empty;
        private double _cost;
        private string _currency = string.Empty;

        private const double RATE_USD_TO_IDR = 15000;

        public string Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }

        public string Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        public double Cost
        {
            get { return _cost; }
            set { _cost = value; }
        }

        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }

        public void PrintSummary()
        {
            Console.WriteLine($"Origin     : {_origin}");
            Console.WriteLine($"Destination: {_destination}");
            Console.WriteLine($"Cost       : {_cost} ({_currency})");

            if (_currency == "USD")
            {
                double rupiah = _cost * RATE_USD_TO_IDR;
                Console.WriteLine($"Convert to Rupiah: {rupiah}");
            }
            else if (_currency == "IDR")
            {
                double dolar = _cost / RATE_USD_TO_IDR;
                Console.WriteLine($"Convert to Dolar : {dolar}");
            }

            Console.WriteLine();
        }
    }
}