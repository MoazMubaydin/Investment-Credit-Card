using Hangfire;
using Hangfire.InMemory;
using InvestmentCreditCard.Application.BackgroundJobs;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Domain.Interfaces;
using InvestmentCreditCard.Infrastructure.BackgroundJobs;
using InvestmentCreditCard.Infrastructure.Persistence;
using InvestmentCreditCard.Infrastructure.Repositories;
using InvestmentCreditCard.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace InvestmentCreditCard.Infrastructure;

public static class DependencyInjection
{
    private const string DatabaseName = "InvestmentCreditCardDb";
    private const string HangfireDashboardPath = "/hangfire";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(DatabaseName));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IReadDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        services.AddScoped<ICreditCardRepository, CreditCardRepository>();
        services.AddScoped<DatabaseSeeder>();

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<ICardNumberGenerator, SimulatedCardNumberGenerator>();

        services.Configure<DelinquencyOptions>(configuration.GetSection(DelinquencyOptions.SectionName));
        services.AddSingleton<ICardDelinquencyService, CardDelinquencyService>();
        services.AddTransient<CardDelinquencyJob>();

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseInMemoryStorage(new InMemoryStorageOptions()));
        services.AddHangfireServer();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().SeedAsync();
    }

    public static WebApplication UseBackgroundJobs(this WebApplication app)
    {
        var options = app.Services.GetRequiredService<IOptions<DelinquencyOptions>>().Value;

        app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<CardDelinquencyJob>(
            CardDelinquencyJob.RecurringJobId,
            job => job.ExecuteAsync(CancellationToken.None),
            options.Cron);

        app.UseHangfireDashboard(HangfireDashboardPath);
        return app;
    }
}
