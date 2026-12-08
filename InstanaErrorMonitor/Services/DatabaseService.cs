using Microsoft.Data.SqlClient;
using InstanaErrorMonitor.Models;

namespace InstanaErrorMonitor.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<ErrorRecord>> GetAllErrorsAsync()
    {
        var errors = new List<ErrorRecord>();
        const string sql = "SELECT CODIGOBANCO, CCODIGOBANRED, DESCRIPCION, ESTADOBA FROM ERRORES";

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            errors.Add(new ErrorRecord
            {
                CodigoBanco   = reader.GetString(0),
                CCodigoBanRed = reader.GetString(1),
                Descripcion   = reader.GetString(2),
                EstadoBa      = reader.GetString(3)
            });
        }
        return errors;
    }

    public async Task<List<ErrorRecord>> GetErrorsByStatusAsync(string status)
    {
        var errors = new List<ErrorRecord>();
        const string sql = "SELECT CODIGOBANCO, CCODIGOBANRED, DESCRIPCION, ESTADOBA FROM ERRORES WHERE ESTADOBA = @status";

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@status", status);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            errors.Add(new ErrorRecord
            {
                CodigoBanco   = reader.GetString(0),
                CCodigoBanRed = reader.GetString(1),
                Descripcion   = reader.GetString(2),
                EstadoBa      = reader.GetString(3)
            });
        }
        return errors;
    }

    public async Task InsertErrorAsync(ErrorRecord error)
    {
        const string sql = @"INSERT INTO ERRORES (CODIGOBANCO, CCODIGOBANRED, DESCRIPCION, ESTADOBA)
                             VALUES (@codigo, @banred, @descripcion, @estado)";

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@codigo",      error.CodigoBanco);
        cmd.Parameters.AddWithValue("@banred",      error.CCodigoBanRed);
        cmd.Parameters.AddWithValue("@descripcion", error.Descripcion);
        cmd.Parameters.AddWithValue("@estado",      error.EstadoBa);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteErrorAsync(string codigoBanco)
    {
        const string sql = "DELETE FROM ERRORES WHERE CODIGOBANCO = @codigo";

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@codigo", codigoBanco);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
