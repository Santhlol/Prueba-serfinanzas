using System.Collections.Concurrent;
using PruebaBackend.Models;

namespace PruebaBackend.Services;

public class SesionStore
{
    private readonly ConcurrentDictionary<string, Sesion> _sesiones = new();
    private readonly ConcurrentDictionary<string, byte> _mensajesProcesados = new();

    public Sesion ObtenerSesion(string numero)
    {
        _sesiones.GetOrAdd(numero, _ => new SesionStore());
    }

    public bool MarcarProcesado(string mesaggeId) =>
    _mensajesProcesados.TryAdd(mesaggeId, 0);
}