namespace SchoolTransferProject.Models
{
    public class University
    {
        public string UniversityName { get; set; } = string.Empty;
        public string Major { get; set; } = string.Empty;
        public DateTime ApplicationDeadline { get; set; }
        public decimal MinimumGPA { get; set; }
        public List<string> RequiredCourses { get; set; } = new List<string>();

        public int MinimumTransferCredits { get; set; }

        public bool AcceptsTransferStudents { get; set; }
        public decimal ApplicationFee { get; set; }
        public string EnrollmentTerm { get; set; } = string.Empty;




        

    }
}
