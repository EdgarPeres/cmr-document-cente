# Banco de dados Clipp

## Regras gerais

- Banco Firebird.
- Acesso somente leitura.
- Charset de conexao: `ISO8859_1`.
- Nao fazer conversao manual de encoding durante leitura.
- Todas as consultas ficam em `GeradorPromissoria.ClippIntegration/Queries`.

## Configuracao

Arquivo:

```text
cmr.ini
```

Secao:

```ini
[FB]
```

Exemplo remoto:

```ini
Database=CMRSRV/3052:C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

## Tabelas usadas

### `TB_PEDIDO_VENDA`

Uso:

- origem do pedido;
- numero do documento;
- datas do pedido e validade;
- forma de pagamento e plano de parcelamento.

Campos usados:

- `ID_PEDIDO`
- `ID_CLIENTE`
- `DT_PEDIDO`
- `HR_PEDIDO`
- `DT_VALIDA`
- `ID_PARCELA`
- `ID_FMAPGTO`

### `TB_CLIENTE`

Uso:

- nome do devedor;
- endereco do devedor.

Campos usados:

- `ID_CLIENTE`
- `NOME`
- `END_TIPO`
- `END_LOGRAD`
- `END_NUMERO`
- `END_COMPLE`
- `END_BAIRRO`

### `TB_CLI_PF`

Uso:

- CPF;
- RG.

Campos usados:

- `ID_CLIENTE`
- `CPF`
- `IDENTIDADE`

### `TB_CLI_PJ`

Uso:

- CNPJ.

Campos usados:

- `ID_CLIENTE`
- `CNPJ`

### `TB_PEDIDO_VENDA_TOT`

Uso:

- fonte principal do valor total do pedido.

Campos usados:

- `ID_PEDIDO`
- `VLR_TOTAL`

Observacao:

- Algumas bases nao gravam parcelas em `TB_PED_VENDA_PARCELAS`, mas gravam o total correto em `TB_PEDIDO_VENDA_TOT`.
- Por isso `VLR_TOTAL` e a fonte preferencial.

### `TB_PED_VENDA_PARCELAS`

Uso:

- parcelas reais do pedido, quando existem;
- fallback para soma do valor total quando `TB_PEDIDO_VENDA_TOT` nao fornecer valor.

Campos usados:

- `ID_PED_VENDA_PARCELA`
- `ID_PEDIDO`
- `ID_PARCELA`
- `ID_NUMPAG`
- `DT_VENCTO`
- `VALOR`

Regra:

- quando esta tabela tem registros para o pedido, cada registro vira uma parcela/documento.
- quando esta tabela nao tem registros, a aplicacao calcula as parcelas com base em `TB_PARCELAMENTO`.

### `TB_PARCELAMENTO`

Uso:

- fallback para montar parcelas quando `TB_PED_VENDA_PARCELAS` esta vazia.

Campos usados:

- `ID_PARCELA`
- `DESCRICAO`
- `N_PARCELAS`
- `INTERVALO`
- `INTERVALO_VAR`
- `ENTRADA`
- `ID_FMAPGTO`

Exemplo validado:

- `ID_PARCELA = 26`
- `DESCRICAO = A prazo 3x`
- `N_PARCELAS = 3`
- `INTERVALO = 30`
- `INTERVALO_VAR = 030 030 030`

### `TB_FORMA_PAGTO_SIS`

Uso:

- descricao da forma de pagamento em diagnosticos e evolucoes futuras.

Campos conhecidos:

- `ID_FMAPGTO`
- `DESCRICAO`

### `TB_EMITENTE`

Uso:

- dados do emitente.

Campos usados:

- `NOME`
- `CNPJ`
- `END_TIPO`
- `END_LOGRAD`
- `END_NUMERO`
- `END_COMPLE`
- `END_BAIRRO`
- `ID_CIDADE`

### `TB_CIDADE_SIS`

Uso:

- cidade/UF do emitente.

Campos usados:

- `ID_CIDADE`
- `NOME`
- `SIGLA_UF`

## Views investigadas

### `V_PEDIDO_VENDA`

Foi usada em diagnosticos para confirmar:

- forma de pagamento;
- parcelamento;
- valor total.

Atualmente a aplicacao usa tabelas diretamente nas queries principais.

### `V_FMAPAGTO_PARCELAS`

Foi usada em diagnosticos para confirmar o relacionamento entre forma de pagamento, parcelamento e numero de parcelas.

## Regras de valor e parcelas

Valor total:

```sql
COALESCE(TOT.VLR_TOTAL, SUM(PARC.VALOR), 0)
```

Parcelas:

- usar `TB_PED_VENDA_PARCELAS` se houver registros;
- caso contrario, usar `TB_PARCELAMENTO` e calcular valores/datas em memoria.

Datas calculadas:

- base: `DT_PEDIDO`;
- se `ENTRADA = S`, primeira parcela vence na data do pedido;
- demais parcelas usam `INTERVALO_VAR` ou `INTERVALO`;
- para parcela unica sem entrada, `DT_VALIDA` pode ser usado como vencimento.

## Consultas principais

### Pedidos recentes

Objetivo:

- retornar os 10 pedidos mais recentes;
- trazer dados suficientes para evitar consultas extras quando nao ha parcelas detalhadas.

Tabelas:

- `TB_PEDIDO_VENDA P`
- `TB_CLIENTE C`
- `TB_CLI_PF PF`
- `TB_CLI_PJ PJ`
- `TB_PEDIDO_VENDA_TOT TOT`
- `TB_PED_VENDA_PARCELAS PARC`
- `TB_PARCELAMENTO PLANO`

Campos retornados:

- `ID`
- `NUMERO`
- `CLIENTE`
- `CPF_CNPJ`
- `RG`
- `ENDERECO`
- `VALOR_TOTAL`
- `QTD_PARCELAS`
- `DT_PEDIDO`
- `DT_VALIDA`
- `N_PARCELAS`
- `INTERVALO`
- `INTERVALO_VAR`
- `ENTRADA`

Ordenacao:

```sql
ORDER BY P.DT_PEDIDO DESC, P.HR_PEDIDO DESC, P.ID_PEDIDO DESC
```

### Consulta de pedidos

Objetivo:

- retornar ate 30 pedidos filtrando por numero ou nome do cliente.

Filtro:

```sql
WHERE CAST(P.ID_PEDIDO AS VARCHAR(20)) CONTAINING @Termo
   OR C.NOME CONTAINING @Termo
