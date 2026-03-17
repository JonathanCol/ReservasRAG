using Microsoft.Data.SqlClient;
using System.Text;

namespace ReservasRAG.Services;

public class ReservasService : IReservasService
{
    private readonly string _connectionString;

    public ReservasService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("ReservasDB")
            ?? throw new InvalidOperationException("ConnectionStrings:ReservasDB no está configurado en appsettings.json");
    }

    public async Task<string> GetReservasAsync()
    {
        var reservas = new List<ReservaDetalle>();

        const string sql = """
            SELECT ReservaId, ReservaGUID, FechaReserva,
                   Usuario, EmailUsuario, Proveedor, Estado
            FROM VistaReservasDetalle
            ORDER BY FechaReserva
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            reservas.Add(new ReservaDetalle(
                ReservaId:    reader.GetInt32(0),
                ReservaGUID:  reader.GetGuid(1),
                FechaReserva: reader.GetDateTime(2),
                Usuario:      reader.GetString(3),
                Email:        reader.GetString(4),
                Proveedor:    reader.GetString(5),
                Estado:       reader.GetString(6)
            ));
        }

        return FormatearParaPrompt(reservas);
    }

    private static string FormatearParaPrompt(List<ReservaDetalle> reservas)
    {
        if (reservas.Count == 0)
            return "No hay reservas registradas en el sistema.";

        var sb = new StringBuilder();
        sb.AppendLine($"Se encontraron {reservas.Count} reservas en el sistema:");
        sb.AppendLine();

        foreach (var r in reservas)
        {
            sb.AppendLine($"- Reserva #{r.ReservaId} ({r.ReservaGUID})");
            sb.AppendLine($"  Fecha:     {r.FechaReserva:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"  Usuario:   {r.Usuario} ({r.Email})");
            sb.AppendLine($"  Proveedor: {r.Proveedor}");
            sb.AppendLine($"  Estado:    {r.Estado}");
            sb.AppendLine();
        }

        return sb.ToString().TrimEnd();
    }

    private record ReservaDetalle(
        int      ReservaId,
        Guid     ReservaGUID,
        DateTime FechaReserva,
        string   Usuario,
        string   Email,
        string   Proveedor,
        string   Estado
    );
}
