using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG261_Project_Milestone_1
{
    internal class CaptureDetails
    {
        public string fullName;//the student's fullname
        public bool isResStdent;//is the student a res
        public int resYears;//number of years student lives there
        public int currentRes;//number of years student lives at current Res
        public double monthlyAlw;//Amount of money the students gets monthly
        public double avgMark;//Average mark of the student
        public static List<CaptureDetails> userInputs = new List<CaptureDetails>();//list to store the users inputs 

        public CaptureDetails()//empty constractor to invoke class in the main method
        {
            
        }

        public CaptureDetails(string fullName, bool isResStdent, int resYears, int currentRes, double monthlyAlw, double avgMark)//constractor for the variables
        {
            this.fullName = fullName;
            this.isResStdent = isResStdent;
            this.resYears = resYears;
            this.currentRes = currentRes;
            this.monthlyAlw = monthlyAlw;
            this.avgMark = avgMark;
        }
  
        public void StudentDetails()//method for capturing the students details
        {
            
            bool flag = true;

            while (flag)//execute the loop which will ask the users for their input.When the condition is false,the loop will terminate
            {
                Console.Write("Enter your full name: ");
                fullName = Console.ReadLine();//store user input
                Console.WriteLine();
                try
                {
                    Console.Write("Are you a resident student? (Y/N): ");
                    string response = Console.ReadLine();
                    if (response == "Y")
                    {
                        isResStdent = true;
                    }

                    else if (response == "N")
                    {
                        isResStdent = false;
                    }
                }
                catch (FormatException e) 
                {
                    Console.WriteLine("Select Y or N only.");
                }
                Console.WriteLine();

                Console.Write("How many years have you been on Residence?: ");
                resYears = int.Parse(Console.ReadLine());
                Console.WriteLine();

                Console.Write("How many years in your current res?: ");
                currentRes = int.Parse(Console.ReadLine());
                Console.WriteLine();

                Console.Write("How much is your monthly allowance: ");
                monthlyAlw = double.Parse(Console.ReadLine());
                Console.WriteLine();

                Console.Write("What is your average mark: ");
                avgMark = double.Parse(Console.ReadLine());
                Console.WriteLine();

                userInputs.Add(new CaptureDetails(fullName, isResStdent, resYears, currentRes, monthlyAlw, avgMark));//parsing the users input into the list/collection

                Console.WriteLine("Details Stored!");

                Console.Write("Do you want to capture any more applicants?(Y/N): ");
                string answer = Console.ReadLine();

                if(answer == "N")//when the condition is false, the loop will end
                {
                    flag = false;   
                }

            }
          
        }

    }
}