using Auditoria.Dominio;

namespace Auditoria.Aplicacao;

public sealed class AuditarImportacoes(IEnumerable<IRegraDeConferencia> regras)
{
    private readonly IRegraDeConferencia[] regras = regras.ToArray();

    public ResultadoAuditoria Executar(LoteDeAuditoria lote)
    {
        var declaracoes = Indexar(lote.Declaracoes, "DUIMP");
        var lancamentos = Indexar(lote.Lancamentos, "ERP");
        var referencias = declaracoes.Keys.Union(lancamentos.Keys).Order(StringComparer.Ordinal);
        var comparados = declaracoes.Keys.Count(lancamentos.ContainsKey);
        var divergencias = referencias.SelectMany(referencia =>
            Conferir(referencia, new(declaracoes.GetValueOrDefault(referencia),
                lancamentos.GetValueOrDefault(referencia))));
        return new(comparados, divergencias.ToArray());
    }

    private IEnumerable<Divergencia> Conferir(string referencia, RegistrosLocalizados registros)
    {
        if (registros.Declaracao is null)
            return [new(referencia, "Sem declaração na DUIMP", null)];
        if (registros.Lancamento is null)
            return [new(referencia, "Sem lançamento no ERP", null)];

        var par = new ParDeRegistros(registros.Declaracao, registros.Lancamento);
        return regras.Select(regra => regra.Conferir(par)).OfType<Divergencia>();
    }

    private static Dictionary<string, RegistroFiscal> Indexar(
        IEnumerable<RegistroFiscal> registros, string fonte)
    {
        var indice = new Dictionary<string, RegistroFiscal>(StringComparer.Ordinal);
        foreach (var registro in registros)
            if (!indice.TryAdd(registro.Referencia, registro))
                throw new InvalidDataException($"Referência duplicada em {fonte}: {registro.Referencia}.");
        return indice;
    }

    private sealed record RegistrosLocalizados(RegistroFiscal? Declaracao, RegistroFiscal? Lancamento);
}
