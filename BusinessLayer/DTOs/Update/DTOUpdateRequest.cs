using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BusinessLayer.DTOs.Update;
public record DTOUpdateRequest
{
    [MaxLength(255)]
    public string Title { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; }

    [DefaultValue(false)]
    public bool IsCompleted { get; set; } = false;

    [Required]
    public DateTime Due_date { get; set; }

    
    [Required]
    public DateTime Created_date { get; set; } = DateTime.Now;
}

