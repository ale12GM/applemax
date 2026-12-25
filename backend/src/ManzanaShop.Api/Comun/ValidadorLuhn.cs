namespace ManzanaShop.Api.Comun;

/// <summary>
/// Valida números IMEI opcionales: exactamente 15 dígitos numéricos con dígito de control Luhn.
/// </summary>
public static class ValidadorLuhn
{
    public const int LongitudImei = 15;

    public static bool EsImeiValido(string imei)
    {
        if (imei.Length != LongitudImei)
        {
            return false;
        }

        var suma = 0;
        var duplicar = false;

        for (var i = imei.Length - 1; i >= 0; i--)
        {
            var c = imei[i];
            if (c < '0' || c > '9')
            {
                return false;
            }

            var digito = c - '0';
            if (duplicar)
            {
                digito *= 2;
                if (digito > 9)
                {
                    digito -= 9;
                }
            }

            suma += digito;
            duplicar = !duplicar;
        }

        return suma % 10 == 0;
    }
}
