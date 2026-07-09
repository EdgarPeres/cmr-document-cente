# TB_PED_VENDA_PARCELAS

Documento historico de apoio. A fonte principal atual e `../../DATABASE.md`.

## Campos usados

- `ID_PED_VENDA_PARCELA`
- `ID_PEDIDO`
- `ID_PARCELA`
- `ID_NUMPAG`
- `DT_VENCTO`
- `VALOR`

## Uso atual

- Quando existem registros para o pedido, cada registro representa uma parcela real.
- `DT_VENCTO` e usado como vencimento.
- `VALOR` e usado como valor da parcela.
- A soma de `VALOR` e apenas fallback para total do pedido.

## Regra importante

Nao assumir que esta tabela sempre tera registros.

Em bases reais do Clipp, pedidos podem ter:

- valor total em `TB_PEDIDO_VENDA_TOT.VLR_TOTAL`;
- plano em `TB_PARCELAMENTO`;
- nenhum registro em `TB_PED_VENDA_PARCELAS`.

