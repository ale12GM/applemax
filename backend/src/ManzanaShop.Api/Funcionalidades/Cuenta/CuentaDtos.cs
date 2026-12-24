namespace ManzanaShop.Api.Funcionalidades.Cuenta;

public sealed record ActualizarCuentaDto(
    string ContrasenaActual,
    string UsuarioNuevo,
    string ContrasenaNueva);
