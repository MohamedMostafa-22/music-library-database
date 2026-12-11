
using _6OTU.DatabaseProject.MusicLiberary.APIs.Extensions;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;
using Microsoft.EntityFrameworkCore;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<musiclibraryContext>();
            builder.Services.AddAutoMapper(configAction => configAction.AddProfile<MapProfile>());

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Allow Angular dev server on http://localhost:4200 to call this API
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:4200")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            

            var app = builder.Build();

            // Apply migrations and seed data
            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAngular");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
