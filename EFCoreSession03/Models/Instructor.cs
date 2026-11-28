using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreSession03.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Bio { get; set; }

        public DateTime JoinedDate { get; set; }

        // Navigation Property
        public ICollection<Course> Courses { get; set; }
            = new List<Course>();
    }
}

