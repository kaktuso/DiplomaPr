using System;

namespace Diploma1.Web.Models
{
    public class BriefingDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Instructor { get; set; } = string.Empty;
    }
}
