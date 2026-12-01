using Ecom.API.Middleware;
using Ecom.infrastructure;
using Ecom.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Une clé éphémère permet de lancer l'atelier local sans configuration.
            if (string.IsNullOrWhiteSpace(builder.Configuration["Token:Secret"]) && builder.Environment.IsDevelopment())
                builder.Configuration["Token:Secret"] = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));
            if (System.Text.Encoding.UTF8.GetByteCount(builder.Configuration["Token:Secret"] ?? "") < 32)
                throw new InvalidOperationException("Configurez Token:Secret avec au moins 32 octets.");

            builder.Services.infrastructureConfiguration(builder.Configuration);
            builder.Services.AddMemoryCache();
            builder.Services.AddControllers(options => options.ModelBinderProviders.Insert(0, new Helper.ProductPriceBinder()));

            // Swagger setup
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            // CORS configuration (utile si on appelle l'API directement depuis http://localhost:4200)
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CORSPolicy",
                builder =>
                {
                    builder.WithOrigins("http://localhost:4200", "https://localhost:4200")
                           .AllowAnyHeader()
                           .AllowAnyMethod()
                           .AllowCredentials();
                });
            });

            var app = builder.Build();

            // Crée / met à jour la base de données automatiquement au démarrage
            // (plus besoin de lancer "Update-Database" à la main) + ajoute des produits de démo.
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                if (db.Database.IsSqlServer()) db.Database.Migrate();
                else db.Database.EnsureCreated();
                DemoData.Seed(db, app.Environment.WebRootPath);
                await AdminAccount.ConfigureAsync(scope.ServiceProvider, builder.Configuration);
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                // En développement on reste en http pour que le proxy Angular fonctionne simplement
                app.UseHttpsRedirection();
            }

            app.UseRouting();

            // Enable CORS
            app.UseCors("CORSPolicy");

            app.UseMiddleware<ExceptionsMiddleware>();

            // Enable authentication and authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.MapControllers();
            if (app.Environment.WebRootFileProvider.GetFileInfo("index.html").Exists)
                app.MapFallbackToFile("{*path:nonfile:regex(^(?!api|Images).*)}", "index.html");

            app.Run();
        }
    }
}
