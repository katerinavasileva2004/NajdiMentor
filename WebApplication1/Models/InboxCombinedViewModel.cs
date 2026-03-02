using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class InboxCombinedViewModel
    {
        public bool IsMentor { get; set; }
        public bool IsStudent { get; set; }

        // Mentor requests (students contacting mentors) + student opinions
        public List<RequestItemDto> MentorRequests { get; set; } = new List<RequestItemDto>();

        // Messages for student (mentor -> student replies)
        public List<Message> StudentMessages { get; set; } = new List<Message>();
    }
}