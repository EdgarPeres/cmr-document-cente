# Integracao com Clipp

## Objetivo

Importar dados do ERP Clipp para acelerar a geracao de notas promissorias e recibos, sem alterar dados do ERP.

## Regras obrigatorias

- Integracao somente leitura.
- Nunca executar `INSERT`, `UPDATE` ou `DELETE`.
- Toda consulta deve passar por repositories.
- SQL deve ficar em `GeradorPromissoria.ClippIntegration/Queries`.
- `cmr.ini` e a unica fonte de configuracao.
- A aplicacao deve continuar funcionando sem Clipp.

## Configuracao

Arquivo:

```text
cmr.ini
```

Secao:

```ini
[FB]
```

Chave principal:

```ini
Database=...
```

Formato recomendado, igual ao `CLIPP.ini`:

```ini
[FB]
Database=CMRSRV/3052:C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

Firebird 2.5 remoto:

```ini
[FB]
Database=SERVIDOR/3050:C:\Caminho\CLIPP.FDB
```

Formato separado tambem aceito:

```ini
[FB]
Host=CMRSRV
Port=3052
Database=C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

Regras do parser atual:

- linhas vazias e comentarios iniciados por `;` sao ignorados;
- apenas a secao `[FB]` e considerada;
- se `Database` vier no formato `HOST/PORT:C:\...`, ele tem prioridade sobre `Host` e `Port` separados;
- se `Host` for informado separado, `Port` padrao remoto e `3052`;
- se for caminho local `C:\...`, a porta padrao interna e `3050`;
- se o arquivo nao existir, a aplicacao cria um `cmr.ini` de exemplo na pasta do executavel.

Campos fixos encapsulados no codigo:

- usuario: `SYSDBA`;
- senha: `masterkey`;
- charset: `ISO8859_1`;
- dialect: `3`;
- pooling: desativado;
- timeout de conexao gerenciada: 3 segundos.

## Caminho da base

Para conexao remota, `Database` deve ser:

- caminho local da base visto pelo servidor Firebird; ou
- alias configurado no servidor Firebird.

Nao usar:

```ini
Database=\\servidor\compartilhamento\CLIPP.FDB
```

Motivo: em conexao remota, quem abre o arquivo e o servico Firebird no servidor, nao o usuario da aplicacao. Caminho UNC depende de permissao da conta do servico e pode falhar com `CreateFile failed - Acesso negado`.

## Modos de conexao

### Base local

Exemplo:

```ini
[FB]
Database=C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

Uso esperado:

- caminho local `C:\...`;
- Firebird local/embedded pelo provider .NET com `ClientLibrary=FirebirdServico\fbclient.dll`;
- `ServerType=Embedded` na connection string gerenciada local;
- `WireCrypt=Enabled`;
- charset `ISO8859_1`.

Observacao: este modo abre a base como arquivo local. Nao deve ser usado para simular acesso remoto a uma base hospedada em outro computador.

### Base remota

Exemplo:

```ini
[FB]
Database=CMRSRV/3052:C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

Uso esperado:

- conexao real ao host e porta informados;
- sem fallback para base local;
- sem mascarar remoto como embedded;
- usuario `SYSDBA`;
- senha `masterkey`;
- charset `ISO8859_1`;
- `WireCrypt=Disabled` para compatibilidade com ambiente Clipp validado.

Roteamento implementado:

- quando `UsesRemoteServer=true`, repositories usam `NativeFirebirdClient`;
- `NativeFirebirdClient` executa `FirebirdServico/isql.exe`;
- o provider gerenciado nao e usado para abrir conexao remota nesse caminho;
- a string enviada ao cliente nativo tem formato `inet://HOST:PORT/DATABASE`.

Exemplo interno:

```text
inet://CMRSRV:3052/C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

## Adaptador nativo remoto

O provider gerenciado `FirebirdSql.Data.FirebirdClient` 10.3.4 falhou em ambiente Firebird 5 do Clipp configurado com `Legacy_Auth`.

Mensagem confirmada no `firebird.log`:

```text
Authentication error
No matching plugins on server
```

Solucao aplicada:

- usar `FirebirdServico/isql.exe`;
- carregar `FirebirdServico/fbclient.dll`;
- definir `ISC_USER=SYSDBA`;
- definir `ISC_PASSWORD=masterkey`;
- definir `FIREBIRD` apontando para `FirebirdServico`;
- conectar usando `inet://{Host}:{Port}/{Database}`.

Isso preserva a arquitetura baseada em `cmr.ini` e resolve servidores que aceitam somente `Legacy_Auth`.

Arquivos obrigatorios no runtime:

- `FirebirdServico/isql.exe`;
- `FirebirdServico/fbclient.dll`;
- `FirebirdServico/firebird.msg`;
- `FirebirdServico/plugins/legacy_auth.dll`;
- `FirebirdServico/plugins/srp.dll`;
- DLLs auxiliares do Firebird nativo.

