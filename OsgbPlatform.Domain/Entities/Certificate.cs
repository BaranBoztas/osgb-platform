using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Domain.Entities
{
    public class Certificate
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public Employee Employee { get; set; } = null!;

        public CertificateType Type { get; set; }

        // Only safety specialist certificates have a class.
        public CertificateClass? Class { get; set; }

        public string DocumentNumber { get; set; } = "";

        // Last valid day, inclusive.
        public DateOnly ValidUntil { get; set; }
    }
}
