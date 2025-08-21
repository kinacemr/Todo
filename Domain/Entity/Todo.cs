using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Domain.Entity;
public class Todo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [MaxLength(255)]
    public string Title { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; }
    
    public bool IsCompleted { get; set; } = false;

    [Required]
    public DateTime Due_date { get; set; }

    [Required]
    public DateTime Created_date { get; set; } = DateTime.Now;

    [JsonIgnore]
    public AppUser appUser { get; } 

}
