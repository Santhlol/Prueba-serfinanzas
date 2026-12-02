using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using PruebaBackend.Models;

namespace PruebaBackend.Services;

public class ChatbotService
{
    private const int MaxIntentosValidacion = 3;
    private const string Menu = "1) Mis productos\n2)Asesor";

    private readonly SesionStore _store;
    private readonly DummyJsonClient _api;
    private readonly ILogger<ChatbotService> _logger;

    public ChatbotService(SesionStore store, DummyJsonClient api, ILogger<ChatbotService> logger)
    {
        _store = store;
        _api = api;
        _logger = logger;

        public async Task ProcesarAsync(MensajeEntrada mensaje, CancellationToken ct)
    {
        var numero = mensaje.From;
        var numeroMascara = Mascara.Telefono(numero);

        if(!_store.MarcarProcesado(mensaje.MessageId!))
        {
            _logger.LogInformation("Mensaje duplicado {MessageId} de {Numero}; se ignora.", mensaje.MessageId, numeroMascara);
            return;
        }

        var sesion = _store.ObtenerSesion(numero)
    }
    }
}