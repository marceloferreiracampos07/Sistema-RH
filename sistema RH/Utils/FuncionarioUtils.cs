using System.Text.RegularExpressions;

namespace sistema_RH.Utils;

public static class Validadores
{
    
    public static bool ValidarCpf(string cpf) => 
        !string.IsNullOrWhiteSpace(cpf) && Regex.Replace(cpf, @"[^\d]", "").Length == 11;

    
    public static bool ValidarTexto(string texto) => 
        !string.IsNullOrWhiteSpace(texto) && texto.Length >= 3;
    public static string FormatarMoeda(decimal valor) => valor.ToString("C");
    
    public static string MascararCpf(string cpf) => 
        (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11) 
            ? cpf 
            : $"{cpf[..3]}.***.***-{cpf[^2..]}";
}