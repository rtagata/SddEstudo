namespace SddEstudo;

public static class ValidadorDocumento
{
    public static bool EhCpfValido(string? documento)
    {
        if (string.IsNullOrWhiteSpace(documento))
        {
            return false;
        }

        var cpf = new string(documento.Where(char.IsDigit).ToArray());
        if (cpf.Length != 11 || cpf.All(digito => digito == cpf[0]))
        {
            return false;
        }

        var digitos = cpf.Select(digito => digito - '0').ToArray();

        var primeiroDigitoVerificador = CalcularDigito(digitos[..9], 10);
        if (digitos[9] != primeiroDigitoVerificador)
        {
            return false;
        }

        var segundoDigitoVerificador = CalcularDigito(digitos[..10], 11);
        return digitos[10] == segundoDigitoVerificador;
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
