using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BusinessLayer.DTOs.Create;
public record DTOCreateRequest
{
    [MaxLength(255)]
    public string Title { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; }

    [JsonIgnore]
    [DefaultValue(false)]
    public bool IsCompleted { get; set; } = false;

    [Required]
    public DateTime Due_date { get; set; }

    [JsonIgnore]
    [Required]
    public DateTime Created_date { get; set; } = DateTime.Now;
}

