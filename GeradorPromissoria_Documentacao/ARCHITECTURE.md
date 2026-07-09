# Arquitetura

## Visao geral

CMR Document Center e uma aplicacao desktop WPF em .NET 8 para Windows. A aplicacao gera documentos PDF e, quando possivel, importa dados do ERP Clipp por meio de banco Firebird.

Principios atuais:

- integracao Clipp opcional;
- `cmr.ini` como unica fonte de configuracao externa;
- nenhuma escrita no banco Clipp;
- consultas SQL isoladas no projeto de integracao;
- PDF gerado localmente com QuestPDF;
- publicacao self-contained single-file para Windows x86;
- recursos externos apenas quando precisam existir como arquivo: `cmr.ini`, `Assets` e `FirebirdServico`.

## Projetos

### `GeradorPromissoria`

Aplicacao WPF.

Responsabilidades:

- janela principal;
- ViewModels;
- servicos de dialogo;
- servicos de PDF;
- templates QuestPDF;
- conversao de valor por extenso;
- assets;
- perfil de publicacao.

### `GeradorPromissoria.ClippIntegration`

Biblioteca de integracao com ERP Clipp.

Responsabilidades:

- leitura do `cmr.ini`;
- montagem das configuracoes Firebird;
- escolha entre acesso local e remoto;
- consultas SQL;
- repositorios de pedidos e emitente;
- adaptador nativo remoto via `isql.exe`;
- mapeamento dos dados para modelos usados pela UI.

### `installer`

Contem o script Inno Setup para gerar o instalador final.

### `Tools`

Utilitarios de diagnostico e validacao usados durante investigacoes. Nao fazem parte do fluxo principal do produto.

### `dist`

Saida de publicacao e instalador. Nao deve ser usado como fonte de verdade do codigo.

## Fluxo de inicializacao

1. A aplicacao inicia a janela WPF.
2. O ViewModel solicita dados do Clipp por `IClippImportService`.
3. `ClippConfigurationService` garante/le o `cmr.ini`.
4. Se a configuracao existe e a conexao funciona, o emitente e carregado automaticamente.
5. Se a integracao falha, a aplicacao continua aberta e habilita preenchimento manual do emitente.

## Fluxo de importacao de pedidos

1. Usuario carrega pedidos recentes ou pesquisa por numero/cliente.
2. `PedidoRepository` executa a consulta de pedidos.
3. A consulta principal ja retorna dados do cliente, total, datas e plano de parcelamento.
4. Se houver parcelas detalhadas em `TB_PED_VENDA_PARCELAS`, elas sao carregadas.
5. Se nao houver parcelas detalhadas, as parcelas sao montadas em memoria a partir de `TB_PARCELAMENTO`.
6. Ao importar um pedido, os campos da nota e do recibo sao preenchidos.

## Fluxo de geracao de PDF

1. ViewModel valida os campos obrigatorios.
2. O tipo de documento selecionado define o template.
3. `PdfService` configura a licenca comunitaria do QuestPDF.
4. O template gera o documento PDF.
5. O selo da nota promissoria e carregado de `Assets/SELO_PROMISSORIA.png` via `AppContext.BaseDirectory`.

## Configuracao

Arquivo:

```text
cmr.ini
```

Secao:

```ini
[FB]
Database=SERVIDOR/3050:C:\Caminho\Do\Clipp\BASE\CLIPP.FDB
```

Formatos aceitos:

- `Database=C:\...\CLIPP.FDB` para base local;
- `Database=HOST/PORT:C:\...\CLIPP.FDB` para Firebird remoto;
- `Host`, `Port` e `Database` separados, mantido por compatibilidade.

Nao existe mais:

- `settings.json`;
- selecao manual de banco pela interface;
- conversao de UNC para caminho fisico;
- descoberta automatica de portas.

## Dependencias principais

- .NET 8 WPF;
- CommunityToolkit.Mvvm;
- QuestPDF;
- FirebirdSql.Data.FirebirdClient para cenarios locais/gerenciados;
- runtime Firebird nativo em `FirebirdServico` para conexoes remotas que dependem de `Legacy_Auth`.

## Fronteiras importantes

- ViewModels nao acessam Firebird diretamente.
- SQL deve ficar em `GeradorPromissoria.ClippIntegration/Queries`.
- Repositories executam as consultas e fazem composicao de modelos.
- Templates PDF nao devem conhecer detalhes do Clipp.
- Instalador nao deve sobrescrever `cmr.ini` existente.

