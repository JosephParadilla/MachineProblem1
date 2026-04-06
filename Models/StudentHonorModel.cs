namespace Paradilla_MachineProblem1.Models
{
    public class StudentHonor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Grade { get; set; }
        public string Honor { get; set; }

        public int GetId() => Id;
        public string GetName() => Name;
        public int GetGrade() => Grade;
        public string GetHonor() => Honor;
    }
}