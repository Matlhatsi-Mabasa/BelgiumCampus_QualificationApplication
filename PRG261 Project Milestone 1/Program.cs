using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG261_Project_Milestone_1
{
    internal class Program
    {
        enum Menu // To initialize the application // Humile (For the menu)
        {
            CaptureDetails = 1, // Mathlatsi
            DiscountQualification, // Mupo
            QualificationStatus,// Musa
            Exit
        }
        static void Main(string[] args)
        {
            Menu option = new Menu();

            // Instances from classes

            CaptureDetails captureDetails = new CaptureDetails();
            CheckDiscount checkDiscount = new CheckDiscount();
            QualificationStatus qualificationStatus = new QualificationStatus();
            
            do
            {
                Console.WriteLine("-----------------------Belgium Campus Cafeteria-----------------------");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("1. Capture Student details");
                Console.WriteLine("2. Check discount qualification");
                Console.WriteLine("3. Show qualification status");
                Console.WriteLine("4. Exit");
                Console.WriteLine();

                Console.Write("Select option: ");
                option = (Menu)int.Parse(Console.ReadLine());

                switch (option)
                {
                    case Menu.CaptureDetails:
                        Console.Clear();
                        captureDetails.StudentDetails(); // method of the CaptureDetails class invoked here 
                        break;
                    case Menu.DiscountQualification:
                        Console.Clear();
                        checkDiscount.EvaluateStudents();
                        break;
                    case Menu.QualificationStatus:
                        Console.Clear();
                        qualificationStatus.DisplayQualification();
                        break;
                    case Menu.Exit:
                        Console.WriteLine("Have A Good Day!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

            } while (option != Menu.Exit);

            Console.ReadKey();
        }
    }
}
