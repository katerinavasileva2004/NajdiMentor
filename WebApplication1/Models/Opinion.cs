using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    //OpinionViewModel vo AccountViewModels
    public enum OpinionStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class Opinion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StudentId { get; set; }
        public virtual Student Student { get; set; }

        [Required]
        public string MentorId { get; set; }
        public virtual Mentor Mentor { get; set; }

        [Required]
        [StringLength(2000)]
        public string Content { get; set; }

        public OpinionStatus Status { get; set; } = OpinionStatus.Pending;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class OpinionDto
    {
        public int Id { get; set; }
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string Content { get; set; }
        public OpinionStatus Status { get; set; }
        public DateTime Timestamp { get; set; }
    }

}
