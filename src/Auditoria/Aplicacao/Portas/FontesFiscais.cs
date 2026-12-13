using Auditoria.Dominio;

namespace Auditoria.Aplicacao.Portas;

public interface IFonteDuimp
{
    IReadOnlyList<RegistroFiscal> Ler(string caminho);
}

public interface IFonteErp
{
    IReadOnlyList<RegistroFiscal> Ler(string caminho);
}
