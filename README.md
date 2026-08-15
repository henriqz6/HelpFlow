# HelpFlow

Central completa de chamados de TI com controle de SLA, histórico imutável, anexos, comunicação entre solicitante e suporte e dashboards por perfil. O projeto demonstra conhecimentos em C#, ASP.NET Core, Entity Framework Core, React, TypeScript, SQL e regras de negócio.

## Funcionalidades

### Solicitante

- Cadastro, login, logout, perfil e alteração de senha.
- Abertura de chamado com categoria, prioridade, descrição e anexo.
- Número público legível no padrão `HF-2026-00001`.
- Busca, filtros, paginação e acompanhamento do SLA.
- Comentários públicos, reabertura dentro do prazo e avaliação de 1 a 5.

### Técnico

- Fila de chamados atribuídos ou ainda sem responsável.
- Mudança de status, prioridade e responsável.
- Comentários públicos e notas internas invisíveis ao solicitante.
- Indicadores de chamados no prazo, próximos do vencimento e atrasados.

### Administrador

- Visualização completa da operação.
- Gestão de usuários, perfis, equipes e categorias.
- Configuração do prazo de reabertura.
- Exportação CSV e dashboard operacional.

### Regras principais

- Status: aberto, triagem, atendimento, aguardando usuário, resolvido e fechado.
- SLA: crítico 4h, alto 8h, médio 24h e baixo 72h.
- Histórico de status, prioridade e responsável nunca é alterado ou removido.
- Anexos limitados a 5 MB nos formatos PNG, JPG, PDF ou TXT.
- Autorização por perfil aplicada no backend com JWT.

## Tecnologias

- **Backend:** .NET 10 LTS, ASP.NET Core Web API, C#, Entity Framework Core, JWT e Swagger.
- **Frontend:** React 19, TypeScript, Vite e TanStack Query.
- **Banco:** MySQL 8.4 no Docker e SQLite para desenvolvimento rápido.
- **Qualidade:** xUnit, Vitest, Testing Library, ESLint, TypeScript estrito e build com avisos tratados como erro.
- **Infraestrutura:** Docker Compose, Nginx e GitHub Actions.

## Como executar no Windows

1. Instale e abra o [Docker Desktop](https://www.docker.com/products/docker-desktop/).
2. Extraia o arquivo ZIP.
3. Dê dois cliques em `INICIAR_NO_WINDOWS.bat`.
4. Depois da inicialização, abra http://localhost:5173.

Também é possível executar no terminal:

```bash
docker compose up --build
```

- Interface: http://localhost:5173
- API: http://localhost:8080/api
- Swagger: http://localhost:8080/swagger

Para encerrar, use `PARAR_NO_WINDOWS.bat` ou `docker compose down`.

## Contas demonstrativas

| Perfil | E-mail | Senha |
|---|---|---|
| Solicitante | `solicitante@demo.com` | `Help123!` |
| Técnico | `tecnico@demo.com` | `Help123!` |
| Administrador | `admin@demo.com` | `Help123!` |

## Execução para desenvolvimento

### Backend

Requisitos: .NET SDK 10.

```bash
cd backend/HelpFlow.Api
dotnet restore
dotnet run
```

Por padrão, o backend usa SQLite e cria `helpflow.db` automaticamente.

### Frontend

Requisitos: Node.js 22 ou superior.

```bash
cd frontend
npm install
npm run dev
```

## Testes e qualidade

```bash
cd backend/HelpFlow.Tests
dotnet test

cd ../../frontend
npm test
npm run lint
npm run build
```

## Estrutura

```text
HelpFlow/
├── backend/
│   ├── HelpFlow.Api/       Domain, Application, Infrastructure e API
│   └── HelpFlow.Tests/     Testes de SLA e regras de chamados
├── frontend/               React, TypeScript e teste de interface
├── docs/                   Arquitetura, regras e API
├── .github/workflows/      Integração contínua
└── docker-compose.yml
```

## Autor

Henrique Pereira da Silva — estudante de Sistemas de Informação e técnico em Desenvolvimento de Sistemas.

## Licença

MIT.
