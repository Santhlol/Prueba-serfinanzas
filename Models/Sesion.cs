namespace PruebaBackend.Models;

public enum EstadoConversacion
{
    Inicio,
    Menu,
    EsperandoId,
    EsperandoValidacion
}

public class Sesion
{
    public EstadoConversacion Estado { get; set; } = EstadoConversacion.Inicio;

    public int? ClienteId { get; set; }
    public int? AnioNacimiento { get; set;}
    public int? IntentosFallidos { get; set;}

    public void LimpiarValidacion()
    {
        ClienteId = null;
        AnioNacimiento = null;
        IntentosFallidos = 0;
    }
}