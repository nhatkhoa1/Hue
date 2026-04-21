using HueResolve.Api.Data;
using HueResolve.Api.Infrastructure.AI;
using HueResolve.Api.Infrastructure.Classification;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HueResolve.Api.Tests.Integration;

public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"HueResolveTests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureServices(
            services =>
            {
                var hostedServiceDescriptors = services
                    .Where(descriptor =>
                        descriptor.ServiceType == typeof(IHostedService)
                        && descriptor.ImplementationType == typeof(ClassificationWorker))
                    .ToList();

                foreach (var descriptor in hostedServiceDescriptors)
                {
                    services.Remove(descriptor);
                }

                services.RemoveAll<DbContextOptions<HueResolveDbContext>>();
                services.RemoveAll<IAiClassificationClient>();

                services.AddDbContext<HueResolveDbContext>(options =>
                    options.UseInMemoryDatabase(_databaseName));
                services.AddSingleton<IAiClassificationClient, FakeAiClassificationClient>();
            });
    }

    private sealed class FakeAiClassificationClient : IAiClassificationClient
    {
        public Task<AiClassificationResult> ClassifyAsync(string description, CancellationToken cancellationToken)
        {
            return Task.FromResult(new AiClassificationResult(true, "MoiTruong", 0.93d, null));
        }
    }
}
