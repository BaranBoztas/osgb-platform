namespace OsgbPlatform.Domain.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public string Title { get; set; } = "";

        public bool IsActive { get; set; }

        public List<Certificate> Certificates { get; set; } = [];

        public List<Assignment> Assignments { get; set; } = [];
    }
}
