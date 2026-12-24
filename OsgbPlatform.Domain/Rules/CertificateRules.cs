using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Domain.Rules
{
    public static class CertificateRules
    {
        public static CertificateType RequiredCertificateType(this AssignmentRole role) => role switch
        {
            AssignmentRole.SafetySpecialist => CertificateType.SafetySpecialist,
            AssignmentRole.OccupationalPhysician => CertificateType.OccupationalPhysician,
            AssignmentRole.OtherHealthPersonnel => CertificateType.OtherHealthPersonnel,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
        };

        // Explicit cases instead of comparing enum values, so reordering the enums cannot change the rule.
        public static bool CanServe(this CertificateClass certificateClass, HazardClass hazardClass) => certificateClass switch
        {
            CertificateClass.A => true,
            CertificateClass.B => hazardClass is HazardClass.LowHazard or HazardClass.Hazardous,
            CertificateClass.C => hazardClass is HazardClass.LowHazard,
            _ => throw new ArgumentOutOfRangeException(nameof(certificateClass), certificateClass, null)
        };
    }
}
