using SchoolTransferProject.Models;
using System.Security.Cryptography.X509Certificates;

namespace SchoolTransferProject.Services
{
    public class EligibilityService
    {

        public bool CheckGPA(Applicant applicant, University university)
        {
            if (applicant.CumulativeGPA >= university.MinimumGPA )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CheckMajor(Applicant applicant, University university)
        {

            if  (applicant.IntendedMajor == university.Major)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CheckTransferCredit(Applicant applicant, University university)
        {
            if (applicant.CompletedCredits >= university.MinimumTransferCredits)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
            public bool CheckPrerequisites(Applicant applicant, University university)
        {
            foreach (var requiredCourse in university.RequiredCourses)
            {
                if (!applicant.CompletedCourses.Contains(requiredCourse))
                {
                    return false;
                }
            }
            return true;


           
        }
        

        public bool CheckApplicationDeadline(University university)
        {
            if (university.ApplicationDeadline >= DateTime.Today)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CheckTransferAvailability(University university)
        {
            return university.AcceptsTransferStudents;
        }

       public bool CheckEligibility(Applicant applicant, University university)
        {
            return CheckGPA(applicant, university) && CheckMajor(applicant, university) && CheckTransferCredit(applicant, university) && CheckPrerequisites(applicant, university) && CheckApplicationDeadline(university) && CheckTransferAvailability(university);

        }



            
        }

    }
