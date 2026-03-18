namespace CourseManager_Task2.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Degree { get; set; }
        public int hours { get; set; }
        public int MinDegree { get; set; }
        public int dept_Id { get; set; }
        public Department Department { get; set; }
        public List<Instructor> Instructors { get; set; }
        public List<CrsResult> Results { get; set; }


    }
}
