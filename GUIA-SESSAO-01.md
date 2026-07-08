# Guia passo a passo — Sessão 01 (Setup + Esqueleto do Domínio)

> Guia de **processo**. Os comandos e configs vêm prontos; **o C# do domínio você escreve** — aqui
> estão os contratos, regras e armadilhas, não o corpo dos métodos. Siga na ordem: cada passo tem
> **Ação → Comando/Conteúdo → Verificação**. Só avance quando a verificação passar.

## Como trabalhar (o loop de cada passo)
1. **Meta verificável primeiro.** Antes de escrever, saiba qual comando/teste prova que o passo está pronto.
2. **Faça o mínimo** que satisfaz a meta. Sem features fora do escopo da sessão.
3. **Verifique.** Rode o comando de verificação. Vermelho → conserta antes de seguir.
4. **Commit pequeno** ao fim de cada bloco funcional (Passos 0,1,2,3,4 e depois por camada).

## Decisões já fechadas
- Nome: **RVM.IAM** → namespaces `RVM.IAM.Domain`, `.Infrastructure`, `.Api`, `.Domain.Tests`, `.Api.IntegrationTests`.
- **.NET 10** (SDK 10.0.301 confirmado). Docker rodando.
- **Raiz do repo = raiz da solução.** Trabalhe em `C:\IA\RVM.IAM`. NÃO crie pasta `RVM.IAM\RVM.IAM\` aninhada.

---

## Passo 0 — Git e higiene do repositório
**Ação:** iniciar versionamento e ignorar lixo de IDE/build antes de qualquer código.

**Comandos** (PowerShell, na raiz `C:\IA\RVM.IAM`):
```powershell
git init
dotnet new gitignore          # gera um .gitignore oficial do .NET (cobre bin/, obj/, .vs/)
```
Confira que o `.gitignore` cobre `.vs/`, `bin/`, `obj/`, `*.user`. Se `dotnet new gitignore` não existir na sua
versão, pegue o template padrão do dotnet e garanta essas entradas.

**Commit inicial** (só a doc que já existe):
```powershell
git add .gitignore 01-VISAO.md 02-ARQUITETURA.md 03-ROADMAP.md 04-BACKLOG.md AVALIACAO.md CLAUDE.md SESSAO-01.md STATE.md GUIA-SESSAO-01.md
git commit -m "chore: git init + gitignore + documentacao inicial (Sessao 01)"
```

**Verificação:** `git status` limpo; `git status --ignored` mostra `.vs/` ignorado (não rastreado).

---

## Passo 1 — Solução e os 5 projetos
**Ação:** criar a solução e os projetos em `src/` e `tests/`.

**Comandos:**
```powershell
dotnet new sln -n RVM.IAM
# .NET 10 gera RVM.IAM.slnx (formato XML novo) — é o esperado, não estranhe.

dotnet new classlib -n RVM.IAM.Domain          -o src/RVM.IAM.Domain          -f net10.0
dotnet new classlib -n RVM.IAM.Infrastructure  -o src/RVM.IAM.Infrastructure  -f net10.0
dotnet new web      -n RVM.IAM.Api             -o src/RVM.IAM.Api             -f net10.0
dotnet new xunit    -n RVM.IAM.Domain.Tests    -o tests/RVM.IAM.Domain.Tests  -f net10.0
dotnet new xunit    -n RVM.IAM.Api.IntegrationTests -o tests/RVM.IAM.Api.IntegrationTests -f net10.0

# remover boilerplate gerado
del src\RVM.IAM.Domain\Class1.cs
del src\RVM.IAM.Infrastructure\Class1.cs
del tests\RVM.IAM.Domain.Tests\UnitTest1.cs
del tests\RVM.IAM.Api.IntegrationTests\UnitTest1.cs

# adicionar à solução
dotnet sln add src/RVM.IAM.Domain src/RVM.IAM.Infrastructure src/RVM.IAM.Api tests/RVM.IAM.Domain.Tests tests/RVM.IAM.Api.IntegrationTests

