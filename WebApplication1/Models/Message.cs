using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    //ReplyViewModel e vo AccountViewModels
    public class Message
    {
        [Key]
        public int Id { get; set; }

        // Sender (mentor)
        [Required]
        public string FromUserId { get; set; }
        public virtual ApplicationUser FromUser { get; set; }

        // Recipient (student)
        [Required]
        public string ToUserId { get; set; }
        public virtual ApplicationUser ToUser { get; set; }

        [StringLength(200)]
        public string Subject { get; set; }

        [Required]
        [StringLength(2000)]
        public string Body { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;
    }

}