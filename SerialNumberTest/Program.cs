using System;
using NumberGenerator;

namespace DifferentSerialNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            ProduceNumber(GetRandomDateTime());
        }

        static void ProduceNumber()
        {


            Console.WriteLine(SerialNumberGenerator.GetSerialNumberFromSecondOfYear());
            Console.WriteLine(SerialNumberGenerator.GetSerialNumberFromSecondOfDay());

            Console.ReadLine();

            
            //ProduceNumber();
        }

        static void ProduceNumber(DateTime date)
        {
            string serialNumber = SerialNumberGenerator.GetSerialNumberFromSecondOfYear(date);
            PrintNumbers(serialNumber, 100000);
        }

        static void PrintNumbers(string serialNumber, int repeat)
        {
            for (int i = 0; i < repeat; i++)
            {
                Console.WriteLine(serialNumber);
                serialNumber = SerialNumberGenerator.IncrementSerialNumber(serialNumber);
            }

            Console.ReadLine();

            PrintNumbers(serialNumber, repeat);
        }

        static int GetDaysInMonth(int month)
        {
            switch (month)
            {
                case 1:
                    return 31;
                case 2:
                    return 28;
                case 3:
                    return 31;
                case 4:
                    return 30;
                case 5:
                    return 31;
                case 6:
                    return 30;
                case 7:
                    return 31;
                case 8:
                    return 31;
                case 9:
                    return 30;
                case 10:
                    return 31;
                case 11:
                    return 30;
                case 12:
                    return 31;
                default:
                    return 0;
            }
        }

        static DateTime GetRandomDateTime()
        {
            Random r = new Random();
            int year = r.Next(1980, 2125);
            int month = r.Next(1, 12);
            int day = r.Next(1, GetDaysInMonth(month));

            int hour = r.Next(23);
            int minute = r.Next(59);
            int second = r.Next(59);

            DateTime date = new DateTime(year, month, day, hour, minute, second);

            return date;
        }
    }
}
