# Arquitetura do HelpFlow

O sistema é um monólito modular, adequado ao nível intermediário/complexo do projeto. Não utiliza microsserviços.

## Camadas do backend

- `Domain`: entidades e enumerações sem dependência da interface.
- `Application`: DTOs, cálculo de SLA, autenticação JWT e regras dos chamados.
- `Infrastructure`: Entity Framework Core, configuração do banco e dados demonstrativos.
- `Api`: controllers, autenticação, autorização, tratamento de erros e Swagger.

## Fluxo

1. O frontend React envia requisições REST com JWT.
2. A API valida o perfil e os dados recebidos.
3. Os serviços aplicam regras de SLA, reabertura, comentários e avaliação.
4. O Entity Framework grava as alterações no MySQL ou SQLite.
5. Cada mudança relevante cria uma nova entrada em `TicketHistory`.

## Entidades

- `User`, `Team` e `Category` organizam pessoas e atendimento.
- `Ticket` registra solicitação, prazo, prioridade, status e avaliação.
- `TicketComment` diferencia comentário público de nota interna.
- `TicketHistory` preserva alterações importantes.
- `TicketAttachment` armazena metadados dos arquivos.
- `AppSetting` mantém configurações como prazo de reabertura.
