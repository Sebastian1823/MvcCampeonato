using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MvcCampeonato.Services;

public record ApiResult<T>(bool Ok, T? Data, string? Error);

public class ApiService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _ctx;

    public ApiService(HttpClient http, IHttpContextAccessor ctx)
    {
        _http = http;
        _ctx = ctx;
    }

    public Task<ApiResult<T>> GetAsync<T>(string url) => SendAsync<T>(HttpMethod.Get, url, null);
    public Task<ApiResult<T>> PostAsync<T>(string url, object? body = null) => SendAsync<T>(HttpMethod.Post, url, body);
    public Task<ApiResult<T>> PutAsync<T>(string url, object body) => SendAsync<T>(HttpMethod.Put, url, body);

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body)
    {
        using var req = new HttpRequestMessage(method, url);

        var token = _ctx.HttpContext?.User.FindFirst("token")?.Value;
        if (!string.IsNullOrEmpty(token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (body != null) req.Content = JsonContent.Create(body);

        try
        {
            using var res = await _http.SendAsync(req);

            if (res.IsSuccessStatusCode)
            {
                // Algunas respuestas (ej. PUT) vienen sin cuerpo
                var txt = await res.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(txt))
                    return new(true, default, null);
                return new(true, JsonSerializer.Deserialize<T>(txt, Json), null);
            }

            return new(false, default, await LeerError(res));
        }
        catch (Exception ex)
        {
            return new(false, default, "No se pudo conectar con la API: " + ex.Message);
        }
    }

    public Task<ApiResult<T>> DeleteAsync<T>(string url) => SendAsync<T>(HttpMethod.Delete, url, null);

    private static async Task<string> LeerError(HttpResponseMessage res)
    {
        var txt = await res.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(txt);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("mensaje", out var m) && m.ValueKind == JsonValueKind.String)
                    return m.GetString()!;

                if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
                {
                    var msgs = errs.EnumerateObject()
                        .SelectMany(p => p.Value.EnumerateArray().Select(x => x.GetString()))
                        .Where(s => !string.IsNullOrEmpty(s));
                    var joined = string.Join(" ", msgs);
                    if (joined != "") return joined;
                }
            }
        }
        catch { }

        return res.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Sesión expirada o sin autorización.",
            HttpStatusCode.Forbidden => "No tienes permiso para esta acción.",
            _ => $"Error {(int)res.StatusCode} de la API."
        };
    }
}
