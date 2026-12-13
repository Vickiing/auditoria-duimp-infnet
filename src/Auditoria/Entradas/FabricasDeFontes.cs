using Auditoria.Dominio;

namespace Auditoria.Entradas;

public sealed class FabricaJson : IFabricaDeFontes
{
    public IFonteDuimp CriarFonteDuimp() => new FonteDuimp(new ExportacaoJson(Esquema.Duimp));
    public IFonteErp CriarFonteErp() => new AdaptadorErp(new ExportacaoJson(Esquema.Erp));
}

public sealed class FabricaCsv : IFabricaDeFontes
{
    public IFonteDuimp CriarFonteDuimp() => new FonteDuimp(new ExportacaoCsv(Esquema.Duimp));
    public IFonteErp CriarFonteErp() => new AdaptadorErp(new ExportacaoCsv(Esquema.Erp));
}

internal sealed class FonteDuimp(ILeitorDeExportacao leitor) : IFonteDuimp
{
    public IReadOnlyList<RegistroFiscal> Ler(string caminho) =>
        leitor.Ler(caminho).Select(RegistroExportado.Normalizar).ToArray();
}

internal sealed class AdaptadorErp(ILeitorDeExportacao leitor) : IFonteErp
{
    private readonly ExportacaoErp exportacao = new(leitor);

    public IReadOnlyList<RegistroFiscal> Ler(string caminho) =>
        exportacao.CarregarLancamentos(caminho).Select(ConverterLancamento).ToArray();

    private static RegistroFiscal ConverterLancamento(LancamentoExportado lancamento) =>
        RegistroExportado.Normalizar(new(lancamento.Documento, lancamento.BaseImportacao, lancamento.IiPago));
}

internal sealed class ExportacaoErp(ILeitorDeExportacao leitor)
{
    public IEnumerable<LancamentoExportado> CarregarLancamentos(string caminho) =>
        leitor.Ler(caminho).Select(linha =>
            new LancamentoExportado(linha.Identificador, linha.Base, linha.Tributo));
}

internal sealed record LancamentoExportado(string Documento, decimal BaseImportacao, decimal IiPago);
