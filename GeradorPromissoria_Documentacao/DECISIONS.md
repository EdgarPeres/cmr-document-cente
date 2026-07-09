# Decisoes arquiteturais

Este arquivo registra decisoes que afetam manutencao, integracao, distribuicao e evolucao do produto.

## ADR-001 - WPF como tecnologia de UI

Decisao: usar WPF em .NET 8 para aplicacao desktop Windows.

Motivo: foco em Windows 10/11, interface rica local e baixa dependencia de infraestrutura web.

## ADR-002 - QuestPDF para geracao de PDF

Decisao: usar QuestPDF para nota promissoria e recibo.

Motivo: API declarativa, boa manutencao de templates e geracao local.

Observacao: a licenca comunitaria e configurada no `PdfService` antes da geracao.

## ADR-003 - Projeto separado para integracao Clipp

Decisao: concentrar integracao em `GeradorPromissoria.ClippIntegration`.

Motivo: isolar SQL, conexao Firebird, configuracao e adaptadores do restante da aplicacao.

## ADR-004 - Acesso Clipp somente leitura

Decisao: a aplicacao nunca altera o banco Clipp.

Permitido:

- `SELECT`.

Proibido:

- `INSERT`;
- `UPDATE`;
- `DELETE`;
- DDL;
- qualquer rotina de manutencao sobre a base do cliente.

## ADR-005 - `cmr.ini` como unica fonte de configuracao

Decisao: usar `cmr.ini`, secao `[FB]`, como fonte unica de configuracao da integracao.

Status de decisoes antigas:

- `settings.json`: superado;
- selecao manual de banco pela interface: superado;
- descoberta automatica de portas: fora de escopo.

## ADR-006 - Nao usar UNC para Firebird remoto

Decisao: nao converter nem usar caminho UNC como `Database` remoto.

Motivo: o servidor Firebird abre o arquivo usando a conta do servico Windows. Caminhos UNC podem falhar por permissao e aumentam risco operacional.

Alternativa correta:

- `Host/Port:C:\Caminho\Local\No\Servidor\CLIPP.FDB`;
- ou alias configurado no Firebird.

## ADR-007 - Cliente nativo Firebird para remoto com `Legacy_Auth`

Problema confirmado:

```text
Authentication error
No matching plugins on server
```

Contexto:

- FirebirdSql.Data.FirebirdClient 10.3.4 em modo remoto gerenciado nao negociou com servidor Clipp configurado para `Legacy_Auth`.
- `isql.exe` nativo autenticou corretamente com `SYSDBA/masterkey`.

Decisao:

- conexoes remotas usam adaptador nativo com `FirebirdServico/isql.exe` e `fbclient.dll`;
- conexao e feita ao host/porta informados;
- nao mascarar remoto como local/embedded;
- manter `cmr.ini`.

Referencia reutilizavel:

- `CLIPP_FIREBIRD_REFERENCE.md`.

## ADR-008 - Integracao Clipp opcional

Decisao: falha de conexao com Clipp nao impede uso da aplicacao.

Comportamento:

- se o emitente carrega do Clipp, campos ficam somente leitura;
- se a integracao falha, campos ficam editaveis e usuario preenche manualmente.

## ADR-009 - Valor total do pedido vem de `TB_PEDIDO_VENDA_TOT`

Decisao: usar `TB_PEDIDO_VENDA_TOT.VLR_TOTAL` como fonte principal do valor total.

Motivo: bases reais podem ter `TB_PED_VENDA_PARCELAS` vazia mesmo com pedido valido.

Fallback:

- `SUM(TB_PED_VENDA_PARCELAS.VALOR)`.

## ADR-010 - Parcelas podem ser calculadas por plano de parcelamento

Decisao: quando nao existirem parcelas detalhadas, montar parcelas em memoria usando `TB_PARCELAMENTO`.

Campos usados:

- `N_PARCELAS`;
- `INTERVALO`;
- `INTERVALO_VAR`;
- `ENTRADA`;
- `DT_PEDIDO`;
- `DT_VALIDA`.

## ADR-011 - Consulta principal enriquecida para performance

Problema:

- o adaptador nativo via `isql.exe` tem custo fixo por chamada;
- consultar parcelas/plano pedido por pedido causava lentidao.

Decisao:

- a consulta principal de pedidos ja retorna dados do plano;
- se `QTD_PARCELAS = 0`, nao executar consulta extra de plano;
- montar parcelas em memoria.

Resultado medido:

- fluxo antigo: cerca de 45 segundos para 10 pedidos;
- fluxo otimizado: cerca de 2,1 segundos.

## ADR-012 - Publicacao single-file self-contained

Decisao: publicar como `win-x86`, `self-contained`, `single-file`.

Motivos:

- compatibilidade com Windows 10/11;
- nao exigir .NET instalado;
- reduzir DLLs soltas;
- mitigar bloqueio de `QuestPDF.dll` por politica de controle de aplicativo.

Excecoes externas:

- `cmr.ini`;
- `Assets/SELO_PROMISSORIA.png`;
- `FirebirdServico/**`.

## ADR-013 - Instalador preserva `cmr.ini`

Decisao: instalador nao sobrescreve `cmr.ini` existente e nao remove o arquivo na desinstalacao.

Motivo: `cmr.ini` contem configuracao especifica do cliente.
