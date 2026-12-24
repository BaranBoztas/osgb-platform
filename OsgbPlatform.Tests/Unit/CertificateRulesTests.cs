using OsgbPlatform.Domain.Enums;
using OsgbPlatform.Domain.Rules;

namespace OsgbPlatform.Tests.Unit;

public class CertificateRulesTests
{
    [Theory]
    [InlineData(CertificateClass.A, HazardClass.LowHazard, true)]
    [InlineData(CertificateClass.A, HazardClass.Hazardous, true)]
    [InlineData(CertificateClass.A, HazardClass.VeryHazardous, true)]
    [InlineData(CertificateClass.B, HazardClass.LowHazard, true)]
    [InlineData(CertificateClass.B, HazardClass.Hazardous, true)]
    [InlineData(CertificateClass.B, HazardClass.VeryHazardous, false)]
    [InlineData(CertificateClass.C, HazardClass.LowHazard, true)]
    [InlineData(CertificateClass.C, HazardClass.Hazardous, false)]
    [InlineData(CertificateClass.C, HazardClass.VeryHazardous, false)]
    public void CanServe_ReturnsWhetherClassCoversHazardClass(CertificateClass certificateClass, HazardClass hazardClass, bool expected)
    {
        Assert.Equal(expected, certificateClass.CanServe(hazardClass));
    }

    [Theory]
    [InlineData(AssignmentRole.SafetySpecialist, CertificateType.SafetySpecialist)]
    [InlineData(AssignmentRole.OccupationalPhysician, CertificateType.OccupationalPhysician)]
    [InlineData(AssignmentRole.OtherHealthPersonnel, CertificateType.OtherHealthPersonnel)]
    public void RequiredCertificateType_ReturnsTypeForRole(AssignmentRole role, CertificateType expected)
    {
        Assert.Equal(expected, role.RequiredCertificateType());
    }

    [Fact]
    public void CanServe_UndefinedClass_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((CertificateClass)99).CanServe(HazardClass.LowHazard));
    }

    [Fact]
    public void RequiredCertificateType_UndefinedRole_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((AssignmentRole)99).RequiredCertificateType());
    }
}
