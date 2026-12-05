using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.DataSeeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly ILogger<IdentityDataSeeder> _logger;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly StoreIdentityDbContext _dbContext;
        public IdentityDataSeeder(ILogger<IdentityDataSeeder> logger,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            StoreIdentityDbContext dbContext)
        {
            _logger = logger;
            _roleManager = roleManager;
            _userManager = userManager;
            _dbContext = dbContext;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await _dbContext.Database.MigrateAsync(ct);
                if(!await _roleManager.Roles.AnyAsync())
                {
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                }
                if(!await _userManager.Users.AnyAsync())
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = "Youssef Hossam",
                        Email = "youssefhossameldeinn@gmail.com",
                        PhoneNumber = "01000177992",
                        UserName = "YoussefHossam"
                    };
                var createResult = await _userManager.CreateAsync(admin, "P@ssw0rd");
                    if (createResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "SuperAdmin");
                    }
                    else
                    {
                        var Errors = createResult.Errors.Select(e => e.Description).ToString();
                        _logger.LogWarning($"Can Not seed Default Admin {Errors}");
                    }
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Identity data seeding failed");
                throw;
            }
        }
    }
}
