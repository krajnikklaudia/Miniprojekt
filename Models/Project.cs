using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ZarzadzanieProjektamiAPI.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string Name { get; set; } = string.Empty; 

        public string Description { get; set; } = string.Empty; 

        public string OwnerId { get; set; }
        
        [ForeignKey("OwnerId")]
        public AppUser? Owner { get; set; }

        [JsonIgnore] 
        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}