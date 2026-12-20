using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Data
{
    // Synthetic sample data; added only when the tables are empty.
    public static class SeedData
    {
        public static void Seed(DbContext context)
        {
            if (!context.Set<Customer>().Any())
            {
                context.Set<Customer>().AddRange(CreateCustomers());
                context.SaveChanges();
            }

            if (!context.Set<Employee>().Any())
            {
                context.Set<Employee>().AddRange(CreateEmployeesWithCertificates());
                context.SaveChanges();
            }

            if (!context.Set<Contract>().Any())
            {
                // Tracked, so EF links the new contracts to these rows instead of inserting them again.
                var customers = context.Set<Customer>().ToList();
                var employees = context.Set<Employee>().ToList();
                context.Set<Contract>().AddRange(CreateContractsWithAssignments(customers, employees));
                context.SaveChanges();
            }
        }

        // EF calls the sync or async version depending on how seeding was started; both are needed.
        public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
        {
            if (!await context.Set<Customer>().AnyAsync(cancellationToken))
            {
                context.Set<Customer>().AddRange(CreateCustomers());
                await context.SaveChangesAsync(cancellationToken);
            }

            if (!await context.Set<Employee>().AnyAsync(cancellationToken))
            {
                context.Set<Employee>().AddRange(CreateEmployeesWithCertificates());
                await context.SaveChangesAsync(cancellationToken);
            }

            if (!await context.Set<Contract>().AnyAsync(cancellationToken))
            {
                var customers = await context.Set<Customer>().ToListAsync(cancellationToken);
                var employees = await context.Set<Employee>().ToListAsync(cancellationToken);
                context.Set<Contract>().AddRange(CreateContractsWithAssignments(customers, employees));
                await context.SaveChangesAsync(cancellationToken);
            }
        }

        private static List<Customer> CreateCustomers() =>
        [
            new() { Name = "Örnek Metal Sanayi Ltd. Şti.", TaxNumber = "1000000001", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 120 },
            new() { Name = "Deneme Gıda A.Ş.", TaxNumber = "1000000002", HazardClass = HazardClass.Hazardous, EmployeeCount = 45 },
            new() { Name = "Test Yazılım Ltd. Şti.", TaxNumber = "1000000003", HazardClass = HazardClass.LowHazard, EmployeeCount = 12 }
        ];

        // Added through the navigation: the employee's Id is not known until it is saved.
        // Certificates 4 and 6 are already expired.
        private static List<Employee> CreateEmployeesWithCertificates() =>
        [
            new()
            {
                FullName = "Ayşe Örnek", Title = "İş Güvenliği Uzmanı", IsActive = true,
                Certificates = [new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.B, DocumentNumber = "ISG-B-000101", ValidUntil = new DateOnly(2028, 6, 30) }]
            },
            new()
            {
                FullName = "Mehmet Deneme", Title = "İşyeri Hekimi", IsActive = true,
                Certificates = [new() { Type = CertificateType.OccupationalPhysician, Class = null, DocumentNumber = "IH-000201", ValidUntil = new DateOnly(2027, 12, 31) }]
            },
            new()
            {
                FullName = "Zeynep Test", Title = "Diğer Sağlık Personeli", IsActive = true,
                Certificates = [new() { Type = CertificateType.OtherHealthPersonnel, Class = null, DocumentNumber = "DSP-000301", ValidUntil = new DateOnly(2029, 3, 31) }]
            },
            new()
            {
                FullName = "Ali Taslak", Title = "İş Güvenliği Uzmanı", IsActive = false,
                Certificates = [new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.C, DocumentNumber = "ISG-C-000401", ValidUntil = new DateOnly(2026, 1, 31) }]
            },
            new()
            {
                FullName = "Burak Deneme", Title = "İş Güvenliği Uzmanı", IsActive = true,
                Certificates = [new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.A, DocumentNumber = "ISG-A-000501", ValidUntil = new DateOnly(2029, 9, 30) }]
            },
            new()
            {
                FullName = "Elif Taslak", Title = "İş Güvenliği Uzmanı", IsActive = true,
                Certificates = [new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.C, DocumentNumber = "ISG-C-000601", ValidUntil = new DateOnly(2026, 3, 31) }]
            }
        ];

        // Linked through navigations and found by tax number / name, so no Ids are assumed.
        private static List<Contract> CreateContractsWithAssignments(List<Customer> customers, List<Employee> employees)
        {
            var metal = customers.Single(c => c.TaxNumber == "1000000001");
            var food = customers.Single(c => c.TaxNumber == "1000000002");
            var software = customers.Single(c => c.TaxNumber == "1000000003");

            var ayse = employees.Single(e => e.FullName == "Ayşe Örnek");
            var mehmet = employees.Single(e => e.FullName == "Mehmet Deneme");
            var zeynep = employees.Single(e => e.FullName == "Zeynep Test");
            var burak = employees.Single(e => e.FullName == "Burak Deneme");

            return
            [
                new()
                {
                    Customer = metal, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2026, 1, 1), ApprovedOn = new DateOnly(2026, 1, 3), MonthlyFee = 45_000.00m,
                    Assignments =
                    [
                        new() { Employee = burak, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = mehmet, Role = AssignmentRole.OccupationalPhysician },
                        new() { Employee = zeynep, Role = AssignmentRole.OtherHealthPersonnel }
                    ]
                },
                new()
                {
                    Customer = food, Status = ContractStatus.Draft,
                    StartDate = new DateOnly(2027, 1, 1), MonthlyFee = 12_500.00m
                },
                new()
                {
                    Customer = software, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2026, 6, 1), ApprovedOn = new DateOnly(2026, 6, 2), MonthlyFee = 6_000.00m,
                    Assignments = [new() { Employee = ayse, Role = AssignmentRole.SafetySpecialist }]
                }
            ];
        }
    }
}
