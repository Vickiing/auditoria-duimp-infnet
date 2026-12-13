# Matriz de evidências: 16 critérios

Projeto final de Clean Code e Padrões de Projeto [26E4_3]. Critérios abaixo parafraseados da [atividade no Moodle](https://lms.infnet.edu.br/moodle/mod/assign/view.php?id=475762).

| Item | Evidência no projeto |
| --- | --- |
| 1.1 Nomes do domínio | [Registros fiscais](../src/Auditoria/Dominio/RegistrosFiscais.cs): RegistroFiscal, ParDeRegistros, ValorAduaneiro e ImpostoImportacao. |
| 1.2 Funções focadas, sem duplicação | [Regras](../src/Auditoria/Dominio/RegrasFiscais.cs): uma comparação monetária, dois seletores de campo; delta no objeto de diferença. |
| 1.3 Poucos parâmetros, sem estruturas aninhadas | [Auditoria](../src/Auditoria/Aplicacao/AuditarImportacoes.cs): lote e pares agrupam parâmetros, retornos de guarda tratam ausências, duplicatas ficam em um método de índice. |
| 1.4 Comentários e formatação | [.editorconfig](../.editorconfig): UTF-8, indentação com quatro espaços e padronização. O README registra restrições de entrada; o código usa nomes em vez de comentários redundantes. |
| 2.1 Interfaces e abstrações | [Portas](../src/Auditoria/Aplicacao/Portas/FontesFiscais.cs) e [IRegraDeConferencia](../src/Auditoria/Dominio/RegrasFiscais.cs): contratos pequenos, usados por consumidores reais. |
| 2.2 Responsabilidade única | [CLI](../src/Auditoria.Cli/Program.cs): RelatorioConsole formata a saída; AuditarImportacoes coordena a conferência; os leitores separam formatos da comparação. |
| 2.3 Revisão contra violações de SOLID | A Infraestrutura depende do núcleo, não o contrário. Estratégias podem ser substituídas com o contrato comum. Nenhum acesso a arquivo/HTTP ou console no caso de uso. |
| 2.4 Dois ou mais princípios com explicação | SRP separa conferência e saída. OCP permite adicionar regra. DIP mantém o fluxo dependente de IRegraDeConferencia; a CLI injeta concretos. |
| 3.1 Quando e por que aplicar GoF | Famílias de fontes mudam em conjunto; formatos e API são diferentes do domínio; a lógica varia por campo fiscal. |
| 3.2 Criacional | [Abstract Factory](../src/Auditoria.Infraestrutura/FabricasDeFontes.cs): IFabricaDeFontes cria dois produtos abstratos; FabricaJson, FabricaCsv e FabricaErpHttp são famílias concretas. |
| 3.3 Estrutural | [Adapter](../src/Auditoria.Infraestrutura/FabricasDeFontes.cs): AdaptadorErp implementa IFonteErp e traduz o objeto de IExportacaoErp para RegistroFiscal. |
| 3.4 Comportamental | [Strategy](../src/Auditoria/Dominio/RegrasFiscais.cs): duas regras selecionam campos distintos e AuditarImportacoes as executa pelo contrato comum. |
| 4.1 Extensibilidade | [AceitaNovaRegra](../tests/Auditoria.Testes/Program.cs): a nova regra é injetada sem modificar regras anteriores ou auditor. O fluxo HTTP também usa o mesmo adapter do ERP. |
| 4.2 Camadas | Núcleo (domínio e aplicação), infraestrutura (arquivos/HTTP) e CLI (composição e saída) estão em projetos separados. Infraestrutura e CLI referenciam o núcleo; ele não tem referências de projeto. |
| 4.3 Integração de terceiros | [ExportacaoErpHttp](../src/Auditoria.Infraestrutura/ExportacaoErpHttp.cs) faz GET, confere o status e lê JSON; [testes](../tests/Auditoria.Testes/Program.cs) conferem o contrato e o erro HTTP 503. Ambiente da demonstração fictício. |
| 4.4 Estratégias de negócio | Quantia aduaneira e Imposto de Importação são comparados separadamente por polimorfismo; o programa apresenta qual campo divergiu, com valor e sinal. |

## Transparência acadêmica

Fontes: atividade do Moodle e aulas de Bruno Braga (23/11, 02/12, 07/12 e 09/12/2026); Gamma, Helm, Johnson e Vlissides, *Design Patterns*, Addison-Wesley, 1994. O ChatGPT (OpenAI, 13/12/2026) auxiliou na implementação, documentação e testes. Os relatórios de amostra são fictícios e não reproduzem regra legal nem sistema de empresa.
