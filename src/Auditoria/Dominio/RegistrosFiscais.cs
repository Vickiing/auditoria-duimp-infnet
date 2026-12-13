namespace Auditoria.Dominio;

public sealed record ValoresFiscais(decimal ValorAduaneiro, decimal ImpostoImportacao);
public sealed record RegistroFiscal(string Referencia, ValoresFiscais Valores);
public sealed record ParDeRegistros(RegistroFiscal Declaracao, RegistroFiscal Lancamento);
public sealed record DiferencaMonetaria(decimal Declarado, decimal Lancado)
{
    public decimal Delta => Lancado - Declarado;
}

public sealed record Divergencia(string Referencia, string Campo, DiferencaMonetaria? Diferenca);
public sealed record LoteDeAuditoria(
    IReadOnlyList<RegistroFiscal> Declaracoes,
    IReadOnlyList<RegistroFiscal> Lancamentos);
public sealed record ResultadoAuditoria(int Comparados, IReadOnlyList<Divergencia> Divergencias);