# referências entre projetos
dotnet add src/RVM.IAM.Infrastructure reference src/RVM.IAM.Domain
dotnet add src/RVM.IAM.Api reference src/RVM.IAM.Infrastructure src/RVM.IAM.Domain
dotnet add tests/RVM.IAM.Domain.Tests reference src/RVM.IAM.Domain
dotnet add tests/RVM.IAM.Api.IntegrationTests reference src/RVM.IAM.Api src/RVM.IAM.Infrastructure src/RVM.IAM.Domain
```

**Verificação:** `dotnet build RVM.IAM.slnx` → **Compilação com êxito, 0 Erros**.

---

## Passo 2 — `Directory.Build.props` (regras de código centralizadas)
**Ação:** ligar `Nullable`, `ImplicitUsings` e **`TreatWarningsAsErrors`** para TODOS os projetos de uma vez.

**Conteúdo** — crie `Directory.Build.props` na **raiz** (`C:\IA\RVM.IAM`):
```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <LangVersion>latest</LangVersion>
  </PropertyGroup>
</Project>
```
Depois **remova** de cada `.csproj` as linhas `<TargetFramework>`, `<Nullable>`, `<ImplicitUsings>` que agora
estão duplicadas no props (deixe cada `.csproj` só com o que é específico dele: `Sdk`, `PackageReference`, `ProjectReference`).

**Armadilha:** ligar `TreatWarningsAsErrors` faz o **audit de segurança de pacotes (`NU1903`) virar erro de build**.
Isso é bom num IAM. Você vai encostar nisso nos Passos 3 e 5 — resolva subindo versão, **nunca suprimindo**.

**Verificação:** `dotnet build RVM.IAM.slnx` ainda compila (pode quebrar no Api por causa do OpenApi — resolvido no Passo 3).

---

## Passo 3 — Limpar o template do Api e pôr um health check
**Ação:** o `dotnet new web` traz o exemplo `weatherforecast`. Ele sai; entra só um health check (único endpoint permitido na sessão).

**No `src/RVM.IAM.Api/Program.cs`:** apague `summaries`, `WeatherForecast`, o `MapGet("/weatherforecast")`.
Deixe um endpoint mínimo, algo como `GET /health` retornando `Results.Ok(new { status = "ok" })`.

**Armadilha `NU1903` do OpenApi:** o template referencia `Microsoft.AspNetCore.OpenApi`, que puxa
`Microsoft.OpenApi 2.0.0` — **com vulnerabilidade alta conhecida**. Com `TreatWarningsAsErrors` ligado, o build quebra.
Duas saídas (escolha uma):
- **Recomendada (em escopo):** remova OpenAPI agora — tire `AddOpenApi()`/`MapOpenApi()` do `Program.cs` e o
  `PackageReference` do `Microsoft.AspNetCore.OpenApi` do `.csproj`. Documentação de API não é escopo da Sessão 01.
- **Alternativa:** manter OpenAPI e pinar a versão corrigida: rode `dotnet package search Microsoft.OpenApi` para achar
  a versão patcheada e adicione um `<PackageReference Include="Microsoft.OpenApi" Version="X.Y.Z" />` direto no Api.

**Verificação:** `dotnet run --project src/RVM.IAM.Api` e num outro terminal `curl http://localhost:<porta>/health`
→ 200. Build com **0 avisos**.

**Commit** (bloco de setup fechado): `feat: solucao, projetos, build props e health check`.

---

## Passo 4 — Infra local: PostgreSQL via Docker
**Ação:** subir um Postgres local reproduzível.

