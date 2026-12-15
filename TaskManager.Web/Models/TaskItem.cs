using System.ComponentModel.DataAnnotations;

namespace TaskManager.Web.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A feladat címe kötelező.")]
    [StringLength(120, ErrorMessage = "A cím legfeljebb 120 karakter lehet.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A leírás legfeljebb 500 karakter lehet.")]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
