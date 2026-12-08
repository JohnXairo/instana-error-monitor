using Microsoft.Data.SqlClient;
using InstanaErrorMonitor.Shared.Models;

namespace InstanaErrorMonitor.Shared.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
        => _connectionString = connectionString;

    public async Task<List<ErrorRecord>> GetAllAsync()
    {
        var list = new List<ErrorRecord>();
        const string sql = "SELECT CODIGOBANCO, CCODIGOBANRED, DESCRIPCION, ESTADOBA FROM ERRORES ORDER BY ESTADOBA";
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public async Task<List<ErrorRecord>> GetByStatusAsync(string status)
    {
        var list = new List<ErrorRecord>();
        const string sql = "SELECT CODIGOBANCO, CCODIGOBANRED, DESCRIPCION, ESTADOBA FROM ERRORES WHERE ESTADOBA = @s";
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@s", status);
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public async Task InsertAsync(ErrorRecord e)
    {
        const string sql = "INSERT INTO ERRORES(CODIGOBANCO,CCODIGOBANRED,DESCRIPCION,ESTADOBA) VALUES(@c,@b,@d,@s)";
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@c", e.CodigoBanco);
        cmd.Parameters.AddWithValue("@b", e.CCodigoBanRed);
        cmd.Parameters.AddWithValue("@d", e.Descripcion);
        cmd.Parameters.AddWithValue("@s", e.EstadoBa);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(string codigoBanco)
    {
        const string sql = "DELETE FROM ERRORES WHERE CODIGOBANCO = @c";
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@c", codigoBanco);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> TestAsync()
    {
        try { using var conn = new SqlConnection(_connectionString); await conn.OpenAsync(); return true; }
        catch { return false; }
    }

    private static ErrorRecord Map(SqlDataReader r) => new()
    {
        CodigoBanco   = r.GetString(0),
        CCodigoBanRed = r.GetString(1),
        Descripcion   = r.GetString(2),
        EstadoBa      = r.GetString(3)
    };
}
