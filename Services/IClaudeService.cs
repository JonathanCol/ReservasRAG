namespace ReservasRAG.Services;

public interface IClaudeService
{
    Task<string> SendMessageAsync(string message, string? systemPrompt = null, string? context = null);
}
