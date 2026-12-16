using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.Audit.API;
using NovaCore.Audit.API.Security;
using NovaCore.Audit.Application;
using NovaCore.Audit.Infrastructure;
using NovaCore.Audit.Persistence;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Audit.UnitTests.API;

public sealed class ApiCompositionTests
{
    [Fact]
    public async Task EveryUseCaseResolves()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(Settings());
        builder.Services
            .AddPersistence(builder.Configuration)
            .AddApplication()
            .AddInfrastructure(builder.Configuration)
            .AddPresentation(builder.Configuration);

        await using var app = builder.Build();
        await using var scope = app.Services.CreateAsyncScope();

        var handlers = builder.Services
            .Where(x => x.ServiceType.IsGenericType)
            .Where(x => x.ServiceType.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)
                || x.ServiceType.GetGenericTypeDefinition() == typeof(IRequestHandler<>))
            .Where(x => x.ServiceType.Namespace == "MediatR")
            .Select(x => x.ServiceType)
            .Where(x => x
                .GetGenericArguments()[0]
                .Namespace!
                .StartsWith("NovaCore.Audit"))
            .ToArray();
        handlers.Length.ShouldBeGreaterThan(15);
        foreach (var handler in handlers)
            scope.ServiceProvider.GetRequiredService(handler).ShouldNotBeNull();

        app.UseApplication();
        var endpoints = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(x => x.Endpoints)
            .OfType<RouteEndpoint>()
            .Where(x => x.RoutePattern.RawText != "/health")
            .ToArray();
        endpoints.Length.ShouldBe(21);
        foreach (var endpoint in endpoints)
            endpoint.Metadata
                .GetMetadata<AuthorizationPolicy>()
                .ShouldNotBeNull(endpoint.DisplayName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("8a0f0a0e-9b3b-4a53-9d0e-1a2b3c4d5e6f")]
    public void Tenant_ComesFromTheToken(string? claim)
    {
        var context = TenantContext(claim);

        context.TenantId.ShouldBe(claim is null
            ? null
            : Guid.Parse(claim));
    }

    [Fact]
    public void Tenant_RefusesAClaimItCannotRead()
    {
        var context = TenantContext("not-a-guid");

        Should.Throw<ForbiddenException>(() => context.TenantId);
    }

    /// <summary>
    /// Builds a tenant context over a request with the claim
    /// </summary>
    /// <param name="claim">Tenant claim</param>
    /// <returns>The context</returns>
    private static ClaimsTenantContext TenantContext(string? claim)
    {
        var http = new DefaultHttpContext();
        if (claim is not null)
            http.User = new(
                new System.Security.Claims.ClaimsIdentity([new(
                    AppClaimTypes.TenantId,
                    claim)]));

        return new ClaimsTenantContext(new HttpContextAccessor
        {
            HttpContext = http,
        });
    }

    /// <summary>
    /// Builds the settings the host needs to compose
    /// </summary>
    /// <returns>The settings</returns>
    private static Dictionary<string, string?> Settings()
        => new()
        {
            ["ConnectionStrings:MongoDB"] = "mongodb://localhost:27017",
            ["Kafka:BootstrapServers"] = "localhost:9092",
            ["Messaging:Sources:0"] = "account-service",
            ["Jwt:SecretKey"] = "local-development-only-signing-key-change-me",
            ["Jwt:Issuer"] = "novacore",
            ["Jwt:Audience"] = "novacore",
        };
}
