using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
	public class Project
	{
        [Key]
        public int Id { get; set; }
        public string Type { get; set; }
        public int Duration { get; set; } //vremetraenje vo semestri
        public int TeamSize { get; set; }
        public virtual List<Student> TeamMembers { get; set; }
        [StringLength(1000, ErrorMessage = "Idea cannot exceed 1000 characters.")]
        public Subject Subject { get; set; }
        public string Idea { get; set; }
        public int Year { get; set; } //godina na student
    }
}