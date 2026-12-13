namespace Auditoria.Entradas;

internal sealed class ExportacaoErpHttp(HttpClient clienteHttp) : IExportacaoErp
{
    private readonly ExportacaoJson leitor = new(Esquema.Erp);

    public IEnumerable<LancamentoExportado> CarregarLancamentos(string origem)
    {
        using var resposta = clienteHttp.GetAsync(EnderecoHttp(origem)).GetAwaiter().GetResult();
        resposta.EnsureSuccessStatusCode();
        using var conteudo = resposta.Content.ReadAsStream();
        return leitor.Ler(conteudo).Select(ExportacaoErp.Mapear).ToArray();
    }

    private static Uri EnderecoHttp(string origem) =>
        Uri.TryCreate(origem, UriKind.Absolute, out var endereco) &&
        endereco.Scheme is "http" or "https" && endereco.UserInfo.Length == 0
            ? endereco
            : throw new ArgumentException("Informe uma URL HTTP(S) sem credenciais no modo api.");
}
