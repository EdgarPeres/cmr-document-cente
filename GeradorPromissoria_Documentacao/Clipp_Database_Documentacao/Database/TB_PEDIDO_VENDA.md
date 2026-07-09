# TB_PEDIDO_VENDA

Documento historico de apoio. A fonte principal atual e `../../DATABASE.md`.

## Descricao

Tabela principal de pedidos de venda.

## Campos usados

- `ID_PEDIDO`: numero do pedido/documento.
- `ID_CLIENTE`: cliente/devedor.
- `DT_PEDIDO`: data base do pedido.
- `HR_PEDIDO`: hora usada na ordenacao dos pedidos recentes.
- `DT_VALIDA`: usada como vencimento em alguns cenarios de parcela unica.
- `ID_PARCELA`: plano de parcelamento.
- `ID_FMAPGTO`: forma de pagamento.
- `ID_STATUS`: status do pedido.

## Relacionamentos relevantes

- `ID_CLIENTE -> TB_CLIENTE.ID_CLIENTE`
- `ID_PARCELA -> TB_PARCELAMENTO.ID_PARCELA`
- `ID_FMAPGTO -> TB_FORMA_PAGTO_SIS.ID_FMAPGTO`

