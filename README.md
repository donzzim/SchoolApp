# SchoolApp — guia de arquitetura

API escolar didática em ASP.NET Core / .NET 10, Entity Framework Core e PostgreSQL.

## Funcionalidades implementadas

Cursos, turmas, usuários, matrículas e notas possuem DTOs, contratos, serviços, repositórios e controllers HTTP com operações de criação, consulta, atualização e exclusão lógica. Cadastro e login emitem JWTs. Todas as listagens HTTP são paginadas, inclusive as consultas de turmas e notas do usuário autenticado.

## Arquitetura e responsabilidades

O fluxo é controller → interface de serviço → serviço → interface de repositório → repositório EF Core → PostgreSQL. Controllers tratam HTTP; serviços coordenam operações e convertem entidades em DTOs; repositórios consultam e persistem dados. A composição das dependências fica em `School.Infra.Ioc`.

| Projeto ou pasta | Responsabilidade |
| --- | --- |
| `School.API/Controllers` | Endpoints de cursos, turmas, usuários, matrículas e notas. |
| `School.API/Models` e `Extensions` | Parâmetros, cabeçalhos e integração HTTP da paginação. |
| `School.API/Middleware` | Tratamento global de exceções. |
| `School.Application/DTO`, `Interfaces` e `Services` | Contratos de entrada/saída, casos de uso e mapeamento. |
| `School.Application/Exceptions` | Exceções de aplicação. |
| `School.Domain/Entities`, `Interfaces` e `Account` | Entidades e contratos de persistência/autenticação. |
| `School.Domain/Pagination` | Coleção `PagedList<T>` e metadados independentes de HTTP e EF Core. |
| `School.Infra.Data/Context`, `EntitiesConfiguration` e `Migrations` | Contexto, mapeamentos e evolução do banco. |
| `School.Infra.Data/Repositories` e `Helpers` | Consultas, persistência e execução da paginação no banco. |
| `School.Infra.Data/Identity` | Verificação de credenciais e geração de JWT. |
| `School.Infra.Ioc` | Injeção de dependências, configuração JWT e acesso às claims. |
| `School.Application.Tests` | Executável mínimo reservado para testes futuros; os testes e repositórios simulados anteriores foram removidos. |

As referências seguem Application → Domain, Infra.Data → Domain, Infra.Ioc → Application + Infra.Data e API → Infra.Ioc. O domínio não depende de HTTP nem de EF Core.

## Modelo e regras atuais

Curso agrupa turmas; turma referencia curso; matrícula vincula usuário e turma; nota referencia matrícula e curso. DTOs evitam expor hashes e sais de senha e limitam os dados retornados. Consultas detalhadas de matrícula incluem usuário e turma; consultas detalhadas de turma incluem curso.

Serviços de turma verificam a existência do curso. Matrículas são criadas ativas e com data UTC. Notas são criadas com data UTC e aprovação para valores a partir de 60; atualizações resolvem o curso pela matrícula e turma. O primeiro usuário recebe o papel Admin e os seguintes Student. Senhas usam HMACSHA512 com hash e sal; a atualização de usuário altera nome e email.

Repositórios fazem exclusão lógica por `Deleted`. Os filtros já existentes são preservados nas listagens; ainda não há política uniforme para excluir registros apagados em todas as consultas. Atualizações de matrícula usam uma nova entidade, podendo sobrescrever campos omitidos com valores padrão.

Data Annotations são validadas automaticamente por `[ApiController]`; chamadas diretas aos serviços não executam essa validação. Registros ausentes geram `NotFoundException`. O middleware inclui o código identificado no corpo, mas ainda define HTTP 500 para todas as exceções capturadas.

## Contratos de paginação

Listagens usam `GetAllAsync(pageNumber, pageSize)` ou seus métodos específicos de filtro e retornam `PagedList<T>`. Serviços mapeiam somente os itens da página e preservam `CurrentPage`, `PageSize`, `TotalCount` e `TotalPages` recebidos do repositório.

Repositórios aplicam os filtros e ordenam por ID antes de contar e executar `Skip`/`Take` no banco. A contagem considera todo o conjunto filtrado, antes do recorte da página. Páginas além do total retornam uma coleção vazia com os metadados do conjunto.

