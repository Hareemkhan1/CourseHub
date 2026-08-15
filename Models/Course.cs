using System.ComponentModel.DataAnnotations;

namespace CourseHub.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string CourseName { get; set; } = "";

    [Required]
    [StringLength(20)]
    public string CourseCode { get; set; } = "";

    [Required]
    public string Instructor { get; set; } = "";

    public string Semester { get; set; } = "";

    public string Description { get; set; } = "";

    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}