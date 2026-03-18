
using LSC.Copilot.Application.DTOs;
using LSC.Copilot.Application.Features.Copilot;
using LSC.Copilot.Application.Features.Indexing;
using LSC.Copilot.Application.Features.Videos.Import;
using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Application.Services;
using LSC.Copilot.Infrastructure;
using LSC.Copilot.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace LSC.Copilot.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Configure Serilog with the settings
            Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.Debug()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .CreateBootstrapLogger();

            try
            {
                var builder = WebApplication.CreateBuilder(args);


                Log.Information("Starting the LSC Copilot API...");

                // Add services to the container.

                // Infrastructure (DbContext + repositories)
                builder.Services.AddInfrastructure(builder.Configuration);

                builder.Services.AddHttpClient<YouTubeService>();
                builder.Services.Configure<YouTubeOptions>(builder.Configuration.GetSection("YouTube"));
                builder.Services.AddScoped<IYouTubeService, YouTubeService>();

                // Application services
                builder.Services.AddScoped<ImportVideosService>();
                builder.Services.AddScoped<RecommendVideosService>();
                builder.Services.AddScoped<SemanticChunkSearchService>();
                builder.Services.AddScoped<IndexYoutubeVideosService>();


                builder.Services.AddControllers();
                // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
                builder.Services.AddOpenApi();

                // ➡️ MISSING: Add SwaggerGen service registration for UI configuration
                builder.Services.AddSwaggerGen();

                // In production, modify this with the actual domains you want to allow
                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("default", policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
                });

                var app = builder.Build();

                // Configure the HTTP request pipeline.
                app.UseCors("default");

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    // ➡️ MISSING: Add middleware to serve Swagger JSON
                    app.UseSwagger();
                    // ➡️ MISSING: Add middleware to serve the Swagger UI page
                    app.UseSwaggerUI();
                    app.MapOpenApi();
                }

                app.UseHttpsRedirection();

                app.UseAuthorization();


                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Host terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
