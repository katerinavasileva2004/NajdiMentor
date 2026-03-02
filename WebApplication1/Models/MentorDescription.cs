using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
	public class MentorDescription
	{
        [Key]
        public int Id { get; set; }
        public virtual Student Student { get; set; }
        public virtual Mentor Mentor { get; set; }
        public virtual Project Project { get; set; }
        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
        public string Comment { get; set; }
        public ContactStatus Status { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}