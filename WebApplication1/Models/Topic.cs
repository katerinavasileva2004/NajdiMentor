using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class Topic
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}