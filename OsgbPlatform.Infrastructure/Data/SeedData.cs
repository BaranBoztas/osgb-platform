using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Domain.Entities;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Infrastructure.Data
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
                context.Set<Employee>().AddRange(CreateEmployeesWithCertificates(DateOnly.FromDateTime(DateTime.Today)));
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
                context.Set<Employee>().AddRange(CreateEmployeesWithCertificates(DateOnly.FromDateTime(DateTime.Today)));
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
            new() { Name = "Test Yazılım Ltd. Şti.", TaxNumber = "1000000003", HazardClass = HazardClass.LowHazard, EmployeeCount = 12 },
            new() { Name = "Örnek Kırtasiye Ltd. Şti.", TaxNumber = "2000000001", HazardClass = HazardClass.LowHazard, EmployeeCount = 8 },
            new() { Name = "Deneme Mobilya A.Ş.", TaxNumber = "2000000002", HazardClass = HazardClass.Hazardous, EmployeeCount = 35 },
            new() { Name = "Test İnşaat Ltd. Şti.", TaxNumber = "2000000003", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 85 },
            new() { Name = "Taslak Danışmanlık Ltd. Şti.", TaxNumber = "2000000004", HazardClass = HazardClass.LowHazard, EmployeeCount = 15 },
            new() { Name = "Örnek Tekstil A.Ş.", TaxNumber = "2000000005", HazardClass = HazardClass.Hazardous, EmployeeCount = 140 },
            new() { Name = "Deneme Kimya A.Ş.", TaxNumber = "2000000006", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 210 },
            new() { Name = "Test Muhasebe Ltd. Şti.", TaxNumber = "2000000007", HazardClass = HazardClass.LowHazard, EmployeeCount = 6 },
            new() { Name = "Taslak Lojistik A.Ş.", TaxNumber = "2000000008", HazardClass = HazardClass.Hazardous, EmployeeCount = 60 },
            new() { Name = "Örnek Madencilik A.Ş.", TaxNumber = "2000000009", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 320 },
            new() { Name = "Deneme Kitabevi Ltd. Şti.", TaxNumber = "2000000010", HazardClass = HazardClass.LowHazard, EmployeeCount = 9 },
            new() { Name = "Test Ambalaj Ltd. Şti.", TaxNumber = "2000000011", HazardClass = HazardClass.Hazardous, EmployeeCount = 48 },
            new() { Name = "Taslak Döküm Sanayi A.Ş.", TaxNumber = "2000000012", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 95 },
            new() { Name = "Örnek Turizm Ltd. Şti.", TaxNumber = "2000000013", HazardClass = HazardClass.LowHazard, EmployeeCount = 22 },
            new() { Name = "Deneme Matbaa Ltd. Şti.", TaxNumber = "2000000014", HazardClass = HazardClass.Hazardous, EmployeeCount = 27 },
            new() { Name = "Test Boya Sanayi A.Ş.", TaxNumber = "2000000015", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 70 },
            new() { Name = "Taslak Emlak Ltd. Şti.", TaxNumber = "2000000016", HazardClass = HazardClass.LowHazard, EmployeeCount = 5 },
            new() { Name = "Örnek Fırıncılık Ltd. Şti.", TaxNumber = "2000000017", HazardClass = HazardClass.Hazardous, EmployeeCount = 18 },
            new() { Name = "Deneme Geri Dönüşüm A.Ş.", TaxNumber = "2000000018", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 55 },
            new() { Name = "Test Reklam Ltd. Şti.", TaxNumber = "2000000019", HazardClass = HazardClass.LowHazard, EmployeeCount = 11 },
            new() { Name = "Taslak Plastik Ltd. Şti.", TaxNumber = "2000000020", HazardClass = HazardClass.Hazardous, EmployeeCount = 64 },
            new() { Name = "Örnek Enerji A.Ş.", TaxNumber = "2000000021", HazardClass = HazardClass.VeryHazardous, EmployeeCount = 150 },
            new() { Name = "Deneme Sigorta Ltd. Şti.", TaxNumber = "2000000022", HazardClass = HazardClass.LowHazard, EmployeeCount = 14 }
        ];

        // Added through the navigation: the employee's Id is not known until it is saved.
        // Certificates 4 and 6 are already expired; from 7 on, dates are relative to the seeding day so the expiry report is never empty.
        private static List<Employee> CreateEmployeesWithCertificates(DateOnly today) =>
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
            },
            new()
            {
                FullName = "Selin Örnek", Title = "İş Güvenliği Uzmanı", IsActive = true,
                Certificates =
                [
                    new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.B, DocumentNumber = "ISG-B-000701", ValidUntil = today.AddDays(-40) },
                    new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.A, DocumentNumber = "ISG-A-000702", ValidUntil = today.AddYears(3) }
                ]
            },
            new()
            {
                FullName = "Can Deneme", Title = "İşyeri Hekimi", IsActive = true,
                Certificates = [new() { Type = CertificateType.OccupationalPhysician, Class = null, DocumentNumber = "IH-000801", ValidUntil = today.AddDays(24) }]
            },
            new()
            {
                FullName = "Derya Test", Title = "İş Güvenliği Uzmanı", IsActive = true,
                Certificates = [new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.C, DocumentNumber = "ISG-C-000901", ValidUntil = today.AddDays(12) }]
            },
            new()
            {
                FullName = "Emre Taslak", Title = "Diğer Sağlık Personeli", IsActive = true,
                Certificates = [new() { Type = CertificateType.OtherHealthPersonnel, Class = null, DocumentNumber = "DSP-001001", ValidUntil = today.AddDays(45) }]
            },
            new()
            {
                FullName = "Gizem Örnek", Title = "İş Güvenliği Uzmanı", IsActive = true,
                Certificates = [new() { Type = CertificateType.SafetySpecialist, Class = CertificateClass.B, DocumentNumber = "ISG-B-001101", ValidUntil = today.AddDays(75) }]
            },
            new()
            {
                FullName = "Kerem Test", Title = "İşyeri Hekimi", IsActive = false,
                Certificates = [new() { Type = CertificateType.OccupationalPhysician, Class = null, DocumentNumber = "IH-001201", ValidUntil = today.AddYears(2) }]
            }
        ];

        // Linked through navigations and found by tax number / name, so no Ids are assumed.
        private static List<Contract> CreateContractsWithAssignments(List<Customer> customers, List<Employee> employees)
        {
            var metal = customers.Single(c => c.TaxNumber == "1000000001");
            var food = customers.Single(c => c.TaxNumber == "1000000002");
            var software = customers.Single(c => c.TaxNumber == "1000000003");
            var stationery = customers.Single(c => c.TaxNumber == "2000000001");
            var furniture = customers.Single(c => c.TaxNumber == "2000000002");
            var construction = customers.Single(c => c.TaxNumber == "2000000003");
            var consulting = customers.Single(c => c.TaxNumber == "2000000004");
            var textile = customers.Single(c => c.TaxNumber == "2000000005");
            var chemicals = customers.Single(c => c.TaxNumber == "2000000006");
            var accounting = customers.Single(c => c.TaxNumber == "2000000007");
            var logistics = customers.Single(c => c.TaxNumber == "2000000008");
            var mining = customers.Single(c => c.TaxNumber == "2000000009");
            var packaging = customers.Single(c => c.TaxNumber == "2000000011");
            var foundry = customers.Single(c => c.TaxNumber == "2000000012");
            var tourism = customers.Single(c => c.TaxNumber == "2000000013");
            var paint = customers.Single(c => c.TaxNumber == "2000000015");
            var bakery = customers.Single(c => c.TaxNumber == "2000000017");

            var ayse = employees.Single(e => e.FullName == "Ayşe Örnek");
            var mehmet = employees.Single(e => e.FullName == "Mehmet Deneme");
            var zeynep = employees.Single(e => e.FullName == "Zeynep Test");
            var burak = employees.Single(e => e.FullName == "Burak Deneme");
            var selin = employees.Single(e => e.FullName == "Selin Örnek");
            var can = employees.Single(e => e.FullName == "Can Deneme");
            var derya = employees.Single(e => e.FullName == "Derya Test");
            var emre = employees.Single(e => e.FullName == "Emre Taslak");
            var gizem = employees.Single(e => e.FullName == "Gizem Örnek");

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
                },
                new()
                {
                    Customer = chemicals, Status = ContractStatus.Ended,
                    StartDate = new DateOnly(2024, 3, 1), EndDate = new DateOnly(2025, 2, 28), ApprovedOn = new DateOnly(2024, 3, 4), MonthlyFee = 52_000.00m,
                    Assignments =
                    [
                        new() { Employee = burak, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = mehmet, Role = AssignmentRole.OccupationalPhysician },
                        new() { Employee = zeynep, Role = AssignmentRole.OtherHealthPersonnel }
                    ]
                },
                new()
                {
                    Customer = chemicals, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2025, 3, 1), ApprovedOn = new DateOnly(2025, 2, 27), MonthlyFee = 64_000.00m,
                    Assignments =
                    [
                        new() { Employee = burak, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = mehmet, Role = AssignmentRole.OccupationalPhysician },
                        new() { Employee = emre, Role = AssignmentRole.OtherHealthPersonnel }
                    ]
                },
                new()
                {
                    Customer = construction, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2025, 9, 1), EndDate = new DateOnly(2027, 8, 31), ApprovedOn = new DateOnly(2025, 9, 2), MonthlyFee = 38_000.00m,
                    Assignments =
                    [
                        new() { Employee = selin, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = can, Role = AssignmentRole.OccupationalPhysician },
                        new() { Employee = emre, Role = AssignmentRole.OtherHealthPersonnel }
                    ]
                },
                new()
                {
                    Customer = furniture, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2025, 11, 1), ApprovedOn = new DateOnly(2025, 10, 30), MonthlyFee = 14_500.00m,
                    Assignments =
                    [
                        new() { Employee = ayse, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = mehmet, Role = AssignmentRole.OccupationalPhysician }
                    ]
                },
                new()
                {
                    Customer = stationery, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2026, 2, 1), ApprovedOn = new DateOnly(2026, 2, 3), MonthlyFee = 4_500.00m,
                    Assignments = [new() { Employee = derya, Role = AssignmentRole.SafetySpecialist }]
                },
                new()
                {
                    Customer = textile, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2026, 3, 1), EndDate = new DateOnly(2027, 2, 28), ApprovedOn = new DateOnly(2026, 3, 2), MonthlyFee = 41_000.00m,
                    Assignments =
                    [
                        new() { Employee = gizem, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = mehmet, Role = AssignmentRole.OccupationalPhysician }
                    ]
                },
                new()
                {
                    Customer = mining, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2026, 4, 15), ApprovedOn = new DateOnly(2026, 4, 16), MonthlyFee = 96_000.00m,
                    Assignments =
                    [
                        new() { Employee = burak, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = mehmet, Role = AssignmentRole.OccupationalPhysician },
                        new() { Employee = zeynep, Role = AssignmentRole.OtherHealthPersonnel }
                    ]
                },
                new()
                {
                    Customer = logistics, Status = ContractStatus.Active,
                    StartDate = new DateOnly(2026, 5, 1), ApprovedOn = new DateOnly(2026, 5, 4), MonthlyFee = 21_000.00m,
                    Assignments =
                    [
                        new() { Employee = ayse, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = can, Role = AssignmentRole.OccupationalPhysician }
                    ]
                },
                new()
                {
                    Customer = consulting, Status = ContractStatus.Ended,
                    StartDate = new DateOnly(2025, 1, 1), EndDate = new DateOnly(2025, 12, 31), ApprovedOn = new DateOnly(2025, 1, 3), MonthlyFee = 5_500.00m,
                    Assignments = [new() { Employee = ayse, Role = AssignmentRole.SafetySpecialist }]
                },
                new()
                {
                    Customer = accounting, Status = ContractStatus.Ended,
                    StartDate = new DateOnly(2025, 4, 1), EndDate = new DateOnly(2026, 3, 31), ApprovedOn = new DateOnly(2025, 4, 2), MonthlyFee = 4_000.00m,
                    Assignments = [new() { Employee = gizem, Role = AssignmentRole.SafetySpecialist }]
                },
                new()
                {
                    Customer = foundry, Status = ContractStatus.PendingApproval,
                    StartDate = new DateOnly(2027, 1, 15), MonthlyFee = 47_500.00m,
                    Assignments =
                    [
                        new() { Employee = burak, Role = AssignmentRole.SafetySpecialist },
                        new() { Employee = mehmet, Role = AssignmentRole.OccupationalPhysician }
                    ]
                },
                new()
                {
                    Customer = packaging, Status = ContractStatus.PendingApproval,
                    StartDate = new DateOnly(2027, 2, 1), EndDate = new DateOnly(2028, 1, 31), MonthlyFee = 17_000.00m,
                    Assignments = [new() { Employee = gizem, Role = AssignmentRole.SafetySpecialist }]
                },
                new()
                {
                    Customer = tourism, Status = ContractStatus.PendingApproval,
                    StartDate = new DateOnly(2027, 1, 1), MonthlyFee = 7_500.00m
                },
                new()
                {
                    Customer = paint, Status = ContractStatus.Draft,
                    StartDate = new DateOnly(2027, 3, 1), MonthlyFee = 33_000.00m
                },
                new()
                {
                    Customer = bakery, Status = ContractStatus.Draft,
                    StartDate = new DateOnly(2027, 2, 15), EndDate = new DateOnly(2028, 2, 14), MonthlyFee = 9_000.00m
                }
            ];
        }
    }
}
