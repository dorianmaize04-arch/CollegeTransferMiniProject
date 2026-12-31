namespace SchoolTransferProject.Models
{
    public class Applicant
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public decimal? CumulativeGPA { get; set; }
        public string IntendedMajor { get; set; } = string.Empty;

        public decimal CompletedCredits { get; set; }
        public List<string> CompletedCourses { get; set; } = new List<string>();



    }
}