O adaptador usa `SET LIST ON` e parseia a saida textual do `isql.exe`. Por isso, aliases das colunas nas queries sao importantes e devem ser estaveis.

## Provider .NET

Pacote:

```text
FirebirdSql.Data.FirebirdClient 10.3.4
```

Uso atual:

- criar conexoes gerenciadas para cenarios locais;
- executar queries parametrizadas quando nao e conexao remota;
- manter compatibilidade com Firebird via `FbConnectionStringBuilder`.

Limitacao confirmada:

- o provider nao resolveu o cenario remoto Firebird 5 + `Legacy_Auth` testado;
- nao foi identificada configuracao suportada no provider 10.3.4 para forcar `AuthClient=Legacy_Auth`;
- a solucao remota validada usa cliente nativo.

## Dados importados

### Emitente

Origem:

- `TB_EMITENTE`
- `TB_CIDADE_SIS`

Comportamento:

- se carregado com sucesso, campos do emitente ficam somente leitura;
- se a integracao falhar, campos do emitente ficam editaveis;
- falha de integracao nao bloqueia uso manual da aplicacao.

### Pedidos

Origem principal:

- `TB_PEDIDO_VENDA`
- `TB_CLIENTE`
- `TB_CLI_PF`
- `TB_CLI_PJ`
- `TB_PEDIDO_VENDA_TOT`
- `TB_PED_VENDA_PARCELAS`
- `TB_PARCELAMENTO`

Regras:

- `ID_PEDIDO` vira numero do documento;
- cliente preenche devedor;
- CPF/CNPJ vem de pessoa fisica/juridica;
- RG vem de `TB_CLI_PF.IDENTIDADE`;
- endereco e montado a partir dos campos de endereco do cliente;
- valor total vem primeiro de `TB_PEDIDO_VENDA_TOT.VLR_TOTAL`;
- soma de `TB_PED_VENDA_PARCELAS.VALOR` e fallback.

Consultas atuais:

- `PedidoQueries.ObterPedidosRecentes`: `FIRST 10`, ordenado por `DT_PEDIDO`, `HR_PEDIDO`, `ID_PEDIDO` decrescentes;
- `PedidoQueries.ConsultarPedidos`: `FIRST 30`, busca por `ID_PEDIDO` ou `C.NOME`;
- `PedidoQueries.ObterParcelasPorPedido`: busca parcelas reais apenas quando `QTD_PARCELAS > 0`.

Campos calculados na consulta principal:

- `VALOR_TOTAL`;
- `QTD_PARCELAS`;
- `N_PARCELAS`;
- `INTERVALO`;
- `INTERVALO_VAR`;
- `ENTRADA`.

### Parcelas

Prioridade:

1. usar parcelas reais de `TB_PED_VENDA_PARCELAS`, quando existirem;
2. se nao existirem, montar parcelas em memoria usando dados de `TB_PARCELAMENTO`.

Campos usados para fallback:

- `N_PARCELAS`;
- `INTERVALO`;
- `INTERVALO_VAR`;
- `ENTRADA`;
- `DT_PEDIDO`;
- `DT_VALIDA`.

## Otimizacao de performance

Versao anterior:

- consulta principal listava pedidos;
- para cada pedido, consultava parcelas;
- quando nao havia parcelas, consultava plano de parcelamento;
- em modo nativo remoto, isso abria muitas chamadas ao `isql.exe`.

Problema medido:

- cerca de 45 segundos para 10 pedidos em uma base local acessada como servidor.

Solucao atual:

- consulta principal ja traz dados do plano de parcelamento;
- se `QTD_PARCELAS = 0`, nao consulta plano por pedido;
- parcelas sao montadas em memoria.

Resultado medido:

- consulta consolidada em cerca de 2,1 segundos no mesmo ambiente.

## Limitacoes conhecidas

- O adaptador nativo usa `isql.exe`, portanto cada consulta tem custo de processo.
- Evitar loops que executem consultas nativas por pedido.
- A solucao depende dos arquivos em `FirebirdServico`.
- Ambientes com AppLocker/WDAC/antivirus podem bloquear executaveis nativos se a politica corporativa nao permitir.
- `NativeFirebirdClient.Decimal` usa cultura invariante para parsear valores retornados pelo `isql.exe`; se algum ambiente retornar decimal com virgula, esse ponto deve ser revalidado antes de alterar consultas.

## Cuidados para manutencao futura

- Nao reintroduzir `settings.json`.
- Nao adicionar selecao manual de banco na UI sem rever a decisao arquitetural.
- Nao tentar converter UNC para caminho local do servidor.
- Nao substituir `Host` informado por `localhost`.
- Nao usar `ServerType=Embedded` para fingir conexao remota.
- Nao remover `FirebirdServico` da publicacao.
- Evitar consultas nativas por item em listas.
- Antes de mudar SQL, validar em mais de uma base Clipp, pois tabelas auxiliares variam.
