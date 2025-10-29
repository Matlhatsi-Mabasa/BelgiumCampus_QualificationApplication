using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG261_Project_Milestone_1
{
    internal class CheckDiscount
    {
        public void EvaluateStudents()
        {
            var students = CaptureDetails.userInputs;

            List<CaptureDetails> qualifiedStudents = new List<CaptureDetails>();
            int qualifiedCount = 0;
            int deniedCount = 0;

            foreach (var student in students)
            {
                if ((student.isResStdent && student.resYears > 1 || student.avgMark > 85)
                    && student.monthlyAlw <= 1000)
                {
                    qualifiedStudents.Add(student);
                    qualifiedCount++;
                }
                else
                {
                    deniedCount++;
                }
            }

            ShowStats(qualifiedStudents, qualifiedCount, deniedCount);
        }

        public void ShowStats(List<CaptureDetails> qualifiedStudents, int qualifiedCount, int deniedCount)
        {
            if (qualifiedStudents.Count > 0)
            {
                foreach (var student in qualifiedStudents)
                {
                    //Console.WriteLine($"{student.fullName} Avg mark: {student.avgMark}% Allowance: R{student.monthlyAlw}");
                }
            }

            Console.WriteLine($"{qualifiedCount} students qualified for the discount");
            Console.WriteLine($"{deniedCount} students did not qualify for the discount");
        }

    }
}
