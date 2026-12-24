using ManzanaShop.Api.Comun;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class ControlIntentosLoginPruebas
{
    [Fact]
    public void BloqueaAlQuintoIntentoFallidoYLiberaDespuesDeTresMinutos()
    {
        var reloj = new RelojFalso(new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero));
        var control = new ControlIntentosLogin(reloj);

        for (var i = 0; i < 4; i++)
        {
            control.RegistrarFallo("127.0.0.1");
            Assert.False(control.EstaBloqueada("127.0.0.1"));
        }

        control.RegistrarFallo("127.0.0.1");
        Assert.True(control.EstaBloqueada("127.0.0.1"));

        reloj.Avanzar(TimeSpan.FromMinutes(2));
        Assert.True(control.EstaBloqueada("127.0.0.1"));

        reloj.Avanzar(TimeSpan.FromMinutes(1).Add(TimeSpan.FromSeconds(1)));
        Assert.False(control.EstaBloqueada("127.0.0.1"));
    }

    [Fact]
    public void LimpiarRestableceElContadorDeFallos()
    {
        var control = new ControlIntentosLogin();
        for (var i = 0; i < 4; i++)
        {
            control.RegistrarFallo("10.0.0.1");
        }

        control.Limpiar("10.0.0.1");
        control.RegistrarFallo("10.0.0.1");
        Assert.False(control.EstaBloqueada("10.0.0.1"));
    }

    private sealed class RelojFalso(DateTimeOffset inicio) : TimeProvider
    {
        private DateTimeOffset _ahora = inicio;

        public override DateTimeOffset GetUtcNow() => _ahora;

        public void Avanzar(TimeSpan duracion) => _ahora = _ahora.Add(duracion);
    }
}
