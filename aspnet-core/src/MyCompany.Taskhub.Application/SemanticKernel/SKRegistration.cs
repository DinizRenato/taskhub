using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace MyCompany.Taskhub.SemanticKernel
{
    public static class SKRegistration
    {
        public static IServiceCollection AddSemanticKernel(this IServiceCollection services, IConfiguration cfg)
        {
            // Lê do appsettings.json (ajuste as chaves conforme seu setup)
            //var provider = cfg["AI:Provider"] ?? "OpenAI";        // "OpenAI"
            var modelId = cfg["AI:Model"] ?? "gpt-4o-mini";       // exemplo
            var apiKey = cfg["AI:ApiKey"];                        // para OpenAI

            services.AddKernel();

            // Requer Microsoft.SemanticKernel.Connectors.OpenAI
            services.AddOpenAIChatCompletion(modelId, apiKey: apiKey);

            // Agora você pode injetar IChatCompletionService em qualquer AppService
            // e também IKernal via IServiceProvider se precisar.
            return services;
        }
    }
}
