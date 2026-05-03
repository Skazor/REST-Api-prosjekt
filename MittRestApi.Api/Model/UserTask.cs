using System.ComponentModel.DataAnnotations;

namespace MittRestApi.Api.Model;

public class UserTask
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime DueDate { get; set; }
}