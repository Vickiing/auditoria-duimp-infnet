namespace Auditoria.Dominio;

public interface IRegraDeConferencia
{
    Divergencia? Conferir(ParDeRegistros registros);
}

public abstract class RegraMonetaria(string campo) : IRegraDeConferencia
{
    public Divergencia? Conferir(ParDeRegistros registros)
    {
        var declarado = Selecionar(registros.Declaracao.Valores);
        var lancado = Selecionar(registros.Lancamento.Valores);
        return declarado == lancado
            ? null
            : new(registros.Declaracao.Referencia, new(campo, new(declarado, lancado)));
    }

    protected abstract decimal Selecionar(ValoresFiscais valores);
}

public sealed class ConferenciaValorAduaneiro() : RegraMonetaria("Valor aduaneiro")
{
    protected override decimal Selecionar(ValoresFiscais valores) => valores.ValorAduaneiro;
}

public sealed class ConferenciaImpostoImportacao() : RegraMonetaria("Imposto de Importação")
{
    protected override decimal Selecionar(ValoresFiscais valores) => valores.ImpostoImportacao;
}
