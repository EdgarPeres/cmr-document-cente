# Consultas Clipp

Documento historico de apoio. A fonte principal atual e `../../DATABASE.md`.

## Pedidos recentes

A consulta atual combina:

- `TB_PEDIDO_VENDA`;
- `TB_CLIENTE`;
- `TB_CLI_PF`;
- `TB_CLI_PJ`;
- `TB_PEDIDO_VENDA_TOT`;
- `TB_PED_VENDA_PARCELAS`;
- `TB_PARCELAMENTO`.

## Valor total

Fonte principal:

```sql
TB_PEDIDO_VENDA_TOT.VLR_TOTAL
```

Fallback:

```sql
SUM(TB_PED_VENDA_PARCELAS.VALOR)
```

Regra atual:

```sql
COALESCE(TOT.VLR_TOTAL, SUM(PARC.VALOR), 0)
```

## Parcelas

Prioridade:

1. registros reais em `TB_PED_VENDA_PARCELAS`;
2. calculo em memoria com dados de `TB_PARCELAMENTO`.