```

No modo nativo remoto, `@Termo` e substituido por string SQL escapada por `NativeFirebirdClient.SqlString`.

No modo gerenciado/local, `@Termo` e parametro `FbDbType.VarChar`.

### Parcelas reais

Executada apenas quando `QTD_PARCELAS > 0`.

Objetivo:

- buscar parcelas gravadas em `TB_PED_VENDA_PARCELAS`.

Campos:

- `SEQUENCIA`
- `VALOR`
- `DT_VENCTO`

Ordenacao:

```sql
ORDER BY PARC.DT_VENCTO, PARC.ID_NUMPAG, PARC.ID_PARCELA, PARC.ID_PED_VENDA_PARCELA
```

### Emitente

Tabelas:

- `TB_EMITENTE E`
- `TB_CIDADE_SIS CID`

Campos:

- `NOME`
- `NOME_FANTA`
- `CNPJ`
- `CIDADE`
- `ENDERECO`

## Variacoes reais entre bases Clipp

### Base com parcelas detalhadas

Caracteristicas:

- `TB_PED_VENDA_PARCELAS` possui registros por pedido;
- cada registro contem `VALOR` e `DT_VENCTO`;
- a aplicacao usa esses registros como parcelas reais.

### Base sem parcelas detalhadas

Caracteristicas observadas:

- `TB_PED_VENDA_PARCELAS` sem registros para o pedido;
- `TB_PEDIDO_VENDA_TOT.VLR_TOTAL` contem o valor correto;
- `TB_PEDIDO_VENDA.ID_PARCELA` aponta para `TB_PARCELAMENTO`;
- `TB_PARCELAMENTO.N_PARCELAS` define a quantidade.

Solucao atual:

- usar `VLR_TOTAL`;
- calcular parcelas em memoria;
- evitar consulta extra por pedido.

### Base Firebird 2.5 x Firebird 5

Diferenças mais importantes para a aplicacao:

- porta pode variar, normalmente `3050` ou `3052`;
- autenticacao pode variar;
- Firebird 5 do Clipp pode exigir `Legacy_Auth`;
- provider gerenciado pode falhar onde o cliente nativo funciona.

## Checklist ao adicionar nova consulta

- Usar aliases estaveis em todas as colunas.
- Evitar `SELECT *`.
- Limitar listagens com `FIRST`.
- Validar com base que tem parcelas detalhadas.
- Validar com base que nao tem parcelas detalhadas.
- Validar remoto via `isql.exe` quando `UsesRemoteServer=true`.
- Nao depender de view se a mesma informacao puder ser obtida por tabelas mais estaveis, salvo decisao documentada.
