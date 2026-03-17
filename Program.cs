using ReservasRAG.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IClaudeService, ClaudeService>();
builder.Services.AddScoped<IReservasService, ReservasService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/reservas", async (IReservasService reservas) =>
{
    var texto = await reservas.GetReservasAsync();
    return Results.Text(texto);
})
.WithName("GetReservas");

app.MapPost("/api/chat", async (ChatRequest request, IClaudeService claude, IReservasService reservas) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
        return Results.BadRequest("El mensaje no puede estar vacío.");

    const string systemPrompt =
        "Eres un asistente que responde preguntas sobre reservas. " +
        "Solo responde basándote en los datos proporcionados. " +
        "Si no encuentras la información, di que no tienes esos datos.";

    var contexto = await reservas.GetReservasAsync();

    var response = await claude.SendMessageAsync(request.Message, systemPrompt, contexto);
    return Results.Text(response);
})
.WithName("Chat");

app.Run();

record ChatRequest(string Message);
