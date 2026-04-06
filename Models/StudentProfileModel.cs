namespace Paradilla_MachineProblem1.Models
{
    public class StudentProfile
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public int Grade { get; set; }

        // Methods to return data (as requested)
        public int GetId() => Id;
        public string GetName() => Name;
        public string GetCourse() => Course;
        public int GetGrade() => Grade;
    }
}