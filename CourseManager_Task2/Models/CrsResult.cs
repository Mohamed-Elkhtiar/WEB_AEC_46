namespace CourseManager_Task2.Models
{
    public class CrsResult
    {
        public int Id { get; set; }
        public int Degree { get; set; }

        // Foreign Keys
        public int Crs_Id { get; set; }
        public int Trainee_Id { get; set; }

        // Navigation
        public Course Course { get; set; }
        public Trainee Trainee { get; set; }
    }
}
