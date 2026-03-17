using Anthropic.SDK;
using Anthropic.SDK.Messaging;

namespace ReservasRAG.Services;

public class ClaudeService : IClaudeService
{
    private readonly AnthropicClient _client;

    public ClaudeService(IConfiguration configuration)
    {
        var apiKey = configuration["Claude:ApiKey"]
            ?? throw new InvalidOperationException("Claude:ApiKey no está configurado en appsettings.json");

        _client = new AnthropicClient(apiKey);
    }

    public async Task<string> SendMessageAsync(string message, string? systemPrompt = null, string? context = null)
    {
        var userContent = context is null
            ? message
            : $"Datos disponibles:\n{context}\n\nPregunta: {message}";

        var messages = new List<Message>
        {
            new Message(RoleType.User, userContent)
        };

        var parameters = new MessageParameters
        {
            Messages  = messages,
            Model     = "claude-opus-4-6",
            MaxTokens = 1024,
            Stream    = false,
            System    = systemPrompt is null ? null : [new SystemMessage(systemPrompt)]
        };

        var response = await _client.Messages.GetClaudeMessageAsync(parameters);

        return response.Content
            .OfType<TextContent>()
            .FirstOrDefault()?.Text ?? string.Empty;
    }
}
