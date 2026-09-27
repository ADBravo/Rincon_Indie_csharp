using RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;
using RinconIndie.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IUserRepository>();
            services.AddSingleton<IUserRepository, FakeUserRepository>();

            services.RemoveAll<ICommentRepository>();
            services.AddSingleton<ICommentRepository, FakeCommentRepository>();

            services.RemoveAll<IVisitRepository>();
            services.AddSingleton<IVisitRepository, FakeVisitRepository>();

            services.RemoveAll<IEmailService>();
            services.AddSingleton<IEmailService, FakeEmailService>();

            services.RemoveAll<IIaService>();
            services.AddSingleton<IIaService, FakeIaService>();

            services.RemoveAll<IFileStorageService>();
            services.AddSingleton<IFileStorageService, FakeFileStorageService>();
        });
    }
}