using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Services;
using OsgbPlatform.Application.Validators;

namespace OsgbPlatform.Application
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<ICertificateService, CertificateService>();
            services.AddScoped<IContractService, ContractService>();
            services.AddScoped<IAssignmentService, AssignmentService>();

            services.AddSingleton(TimeProvider.System);

            services.AddScoped<IValidator<CreateCustomerRequest>, CreateCustomerRequestValidator>();
            services.AddScoped<IValidator<PaginationQuery>, PaginationQueryValidator>();
            services.AddScoped<IValidator<CreateCertificateRequest>, CreateCertificateRequestValidator>();
            services.AddScoped<IValidator<UpdateCertificateValidityRequest>, UpdateCertificateValidityRequestValidator>();
            services.AddScoped<IValidator<ExpiringCertificatesQuery>, ExpiringCertificatesQueryValidator>();
            services.AddScoped<IValidator<CreateContractRequest>, CreateContractRequestValidator>();
            services.AddScoped<IValidator<CreateAssignmentRequest>, CreateAssignmentRequestValidator>();
            services.AddScoped<IValidator<UpdateContractRequest>, UpdateContractRequestValidator>();
            services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();

            return services;
        }
    }
}
