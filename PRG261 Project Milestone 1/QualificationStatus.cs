using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG261_Project_Milestone_1
{
    internal class QualificationStatus
    {  
        public void DisplayQualification()
        {
            var applicants = CaptureDetails.userInputs;

            for (int i = 0; i < CaptureDetails.userInputs.Count; i++) 
            {
                var applicant = applicants[i];

                bool qualified = ((applicant.isResStdent && applicant.resYears > 1 || applicant.avgMark > 85)
                    && applicant.monthlyAlw <= 1000);

                Console.WriteLine($"Student {i + 1}");
                Console.WriteLine();

                Console.WriteLine($"Full name: {applicant.fullName}");
                Console.WriteLine();

                Console.WriteLine($"Resident student: {(applicant.isResStdent? "Yes" : "No")}");
                Console.WriteLine();

                Console.WriteLine($"Years on residence: {applicant.resYears}");
                Console.WriteLine();

                Console.WriteLine($"Years on current residence {applicant.currentRes}");
                Console.WriteLine();

                Console.WriteLine($"Monthly allowance: R{applicant.monthlyAlw}");
                Console.WriteLine();

                Console.WriteLine($"Average mark: {applicant.avgMark}%");
                Console.WriteLine();

                Console.WriteLine($"Status: {(qualified? "Qualified" : "Not Qualified" )}");

                Console.WriteLine("-----------------------------------------------------------");

            }
        }
    }
}
