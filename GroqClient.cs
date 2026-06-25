using System.ClientModel;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;

namespace AgentPlayground;

public class GroqClient
{
    private readonly ChatClient _chat;

    public GroqClient()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var apiKey = config["Groq:ApiKey"] ?? throw new InvalidOperationException("Groq:ApiKey is not configured in appsettings.json");

        var client =
            new OpenAIClient(
                new ApiKeyCredential(apiKey),
                new OpenAIClientOptions
                {
                    Endpoint = new Uri("https://api.groq.com/openai/v1")
                });

        _chat = client.GetChatClient("llama-3.3-70b-versatile");
    }

    public async Task<string> AskAsync(string prompt)
    {
        var result = await _chat.CompleteChatAsync(prompt);

        return string.Join("", result.Value.Content.Select(x => x.Text));
    }
}