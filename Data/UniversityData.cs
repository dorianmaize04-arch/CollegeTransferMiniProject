using SchoolTransferProject.Models;

namespace SchoolTransferProject.Data
{
    public class UniversityData

    {
        public List<University> Universities { get; set; } = new List<University>()
{
    new University()
    {
        UniversityName = "UW Seattle",
        Major = "Computer Science",
        MinimumGPA = 3.5m,
        ApplicationDeadline = new DateTime(2027, 2, 15),
        RequiredCourses = new List<string>()
        {
            "Calculus I",
            "Calculus II",
            "Physics I",
            "Programming I",
            "Programming II"
        },
        MinimumTransferCredits = 60,
        AcceptsTransferStudents = true,
        ApplicationFee = 80m,
        EnrollmentTerm = "Fall 2027"
    },

    new University()
    {
        UniversityName = "UW Bothell",
        Major = "Computer Science",
        MinimumGPA = 3.0m,
        ApplicationDeadline = new DateTime(2027, 4, 1),
        RequiredCourses = new List<string>()
        {
            "Calculus I",
            "Calculus II",
            "Programming I",
            "Programming II"
        },
        MinimumTransferCredits = 45,
        AcceptsTransferStudents = true,
        ApplicationFee = 75m,
        EnrollmentTerm = "Fall 2027"
    },

    new University()
    {
        UniversityName = "Bellevue College",
        Major = "Computer Science",
        MinimumGPA = 2.75m,
        ApplicationDeadline = new DateTime(2027, 6, 1),
        RequiredCourses = new List<string>()
        {
            "Calculus I",
            "Programming I",
            "Programming II"
        },
        MinimumTransferCredits = 45,
        AcceptsTransferStudents = true,
        ApplicationFee = 50m,
        EnrollmentTerm = "Fall 2027"
    },

    new University()
    {
        UniversityName = "Washington State University",
        Major = "Computer Science",
        MinimumGPA = 2.5m,
        ApplicationDeadline = new DateTime(2027, 7, 1),
        RequiredCourses = new List<string>()
        {
            "Calculus I",
            "Physics I",
            "Programming I"
        },
        MinimumTransferCredits = 30,
        AcceptsTransferStudents = true,
        ApplicationFee = 70m,
        EnrollmentTerm = "Fall 2027"
    },

    new University()
    {
        UniversityName = "University of Texas at Dallas",
        Major = "Computer Science",
        MinimumGPA = 3.25m,
        ApplicationDeadline = new DateTime(2027, 5, 1),
        RequiredCourses = new List<string>()
        {
            "Calculus I",
            "Calculus II",
            "Physics I",
            "Programming I",
            "Programming II",
            "Discrete Mathematics"
        },
        MinimumTransferCredits = 42,
        AcceptsTransferStudents = true,
        ApplicationFee = 75m,
        EnrollmentTerm = "Fall 2027"
    }
};
    };


}