No HTTP, `PageNumber` inicia em 1 (padrão 1) e `PageSize` aceita de 1 a 50 (padrão 10). Valores inválidos geram HTTP 400. Exemplo: `GET /api/Course?PageNumber=1&PageSize=10`.

A resposta contém um array de DTOs e o cabeçalho `Pagination` com JSON: `currentPage`, `itemsPerPage`, `totalItems` e `totalPages`. `Access-Control-Expose-Headers` expõe `Pagination` para clientes em navegadores; isso não configura, por si só, uma política CORS completa.

## Endpoints HTTP implementados

| Recurso | Rota base | DTO de criação | DTO de atualização |
| --- | --- | --- | --- |
| Cursos | `/api/Course` | `CoursePostDto` | `CoursePutDto` |
| Turmas | `/api/SchoolClass` | `SchoolClassPostDto` | `SchoolClassPutDto` |
| Usuários | `/api/User` | `UserPostDto` | `UserPutDto` |
| Matrículas | `/api/Enrollment` | `EnrollmentPostDto` | `EnrollmentPutDto` |
| Notas | `/api/Grade` | `GradePostDto` | `GradePutDto` |

Cada rota base oferece GET paginado e POST; `GET /{id}` consulta um registro e `DELETE /{id}` faz exclusão lógica. PUT na rota base recebe ID no DTO, exceto usuários, que usam `PUT /api/User/{id}`. As operações retornam HTTP 200 quando bem-sucedidas; cadastro de usuário retorna nome e JWT.

| Endpoint adicional | Comportamento |
| --- | --- |
| `GET /api/SchoolClass/user` | Turmas paginadas do usuário identificado pelo JWT. |
| `GET /api/Grade/user/schoolclass/{id}` | Notas paginadas do usuário autenticado na turma indicada pela rota. |
| `POST /api/User/login` | Valida email e senha e retorna nome e JWT; credenciais inválidas geram 400. |
| `GET /api/User/route-test` | Confirma acesso para Admin ou Student. |

Cursos e matrículas exigem Admin. Turmas e notas exigem Admin nas operações gerais; as consultas específicas do usuário aceitam Admin e Student. As demais operações de usuário não declaram autorização. Cadastro rejeita email em uso por usuário não excluído.

## Execução e configuração

São necessários SDK .NET 10 e PostgreSQL. Configure `ConnectionStrings:DefaultConnection` e `Jwt:Issuer`, `Jwt:Audience`, `Jwt:SecretKey` por configuração local, variáveis de ambiente ou User Secrets. Não versione credenciais reais.

```powershell
dotnet restore SchoolApp.sln
dotnet build SchoolApp.sln
dotnet ef database update --project School.Infra.Data --startup-project School.API
dotnet run --project School.API
```

As migrações versionam o esquema; alterações de entidades podem exigir novas migrações. Os nomes históricos Classes/ClassId foram migrados para SchoolClass/SchoolClassId. Swagger fica disponível em desenvolvimento em `/swagger`.

A composição registra serviços, repositórios e contexto com lifetime scoped. JWT valida emissor, audiência, expiração e assinatura. O pipeline inclui exceções, HTTPS, autorização e controllers; a hospedagem mínima pode inserir autenticação automaticamente a partir dos serviços registrados.

## Validação

```powershell
dotnet run --project School.Application.Tests
dotnet build SchoolApp.sln
```

O projeto de testes mantém apenas um ponto de entrada mínimo para continuar executável. Sua execução confirma que o projeto inicia; não há testes automatizados ativos nem verificação de banco ou HTTP após a remoção solicitada.

## Propostas futuras

- Criar novos testes de serviços e testes de integração HTTP/banco, incluindo paginação.
- Uniformizar validação, filtros de exclusão lógica e autorização.
- Corrigir os códigos HTTP do middleware de exceções.
- Usar respostas de criação com HTTP 201 e localização do recurso.

Mantenha este guia em português e atualize arquitetura, contratos, regras, endpoints, execução e validação junto com o código. Serviços sem controllers não devem ser descritos como endpoints.
