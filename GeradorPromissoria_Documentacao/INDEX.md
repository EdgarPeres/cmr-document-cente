# CMR Document Center - Indice tecnico

Este diretorio descreve o estado atual da aplicacao. Ele deve ser mantido junto com o codigo e serve como base para manutencao por desenvolvedores humanos e agentes de IA.

## Leitura recomendada

1. `PRD.md`: objetivo do produto, escopo atual e fora de escopo.
2. `ARCHITECTURE.md`: solucao, projetos, camadas e fluxo de execucao.
3. `DOMAIN.md`: entidades, regras de negocio e comportamento esperado.
4. `CLIPP_INTEGRATION.md`: configuracao `cmr.ini`, Firebird, cliente nativo, consultas e limitacoes.
5. `CLIPP_FIREBIRD_REFERENCE.md`: referencia reutilizavel para futuras integracoes com Clipp/Firebird.
6. `DATABASE.md`: tabelas/campos Clipp usados pela aplicacao.
7. `RELEASE.md`: build, publicacao, instalador e validacao de distribuicao.
8. `TROUBLESHOOTING.md`: problemas conhecidos e diagnosticos.
9. `DECISIONS.md`: decisoes arquiteturais e historico tecnico.
10. `CONTRIBUTING.md`: padroes para alteracoes futuras.

## Documentos auxiliares

- `BACKLOG.md`: lista de melhorias e pendencias.
- `ROADMAP.md`: direcao de evolucao por versao.
- `UI_GUIDELINES.md`: padroes visuais e de experiencia.
- `Clipp_Database_Documentacao/Database`: documentacao historica das tabelas investigadas.

## Regras de manutencao da documentacao

- Atualize `DECISIONS.md` quando mudar uma decisao de arquitetura, distribuicao ou integracao.
- Atualize `DATABASE.md` quando usar nova tabela, coluna ou regra de derivacao de dados do Clipp.
- Atualize `CLIPP_INTEGRATION.md` quando mudar `cmr.ini`, conexao Firebird, autenticacao, adaptador nativo ou consultas.
- Atualize `CLIPP_FIREBIRD_REFERENCE.md` quando uma descoberta for util para outros projetos Clipp.
- Atualize `RELEASE.md` quando mudar perfil de publicacao, Inno Setup, recursos empacotados ou instalador.
- Prefira exemplos reais e curtos.
- Evite documentar comportamento desejado como se ja estivesse implementado.
