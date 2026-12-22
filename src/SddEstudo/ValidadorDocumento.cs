namespace SddEstudo;

public static class ValidadorDocumento
{
    public static bool EhCpfValido(string? documento)
    {
        var resultado = Validar(documento);
        return resultado.Valido;
    }

    public static (bool Valido, string? Normalizado, string? Motivo) Validar(string? documento)
    {
        if (string.IsNullOrWhiteSpace(documento))
        {
            return (false, null, "Documento vazio.");
        }

        if (documento.Any(char.IsLetter))
        {
            return (false, null, "Documento contém letras.");
        }

        var cpf = new string(documento
            .Where(digito => digito >= '0' && digito <= '9')
            .ToArray());

        if (cpf.Length != 11)
        {
            return (false, null, "Tamanho do documento errado: informe 11 dígitos.");
        }

        if (cpf.All(digito => digito == cpf[0]))
        {
            return (false, null, "Documento com dígitos iguais.");
        }

        var digitos = cpf.Select(digito => digito - '0').ToArray();

        var primeiroDigitoVerificador = CalcularDigito(digitos[..9], 10);
        if (digitos[9] != primeiroDigitoVerificador)
        {
            return (false, null, "Documento com dígito verificador errado.");
        }

        var segundoDigitoVerificador = CalcularDigito(digitos[..10], 11);
        if (digitos[10] != segundoDigitoVerificador)
        {
            return (false, null, "Documento com dígito verificador errado.");
        }

        return (true, cpf, null);
    }

    private static int CalcularDigito(ReadOnlySpan<int> digitos, int multiplicadorInicial)
    {
        var soma = 0;
        var multiplicador = multiplicadorInicial;

        foreach (var digito in digitos)
        {
            soma += digito * multiplicador;
            multiplicador--;
        }

        var resto = soma % 11;
        var resultado = 11 - resto;
        return resultado is >= 10 ? 0 : resultado;
    }
}