**Conteúdo** — `docker-compose.yml` na raiz:
```yaml
services:
  postgres:
    image: postgres:17
    container_name: rvm-iam-postgres
    environment:
      POSTGRES_DB: rvm_iam
      POSTGRES_USER: iam
      POSTGRES_PASSWORD: iam_dev_pwd
    ports:
      - "5432:5432"
    volumes:
      - iam_pgdata:/var/lib/postgresql/data
volumes:
  iam_pgdata:
```
```powershell
docker compose up -d
```
**Connection string** que você vai usar (guarde para os Passos 5/10): 
`Host=localhost;Port=5432;Database=rvm_iam;Username=iam;Password=iam_dev_pwd`

**Verificação:** `docker ps` mostra `rvm-iam-postgres` saudável.

---

## Passo 5 — Pacotes EF Core na Infrastructure
**Ação:** adicionar EF Core + provider Postgres, com as versões que **já trazem a transitiva de crypto corrigida**.

No `src/RVM.IAM.Infrastructure/RVM.IAM.Infrastructure.csproj`, adicione:
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.4" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.4">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
  <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.2" />
</ItemGroup>
```
E no `src/RVM.IAM.Api/RVM.IAM.Api.csproj` adicione `Microsoft.EntityFrameworkCore.Design` 10.0.4 (mesmo bloco),
para o `dotnet ef` conseguir usar o Api como startup no Passo 10.

**Armadilhas (as duas que te barram):**
- `Npgsql...PostgreSQL 10.0.0/10.0.2` puxa `System.Security.Cryptography.Xml 9.0.0` vulnerável (`NU1903`). Subir para
  o par **Npgsql 10.0.2 + EF 10.0.4** resolve — a transitiva já vem patcheada.
- Npgsql 10.0.2 **exige** EF >= 10.0.4. Se pinar EF em 10.0.2 você toma `NU1605` (downgrade). Mantenha os dois em 10.0.4/10.0.2.

**Verificação:** `dotnet build RVM.IAM.slnx` → 0 erro, 0 aviso (sem `NU1903`).

---

## Passo 6 — Domínio: camada `Common` (VOCÊ implementa)
Crie em `src/RVM.IAM.Domain/Common/`. Contratos e regras — o corpo é seu.

**`IDomainEvent`** — marcador de evento de domínio. Exponha `DateTime OccurredOnUtc { get; }`.

**`DomainException : Exception`** — `sealed`, um construtor `(string message)`. Serve para distinguir violação de
regra de negócio de falha de infra (a API traduz para 4xx nas próximas sessões).

**`Entity<TId> where TId : notnull`**
- `public TId Id { get; protected set; }`
- dois construtores: `protected Entity(TId id)` e um `protected Entity()` **sem parâmetros** (exclusivo p/ materializador do EF).
- Igualdade **por Id + tipo** (override `Equals`/`GetHashCode`). Duas entidades são iguais se mesmo tipo e mesmo Id.

**`AggregateRoot<TId> : Entity<TId>`**
- lista **privada** de `IDomainEvent`; exponha `IReadOnlyCollection<IDomainEvent> DomainEvents` (somente leitura).
- `protected void Raise(IDomainEvent e)` e `public void ClearDomainEvents()`.
- repita os dois construtores (`protected` com e sem Id) encaminhando para a base.

**Verificação:** `dotnet build src/RVM.IAM.Domain` compila.

---

## Passo 7 — Value Objects do Tenant (VOCÊ implementa)
Crie em `src/RVM.IAM.Domain/Tenants/`.

**`TenantId`** — `readonly record struct TenantId(Guid Value)`. Fábrica `static New()` que gera `Guid.NewGuid()`.
Motivo do strongly-typed id: impedir trocar acidentalmente um id de tenant por qualquer outro `Guid` nas assinaturas.

**`TenantName`** — `sealed record`, propriedade `Value` só-leitura, **construtor privado**, fábrica `static Create(string?)`:
- rejeita null/vazio/whitespace com `DomainException`; faz `Trim`; exige comprimento entre 2 e 100.
- exponha consts `MinLength`/`MaxLength` (os testes vão usar).

**`Slug`** — `sealed record` (será `partial` se usar `[GeneratedRegex]`), `Value` só-leitura, ctor privado, `static Create(string?)`:
- normaliza: remove acentos (Unicode `FormD` + descarta `NonSpacingMark`), `ToLowerInvariant`, troca cada sequência
  de `[^a-z0-9]+` por um único `-`, e apara `-` das pontas.
- valida: não pode ficar vazio após normalizar; máx **63** (limite de rótulo DNS, pensando no subdomínio futuro).

**`TenantStatus`** — `enum { Active = 1, Suspended = 2 }` (valores explícitos: vão para o banco).

**Verificação:** `dotnet build src/RVM.IAM.Domain` compila.

---

## Passo 8 — Aggregate `Tenant` (VOCÊ implementa)
`src/RVM.IAM.Domain/Tenants/Tenant.cs` e os eventos em `Tenants/Events/`.

**Eventos** (`sealed record`, implementam `IDomainEvent`, carregam `OccurredOnUtc`):
`TenantCreated(TenantId, string Name, string Slug, DateTime OccurredOnUtc)`, `TenantSuspended(TenantId, DateTime)`,
`TenantReactivated(TenantId, DateTime)`.

**`Tenant : AggregateRoot<TenantId>`** — este é o coração da sessão. Regras **inegociáveis**:
- Propriedades `Name` (TenantName), `Slug` (Slug), `Status` (TenantStatus) com **`private set`**. Nada público mutável.
- **Construtor privado** completo (recebe id, name, slug, status) + um **construtor privado sem parâmetros** só para o EF
  (aqui você lida com o não-nulo: `Name = null!;` etc., ou backing fields — decida e seja consistente).
- Fábrica `static Create(TenantName name, Slug slug)`: valida não-nulos, nasce **`Active`**, faz `Raise(TenantCreated...)`, retorna.
- `Suspend()`: se já `Suspended` → lança `DomainException`; senão muda estado e `Raise(TenantSuspended...)`.
- `Reactivate()`: se já `Active` → lança `DomainException`; senão muda estado e `Raise(TenantReactivated...)`.

**Teste mental antes de seguir:** "um handler consegue mudar o estado do Tenant sem passar por um método que protege a
invariante?" Se sim, você deixou um setter público escapar.

**Verificação:** `dotnet build src/RVM.IAM.Domain` compila.

**Commit:** `feat(domain): aggregate Tenant, value objects e eventos`.

---

## Passo 9 — Testes de domínio (VOCÊ escreve) — critério de aceite forte
Em `tests/RVM.IAM.Domain.Tests/Tenants/`. xUnit puro (sem libs extras). Cubra **no mínimo**:

`TenantName`: cria válido faz trim · null/vazio/whitespace lançam (`[Theory]`) · curto demais lança · longo demais lança.
`Slug`: normalização correta (`[Theory]` — ex.: `"  Açaí & Cia!  "` → `"acai-cia"`, `"MAIÚSCULAS"` → `"maiusculas"`,
`"---Já-Normalizado---"` → `"ja-normalizado"`) · vazio lança · só-símbolos lança · longo demais lança.
`Tenant`: nasce Active com Id e dados · emite `TenantCreated` · `Suspend` de Active muda e emite evento ·
`Suspend` já suspenso lança · `Reactivate` de suspenso muda e emite · `Reactivate` já ativo lança.

> Dica: para checar o evento use `Assert.Single(tenant.DomainEvents)` + `Assert.IsType<...>`. Chame
> `ClearDomainEvents()` após o `Create` quando quiser isolar o evento da transição.

**Verificação:** `dotnet test tests/RVM.IAM.Domain.Tests` → **tudo verde**.

**Commit:** `test(domain): cobertura do Tenant, VOs e transicoes`.

---

## Passo 10 — DbContext, ValueConverters e migration inicial
`src/RVM.IAM.Infrastructure/Persistence/`.

**`IamDbContext : DbContext`** — ctor `(DbContextOptions<IamDbContext>)`, `DbSet<Tenant> Tenants`, e no
`OnModelCreating` chame `ApplyConfigurationsFromAssembly(typeof(IamDbContext).Assembly)`.

**`TenantConfiguration : IEntityTypeConfiguration<Tenant>`** — pontos que **têm** que estar certos:
- `ToTable("tenants")`, `HasKey(t => t.Id)`.
- **Strongly-typed id:** `Property(t => t.Id).HasConversion(id => id.Value, v => new TenantId(v)).ValueGeneratedNever()`
  — `ValueGeneratedNever` porque o Id nasce no domínio (`TenantId.New()`), não no banco.
- **VOs:** `Property(t => t.Name).HasConversion(n => n.Value, v => TenantName.Create(v)).HasMaxLength(100)`; idem `Slug`
  com `HasMaxLength(63)`.
- **Unicidade do slug:** `HasIndex(t => t.Slug).IsUnique()`.
- **Status legível:** `Property(t => t.Status).HasConversion<string>().HasMaxLength(20)`.
- **Eventos não persistem:** `builder.Ignore(t => t.DomainEvents)`.

**Factory design-time** (`IDesignTimeDbContextFactory<IamDbContext>`) para o `dotnet ef` construir o contexto fora do
runtime: leia a connection string de uma env var (ex.: `IAM_DB_CONNECTION`) com fallback para a do Passo 4, e use `.UseNpgsql(cs)`.

**Gerar e aplicar a migration:**
```powershell
dotnet new tool-manifest              # se ainda não existir
dotnet tool install dotnet-ef

