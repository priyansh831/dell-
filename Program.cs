using System;
namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("SAAS BILLING SYSTEM  : ");



            Console.Write("Enter  Name: ");
            string tName = Console.ReadLine();

            Console.WriteLine("Select Billing Strategy:");
            Console.WriteLine("1-Flat Rate");
            Console.WriteLine("2-Usage Based ");

            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            decimal billAmount = 0;
            if (choice == "1")
            {
                billAmount = 500;
            }
            else
            {
                Console.Write("Enter current usage units: ");
                decimal usage = Convert.ToDecimal(Console.ReadLine());
                billAmount = usage * 2;
            }


            Console.WriteLine("Invoice :");

            string status = "Draft";
            Console.WriteLine($"Current Status: {status}");
            Console.WriteLine("Enter to Finalize...");
            Console.ReadLine();

            status = "Finalized";
            Console.WriteLine($"Invoice Locked. Amount Due: ${billAmount}");
            Console.WriteLine($"Current Status: {status}");
            Console.WriteLine("Enter to Process Paymen.");
            Console.ReadLine();

            status = "Paid";
            Console.WriteLine($"Payment Received! Final Status: {status}");


            Console.WriteLine("Process Complete!  ");

            Console.ReadLine();
        }
    }
}



