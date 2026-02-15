using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ZarzadzanieProjektamiAPI.Models
{
    public class ProjectTask
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty; 

        public string Status { get; set; } = "Do zrobienia"; 
        public int ProjectId { get; set; }
        
        [ForeignKey("ProjectId")]
        [JsonIgnore] 
        public Project? Project { get; set; }

        
        public string? AssignedUserId { get; set; }
        
        [ForeignKey("AssignedUserId")]
        public AppUser? AssignedUser { get; set; }
    }
}