dotnet dotnet-ef migrations add InitialCreate -p src/RVM.IAM.Infrastructure -s src/RVM.IAM.Api
dotnet dotnet-ef database update      -p src/RVM.IAM.Infrastructure -s src/RVM.IAM.Api
```

**Verificação:** a pasta `Migrations/` aparece na Infrastructure; conectando no Postgres a tabela `tenants` existe com
coluna `slug` indexada única e `status` como texto.

**Commit:** `feat(infra): DbContext, mapeamento do Tenant e migration inicial`.

---

## Passo 11 — CI no GitHub Actions
**Conteúdo** — `.github/workflows/ci.yml`:
```yaml
name: CI
on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]
jobs:
  build-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
      - run: dotnet restore RVM.IAM.slnx
      - run: dotnet build RVM.IAM.slnx --no-restore -c Release
      - run: dotnet test RVM.IAM.slnx --no-build -c Release
```

**Verificação:** YAML válido; ao dar `push` na `main`, o workflow roda restore/build/test verde. (O push do repo pro
GitHub pode ser um passo à parte, quando você tiver o remoto.)

**Commit:** `ci: build e testes no GitHub Actions`.

---

## Encerramento da sessão
Quando terminar (ou travar), me chame: **"fechar sessão"**. Aí eu executo o protocolo do `CLAUDE.md` —
avaliação crítica em `SESSAO-01-AVALIACAO.md`, atualizo `STATE.md`, gero o guia da `SESSAO-02.md` e movo itens no `04-BACKLOG.md`.

### Checklist de aceite da Sessão 01
- [ ] Solução + 5 projetos + `Directory.Build.props` com `TreatWarningsAsErrors`
- [ ] `docker-compose.yml` sobe Postgres; migration inicial aplicada (tabela `tenants`)
- [ ] Aggregate `Tenant` com domínio rico: VOs, fábrica, transições protegidas, eventos, **sem setter público**
- [ ] Testes de domínio verdes (nome inválido, slug normalizado, transições inválidas lançando `DomainException`)
- [ ] CI em GitHub Actions (restore/build/test)
- [ ] `dotnet build` **0 erro / 0 aviso** e `dotnet test` verde
