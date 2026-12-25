using ManzanaShop.Api.Funcionalidades.Fotos;

namespace ManzanaShop.Api.Comun;

public interface IServicioCloudinary
{
    FirmaSubidaDto GenerarFirmaSubida(string carpeta);
    Task EliminarImagenAsync(string publicId, CancellationToken cancellationToken = default);
    Task EliminarImagenesAsync(IEnumerable<string> publicIds, CancellationToken cancellationToken = default);
    Task<UsoCloudinaryDto> ObtenerUsoAsync(CancellationToken cancellationToken = default);
}

public sealed class ExcepcionCloudinary(int codigoHttp, string mensaje, Exception? interna = null)
    : Exception(mensaje, interna)
{
    public int CodigoHttp { get; } = codigoHttp;
}
