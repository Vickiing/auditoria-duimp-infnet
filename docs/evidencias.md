# Evidências técnicas

A descrição acadêmica usa dados simulados. A versão abaixo acompanha a aula de 09/12/2026; a correspondência com a rubrica oficial deve ser verificada no Moodle antes da entrega.

## Clean Code

| Critério discutido em aula | Evidência |
| --- | --- |
| Nomes significativos | `RegistroFiscal`, `ParDeRegistros`, `ValorAduaneiro` e `ImpostoImportacao` expressam o vocabulário do problema. |
| Funções pequenas e poucos parâmetros | `Conferir(ParDeRegistros)` recebe um objeto com os dados normalizados; `Executar(LoteDeAuditoria)` recebe o lote. |
| Evitar duplicação | `RegraMonetaria.Conferir` centraliza a comparação e o cálculo da diferença é definido uma vez em `DiferencaMonetaria`. |
| Evitar condicionais aninhadas | `AuditarImportacoes.Conferir` utiliza retornos de guarda para tratar ausência antes da comparação. |
| Comentários | Os métodos explicam a intenção pelo nome. Limites de formato e regras da amostra estão documentados no README. |
| Formatação | `.editorconfig` determina UTF-8, indentação com quatro espaços e fim de linha consistente. |

## SOLID

- **SRP:** `AuditarImportacoes` coordena a conferência. Não lê arquivos nem formata a saída; `RelatorioConsole` não executa regras fiscais.
- **OCP:** o auditor recebe regras e chama o contrato. `AceitaNovaRegra` injeta uma terceira implementação sem alterar o auditor nem as duas estratégias existentes.
- **DIP:** a aplicação depende de `IRegraDeConferencia`; a CLI injeta as implementações. O núcleo não referencia leitores nem formatos.
- **ISP:** cada contrato de entrada expõe apenas uma operação para sua fonte. A CLI pode consumir cada tipo específico sem depender de operações que não utiliza.
- **LSP:** todas as regras respeitam o mesmo contrato: retornam uma divergência apenas para seu próprio critério, ou nenhum resultado. Na infraestrutura, o teste `EquivalenciaDeFormatos` demonstra a substituição das famílias para entradas equivalentes.

## Padrões GoF

1. **Abstract Factory (criacional).** `IFabricaDeFontes` cria o par de produtos `IFonteDuimp` e `IFonteErp`; `FabricaJson` e `FabricaCsv` escolhem os leitores da mesma família. A composição da CLI escolhe a família uma vez, não o formato separadamente a cada leitura.
2. **Adapter (estrutural).** `ExportacaoErp` é o componente adaptado, que retorna `LancamentoExportado`. `AdaptadorErp` implementa `IFonteErp` e traduz documento, base e imposto para `RegistroFiscal`. O auditor não conhece o contrato do ERP.
3. **Strategy (comportamental).** `IRegraDeConferencia` é o contrato. As estratégias de valor aduaneiro e imposto escolhem campos e usam a comparação comum. `AuditarImportacoes` é o consumidor das estratégias, não uma tabela de condicionais por tributo.

## Verificação

`dotnet build -c Release`: 0 avisos e 0 erros. A suíte sem bibliotecas externas é chamada com `dotnet run --project tests/Auditoria.Testes`; ela retorna código diferente de zero se falhar. Foram executados 7 casos. As duas chamadas da CLI com os dados de amostra retornaram o mesmo resultado: dois pares comparados e quatro divergências.

## Uso de IA

Foi utilizado ChatGPT para apoiar a organização da solução, a implementação inicial, a documentação e os testes. A referência acadêmica foram a proposta de Auditoria DUIMP e as orientações da disciplina, em especial a última aula. Antes de entregar, revise o código e reproduza a demonstração para explicar as decisões de projeto.
