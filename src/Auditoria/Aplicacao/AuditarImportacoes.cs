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
            return [new(referencia, new("Sem declaração na DUIMP", null))];
        if (registros.Lancamento is null)
            return [new(referencia, new("Sem lançamento no ERP", null))];

        var par = new ParDeRegistros(registros.Declaracao, registros.Lancamento);
        return regras.Select(regra => regra.Conferir(par)).OfType<Divergencia>();
    }

    private static Dictionary<string, RegistroFiscal> Indexar(
        IEnumerable<RegistroFiscal> registros, string fonte)
    {
        var indice = new Dictionary<string, RegistroFiscal>(StringComparer.Ordinal);
        var destino = new IndiceDeRegistros(indice, fonte);
        foreach (var registro in registros)
            AdicionarAoIndice(destino, registro);


        return indice;
    }

    private static void AdicionarAoIndice(IndiceDeRegistros destino, RegistroFiscal registro)
    {
        if (!destino.Registros.TryAdd(registro.Referencia, registro))
            throw new InvalidDataException($"Referência duplicada em {destino.Fonte}: {registro.Referencia}.");
    }

    private sealed record IndiceDeRegistros(Dictionary<string, RegistroFiscal> Registros, string Fonte);
    private sealed record RegistrosLocalizados(RegistroFiscal? Declaracao, RegistroFiscal? Lancamento);
}
