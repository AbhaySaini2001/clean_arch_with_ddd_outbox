using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Application.Abstractions.Services;
using SchoolERP.Infrastructure.Outbox;
using SchoolERP.Infrastructure.Persistence.Data;
using SchoolERP.Infrastructure.Persistence.Repositories.Students;
using SchoolERP.Infrastructure.Services;

namespace SchoolERP.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
          this IServiceCollection services,
          IConfiguration configuration)
        {
            services.AddDbContext<SchoolDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Register Outbox Processor
            services.AddScoped<IOutboxMessagePublisher, OutboxMessagePublisher>();
            services.AddHostedService<OutboxProcessorBackgroundService>();
            services.AddScoped<IEmailService, EmailService>();

            // Repository registrations
            services.AddScoped<IStudentReadRepository, StudentReadRepository>();
            services.AddScoped<IStudentWriteRepository, StudentWriteRepository>();

            return services;
        }
    }
}
