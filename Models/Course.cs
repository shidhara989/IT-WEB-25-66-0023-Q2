using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LecturerName { get; set; } = string.Empty;
        
        // Navigation property for the relationship
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
} 