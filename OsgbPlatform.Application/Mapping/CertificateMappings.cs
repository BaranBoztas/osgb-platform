using System.Linq.Expressions;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Application.Mapping
{
    public static class CertificateMappings
    {
        public static readonly Expression<Func<Certificate, CertificateResponse>> Projection = c =>
            new CertificateResponse(c.Id, c.EmployeeId, c.Type, c.Class, c.DocumentNumber, c.ValidUntil);

        private static readonly Func<Certificate, CertificateResponse> Compiled = Projection.Compile();

        public static CertificateResponse ToResponse(this Certificate certificate) => Compiled(certificate);

        public static Certificate ToEntity(this CreateCertificateRequest request, int employeeId) =>
            new Certificate
            {
                EmployeeId = employeeId,
                Type = request.Type,
                Class = request.Class,
                DocumentNumber = request.DocumentNumber,
                ValidUntil = request.ValidUntil
            };
    }
}
