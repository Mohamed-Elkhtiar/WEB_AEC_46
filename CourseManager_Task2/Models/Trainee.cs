using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManager_Task2.Models
{
    public class Trainee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Address { get; set; }

        [ForeignKey("Department")]
        public int dept_Id { get; set; }
        public Department Department { get; set; }
        public List<CrsResult> Results { get; set; }

    }
}
