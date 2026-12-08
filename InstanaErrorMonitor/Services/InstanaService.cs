using System.Net.Http;
using System.Text;
using System.Text.Json;
using InstanaErrorMonitor.Models;

namespace InstanaErrorMonitor.Services;

public class InstanaService
{
    private readonly string     _agentUrl;
    private readonly HttpClient _httpClient;

    public InstanaService(string agentUrl)
    {
        _agentUrl   = agentUrl;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
    }

    public async Task<bool> SendEventAsync(ErrorRecord error)
    {
        int severity = error.EstadoBa switch
        {
            "ERR" => 10,  // Critical
            "NA"  => 5,   // Warning
            "OK"  => -1,  // Change
            _     => -1
        };

        var payload = new
        {
            title     = $"[{error.EstadoBa}] {Truncate(error.Descripcion, 80)}",
            text      = $"CODIGOBANCO: {error.CodigoBanco} | CCODIGOBANRED: {error.CCodigoBanRed} | ESTADOBA: {error.EstadoBa} | {error.Descripcion}",
            severity  = severity,
            timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        var json    = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync(_agentUrl, content);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            // Any HTTP response from the agent host means it's alive
            var baseUrl = _agentUrl.Replace("/com.instana.plugin.generic.event", "");
            await _httpClient.GetAsync(baseUrl);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
