using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using PruebaBackend.Models;

namespace PruebaBackend.Services;

public class DummyJsonClient
{
    private readonly HttpClient _htpp;

    public DummyJsonClient(HttpClient http)
    {
        _htpp = http;
    }

    public async Task<UsuarioExterno?> ObtenerUsuarioAsync(int id, CancellationToken ct)
    {
        using var respuesta = await _htpp.GetAsync($"users/{id}", ct);

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<UsuarioExterno>(ct);
    }

    public async Task<List<ProductoExterno>> ObtenerProducosAsync(int id, CancellationToken ct)
    {
        var respuesta = _htpp.GetFromJsonAsync<CarritosExterno>($"carts/user/{id}", ct);

        if (respuesta?.Carts is null)
        {
            return new List<ProductoExterno>();
        }

        return respuesta.Carts
                    .SelectMany(c => c.Products ?? new List<ProductoExterno>())
                    .ToList();
    }
}