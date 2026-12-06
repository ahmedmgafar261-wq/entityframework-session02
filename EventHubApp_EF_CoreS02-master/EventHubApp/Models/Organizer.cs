using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHubApp.Models
{
    [Table("EventOrganizers")]
    internal class Organizer
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? CompanyName { get; set; }

        public bool IsVerified { get; set; }

        // 1-to-1 with OrganizerProfile
        public OrganizerProfile? Profile { get; set; }

        // 1-to-Many with Event
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
