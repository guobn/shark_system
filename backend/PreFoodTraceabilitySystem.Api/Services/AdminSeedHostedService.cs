using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Interfaces;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Options;

namespace PreFoodTraceabilitySystem.Api.Services;

public class AdminSeedHostedService(
    IServiceProvider serviceProvider,
    ILogger<AdminSeedHostedService> logger,
    IOptions<SeedAdminOptions> options) : IHostedService
{
    private readonly SeedAdminOptions _options = options.Value;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TraceabilityDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await dbContext.Database.MigrateAsync(cancellationToken);

        var existingAdmin = await dbContext.UserAccounts
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(x => x.Account == _options.Account, cancellationToken);

        if (existingAdmin is not null)
        {
            return;
        }

        var user = new UserAccount
        {
            Account = _options.Account,
            PasswordHash = passwordHasher.HashPassword(_options.Password),
            Role = UserRole.Administrator,
            Profile = new UserProfile
            {
                Role = UserRole.Administrator,
                Name = _options.DisplayName,
                Email = _options.Email
            }
        };

        dbContext.UserAccounts.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded default administrator account: {Account}", _options.Account);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
