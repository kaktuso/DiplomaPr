using System;

namespace Diploma1.Web.Models
{
    public class CertificateDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Holder { get; set; } = string.Empty;
    }
}
