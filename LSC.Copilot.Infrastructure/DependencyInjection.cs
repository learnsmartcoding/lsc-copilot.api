using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Infrastructure.AI;
using LSC.Copilot.Infrastructure.Persistence.Repositories;
using LSC.Copilot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LSC.Copilot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<LearnSmartCodingCopilotContext>(options =>
            options.UseSqlServer(config.GetConnectionString("CopilotDb")));

        services.AddScoped<IVideoRepository, VideoRepository>();
        services.AddScoped<IContentSourceRepository, ContentSourceRepository>();
        services.AddScoped<IVideoSearchRepository, VideoSearchRepository>();
        
        services.AddScoped<IVectorStoreRepository, VectorStoreRepository>();
        services.AddScoped<ICopilotActivityRepository, CopilotActivityRepository>();


        services.Configure<OpenAiOptions>(config.GetSection("OpenAI"));

        services.AddHttpClient<IAiTextGenerator, OpenAiTextGenerator>(c =>
        {
            c.Timeout = TimeSpan.FromSeconds(20);
        });

        services.AddHttpClient<IEmbeddingGenerator, OpenAiEmbeddingGenerator>(c =>
        {
            c.Timeout = TimeSpan.FromSeconds(20);
        });


        return services;
    }
}
