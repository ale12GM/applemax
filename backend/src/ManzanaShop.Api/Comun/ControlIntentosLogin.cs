using System.Collections.Concurrent;

namespace ManzanaShop.Api.Comun;

/// <summary>
/// Controla intentos fallidos de inicio de sesión por IP (5 fallos → bloqueo de 3 minutos).
/// </summary>
public sealed class ControlIntentosLogin(TimeProvider? proveedorTiempo = null)
{
    public const int MaximoIntentosFallidos = 5;
    public static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(3);

    private readonly TimeProvider _tiempo = proveedorTiempo ?? TimeProvider.System;
    private readonly ConcurrentDictionary<string, EstadoIp> _estados = new();

    public bool EstaBloqueada(string ip)
    {
        if (!_estados.TryGetValue(ip, out var estado))
        {
            return false;
        }

        var ahora = _tiempo.GetUtcNow();
        lock (estado)
        {
            if (estado.BloqueadoHasta is null)
            {
                return false;
            }

            if (estado.BloqueadoHasta > ahora)
            {
                return true;
            }

            estado.Fallos = 0;
            estado.BloqueadoHasta = null;
            return false;
        }
    }

    public void RegistrarFallo(string ip)
    {
        var ahora = _tiempo.GetUtcNow();
        var estado = _estados.GetOrAdd(ip, _ => new EstadoIp());

        lock (estado)
        {
            if (estado.BloqueadoHasta is not null && estado.BloqueadoHasta <= ahora)
            {
                estado.Fallos = 0;
                estado.BloqueadoHasta = null;
            }

            estado.Fallos++;
            if (estado.Fallos >= MaximoIntentosFallidos)
            {
                estado.BloqueadoHasta = ahora.Add(DuracionBloqueo);
            }
        }
    }

    public void Limpiar(string ip)
    {
        _estados.TryRemove(ip, out _);
    }

    private sealed class EstadoIp
    {
        public int Fallos { get; set; }
        public DateTimeOffset? BloqueadoHasta { get; set; }
    }
}
