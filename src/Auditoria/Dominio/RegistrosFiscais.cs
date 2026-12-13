namespace Auditoria.Dominio;

public sealed record ValoresFiscais(decimal ValorAduaneiro, decimal ImpostoImportacao);
public sealed record RegistroFiscal(string Referencia, ValoresFiscais Valores);
public sealed record ParDeRegistros(RegistroFiscal Declaracao, RegistroFiscal Lancamento);
public sealed record DiferencaMonetaria(decimal Declarado, decimal Lancado)
{
    public decimal Delta => Lancado - Declarado;
}

public sealed record CampoConferido(string Nome, DiferencaMonetaria? Diferenca);

public sealed record Divergencia(string Referencia, CampoConferido CampoConferido)
{
    public string Campo => CampoConferido.Nome;
    public DiferencaMonetaria? Diferenca => CampoConferido.Diferenca;
}
public sealed record LoteDeAuditoria(
    IReadOnlyList<RegistroFiscal> Declaracoes,
    IReadOnlyList<RegistroFiscal> Lancamentos);
public sealed record ResultadoAuditoria(int Comparados, IReadOnlyList<Divergencia> Divergencias);
