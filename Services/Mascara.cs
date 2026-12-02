namespace PruebaBackend.Services;

public static class Mascara
{
    public static string Telefono(string? telefono)
    {
        if (string.IsNullOrEmpty(telefono) || telefono.Length < 9)
        {
            return "****";
        }

        return telefono[..5] + new string('*', telefono.Length - 5) + telefono[^3..];
    }
}