using System.Linq;

namespace BarberSaaS.Application.Users;

// CPF, celular e CEP são sempre guardados só com dígitos — a máscara
// (000.000.000-00, (00) 00000-0000, 00000-000) é responsabilidade do frontend.
public static class DigitsOnly
{
    public static string? Normalize(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        var digitos = new string(valor.Where(char.IsDigit).ToArray());
        return digitos.Length == 0 ? null : digitos;
    }
}
