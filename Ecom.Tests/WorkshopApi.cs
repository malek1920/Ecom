using Ecom.API;
using Ecom.infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ecom.Core.Services;
using Ecom.infrastructure.Repositries.Service;

namespace Ecom.Tests;

public sealed class WorkshopApi : WebApplicationFactory<Program>
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private readonly string uploadsRoot = Directory.CreateTempSubdirectory("ecom-tests-").FullName;
    internal const string AdminEmail = "admin@example.test";
    internal string AdminPassword { get; } = "T!" + Guid.NewGuid().ToString("N") + "0a";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        connection.Open();
        Directory.CreateDirectory(Path.Combine(uploadsRoot, "Images"));
        builder.UseEnvironment("Development");
        builder.UseSetting("Admin:Email", AdminEmail);
        builder.UseSetting("Admin:Password", AdminPassword);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(o => o.UseSqlite(connection));
            services.RemoveAll<IImageManagementService>();
            services.AddSingleton<IImageManagementService>(_ => new ImageManagementService(uploadsRoot));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        connection.Dispose();
        if (Directory.Exists(uploadsRoot)) Directory.Delete(uploadsRoot, recursive: true);
    }
}
