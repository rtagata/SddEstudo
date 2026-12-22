namespace SddEstudo;

public sealed class Cliente
{
    public Cliente(string nome, string documento)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome do cliente é obrigatório.", nameof(nome));
        }

        if (!ValidadorDocumento.EhCpfValido(documento))
        {
            throw new ArgumentException("Documento inválido: informe um CPF válido.", nameof(documento));
        }

        Nome = nome.Trim();
        Documento = documento;
    }

    public string Nome { get; }

    public string Documento { get; }

    public static Cliente Criar(string nome, string documento) =>
        new(nome, documento);

    public static bool TryCriar(
        string nome,
        string documento,
        out Cliente? cliente,
        out string? motivo)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            cliente = null;
            motivo = "Nome do cliente é obrigatório.";
            return false;
        }

        if (!ValidadorDocumento.EhCpfValido(documento))
        {
            cliente = null;
            motivo = "Documento inválido: informe um CPF válido.";
            return false;
        }

        cliente = Criar(nome, documento);
        motivo = null;
        return true;
    }
}
