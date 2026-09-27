using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Infrastructure.Persistence;
using RinconIndie.Infrastructure.Persistence.Repositories;
using RinconIndie.Infrastructure.Security;
using RinconIndie.Infrastructure.Storage;
using RinconIndie.Infrastructure.Email;
using RinconIndie.Infrastructure.Ia;
using Google.Cloud.Firestore;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace RinconIndie.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<FirestoreSettings>(configuration.GetSection(FirestoreSettings.SectionName));
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.Configure<GeminiSettings>(configuration.GetSection(GeminiSettings.SectionName));

        services.AddSingleton(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<FirestoreSettings>>().Value;
            var environment = sp.GetRequiredService<IHostEnvironment>();
            var credentialsPath = Path.Combine(environment.ContentRootPath, settings.CredentialsFileName);

            using var stream = File.OpenRead(credentialsPath);
            var credential = ServiceAccountCredential.FromServiceAccountData(stream).ToGoogleCredential();

            var builder = new FirestoreDbBuilder
            {
                ProjectId = settings.ProjectId,
                Credential = credential,
            };

            return builder.Build();
        });

        services.AddScoped<IEmailService, MailKitEmailService>();
        services.AddScoped<IVisitRepository, VisitRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IFileStorageService, FileStorageService>();

        services.AddHttpClient<IIaService, GeminiIaService>(client =>
        {
            client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
        });

        return services;
    }
}