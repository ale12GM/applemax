namespace ManzanaShop.Api.Funcionalidades.Autenticacion;

public sealed record IniciarSesionDto(string Usuario, string Contrasena);

public sealed record SesionDto(string Usuario, bool DebeCambiarContrasena);
