using System;
using System.Collections.Concurrent;
using AgenticDev.API.Interfaces;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace AgenticDev.API.Services.AI;

public class OllamaModelClientFactory : IModelClientFactory
{
    private readonly ConcurrentDictionary<string, IChatClient> _clients = new();
    private readonly string _baseUrl;
    public OllamaModelClientFactory(IConfiguration configuration)
    {
        _baseUrl = configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
    }
    public IChatClient Create(string modelName)
    {
        return _clients.GetOrAdd(modelName, name =>
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl),
                Timeout = TimeSpan.FromMinutes(10)
            };

            var ollama = new OllamaApiClient(
                httpClient,
                name);

            return new ChatClientBuilder(ollama)
                .ConfigureOptions(options =>
                {
                    options.Temperature ??= 0;
                    options.AdditionalProperties ??= new AdditionalPropertiesDictionary();
                    options.AdditionalProperties["num_ctx"] = 32768;
                })
                .UseFunctionInvocation()
                                .Build();
        });
        
    }
}
