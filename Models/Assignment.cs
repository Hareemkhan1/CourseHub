using System.ComponentModel.DataAnnotations;

namespace CourseHub.Models;

public class Assignment
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }

    public bool Completed { get; set; }

    public string Priority { get; set; } = "Medium";

    public int CourseId { get; set; }

    public Course? Course { get; set; }
}