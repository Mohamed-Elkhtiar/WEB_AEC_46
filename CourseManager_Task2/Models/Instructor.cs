namespace CourseManager_Task2.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Address { get; set; }
        public int Salary { get; set; }

        public int dept_Id { get; set; }


        public int crs_Id { get; set; }

        public Department Department { get; set; }
        public Course Course { get; set; }

    }
}
