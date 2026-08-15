# Verificação do HelpFlow

## Implementado

- [x] Autenticação JWT, cadastro, perfil e senha.
- [x] Perfis solicitante, técnico e administrador.
- [x] Abertura, busca, filtros, ordenação e paginação.
- [x] Seis status e quatro prioridades.
- [x] Atribuição manual e filas por técnico.
- [x] SLA com estados no prazo, próximo e atrasado.
- [x] Comentários públicos e notas internas.
- [x] Histórico imutável.
- [x] Anexos seguros de até 5 MB.
- [x] Reabertura configurável e avaliação.
- [x] Dashboards por perfil.
- [x] Administração de usuários, equipes e categorias.
- [x] Relatório CSV e Swagger.
- [x] Docker, MySQL, SQLite e dados demonstrativos.
- [x] Testes, CI e documentação.

## Verificações

- Backend: build .NET 10 concluído sem avisos.
- Backend: 10 testes xUnit aprovados.
- Frontend: lint e build de produção aprovados.
- Frontend: 1 teste de interface aprovado.
- Fluxo HTTP real: login dos três perfis, abertura `HF-2026-00004`, atribuição, mudança de status, comentário público, nota interna oculta, histórico, anexo e relatório CSV aprovados.
