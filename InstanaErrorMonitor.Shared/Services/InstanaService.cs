using System.Net.Http;
using System.Text;
using System.Text.Json;
using InstanaErrorMonitor.Shared.Models;

namespace InstanaErrorMonitor.Shared.Services;

public class InstanaService
{
    private readonly string     _agentUrl;
    private readonly HttpClient _http;

    public InstanaService(string agentUrl, HttpClient? http = null)
    {
        _agentUrl = agentUrl;
        _http     = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
    }

    public async Task<bool> SendEventAsync(ErrorRecord error)
    {
        int severity = error.EstadoBa switch
        {
            "ERR" => 10,
            "NA"  => 5,
            _     => -1
        };

        var payload = new
        {
            title     = $"[{error.EstadoBa}] {Clip(error.Descripcion, 80)}",
            text      = $"CODIGOBANCO: {error.CodigoBanco} | CCODIGOBANRED: {error.CCodigoBanRed} | {error.Descripcion}",
            severity,
            timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        var body = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        try
        {
            var resp = await _http.PostAsync(_agentUrl, body);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> PingAsync()
    {
        try
        {
            var base64 = _agentUrl.Replace("/com.instana.plugin.generic.event", "");
            await _http.GetAsync(base64);
            return true;
        }
        catch { return false; }
    }

    private static string Clip(string s, int max) => s.Length <= max ? s : s[..max];
}
