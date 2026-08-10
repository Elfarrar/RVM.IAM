# CLAUDE.md — Manual de Operação do Projeto Sentinel IAM

> **Regras do ecossistema — stack base, VPS, segredos, numeração e fluxo — estão na skill
> `padrao-rvm`.** Aqui fica o que é do IAM.
>
> Este arquivo é lido pela instância CLI (Claude Code) no início de TODA sessão.
> Ele define como trabalhar, como avaliar e como encerrar sessões. Siga-o rigorosamente.

## ⚠️ Antes de codar: a pergunta que não foi respondida

O **ADR-007 descomissionou o RVM.AUTH** e todos os apps do ecossistema passaram a usar **Identity
in-app** (OpenIddict embutido) — foi isso que destravou o on-premise do GestorDeObras e eliminou a
dependência externa de auth. **Nenhum produto RVM consome este serviço hoje, e nenhum está previsto
para consumir.**

Ou seja: o IAM não é mais infraestrutura do ecossistema — é um **produto de portfólio** que precisa
justificar-se sozinho. Antes de investir sessão aqui, confirmar com o Rafael para que ele existe.
Está aberto desde 02/08/2026 (`C:\IA\Projetos\CLAUDE.md § Em decisão ou parados`).

## Estado real (conferido em 10/08/2026)

- **Há código**: 5 projetos (`RVM.IAM.Api`, `.Domain`, `.Infrastructure` + 2 de teste). O
  `Projetos/CLAUDE.md` ainda diz "só documentação, zero código" — **desatualizado**.
- `STATE.md` diz "Sessão 01 não iniciada / Build n/a" — também não bate com o código existente.
  **Ao retomar, a primeira tarefa é reconciliar `STATE.md` com o repositório.**
- Último commit: 02/08/2026. Sem ambientes provisionados, sem deploy, só `ci.yml`.
- **Prefixo de task: `IAM-`**, branch `iam-NNN`. Segredos: `ACESSOS-E-SENHAS.md` global (não há
  `docs/ACESSOS.md` neste repo).

## O que é este projeto

SaaS de IAM (Identity and Access Management) multi-tenant para portfólio.
Cada empresa (tenant) tem um admin que gerencia usuários, roles, permissões e segurança.

- **Backend:** ASP.NET Core **.NET 10** (conferido em `Directory.Build.props`), ASP.NET Core Identity
  customizado para multi-tenancy
- **Frontend:** React + TypeScript + Vite — ⚠️ **planejado, não existe** (não há `package.json` no
  repo). Diverge do padrão Blazor do ecossistema; confirmar antes de começar.
- **Arquitetura:** Vertical Slices na camada de aplicação + Domínio rico compartilhado
- **Banco:** PostgreSQL, EF Core, isolamento por `TenantId` com Global Query Filters

Detalhes em `01-VISAO.md` e `02-ARQUITETURA.md` — ⚠️ **na raiz do repositório, não em `docs/`**
(`docs/` contém apenas o Vault).

## Fluxo de trabalho por sessão

### 1. Início da sessão
1. Leia `STATE.md` para saber onde o projeto parou.
2. Leia o guia da sessão atual em `GUIA-SESSAO-NN.md` (na raiz).
3. Confirme com o usuário o escopo antes de codar. Se o guia estiver desatualizado
   em relação ao código real, diga isso explicitamente e proponha correção.

### 2. Durante a sessão
- Implemente APENAS o escopo da sessão. Se o usuário pedir algo fora do escopo,
  registre no `04-BACKLOG.md` e pergunte se ele quer trocar o escopo ou adiar.
- Respeite as decisões arquiteturais de `02-ARQUITETURA.md`. Se uma decisão
  se provar ruim na prática, NÃO a contorne silenciosamente: exponha o problema,
  proponha alternativa e, se aceita, atualize o documento com um ADR.
- Domínio rico: regras de negócio vivem nos aggregates, não nos handlers.
  Handler orquestra; entidade decide.

### 3. Encerramento da sessão (obrigatório — nunca pule)
Quando o usuário disser que a sessão terminou (ou pedir "fechar sessão"):

1. **Avaliação crítica do código** produzido na sessão, usando
   `AVALIACAO.md`. Salve em `SESSAO-NN-AVALIACAO.md` (na raiz).
2. **Atualize `STATE.md`** com o que foi feito, o que ficou pendente e dívidas técnicas.
3. **Gere o guia da próxima sessão** em `GUIA-SESSAO-NN.md` (na raiz), com objetivos
   concretos, critérios de aceite e armadilhas previstas.
4. **Atualize `04-BACKLOG.md`** movendo itens concluídos e adicionando dívidas.

### Regras da avaliação crítica (inegociáveis)
- **Proibido elogio vazio.** Não escreva "ótimo trabalho", "código excelente" ou similar.
- Todo apontamento deve citar **arquivo e trecho concreto**, não impressões gerais.
- Classifique problemas por severidade: `[CRÍTICO]` (bug, falha de segurança,
  vazamento entre tenants), `[IMPORTANTE]` (design ruim, dívida cara), `[MENOR]` (estilo, nit).
- Em um projeto de IAM, **qualquer possibilidade de vazamento entre tenants é
  automaticamente [CRÍTICO]** e bloqueia a próxima sessão até ser corrigida.
- Se a sessão foi fraca ou o escopo não foi cumprido, escreva isso literalmente.
- Aponte também o que está adequado, mas apenas quando for verdade e com justificativa
  técnica ("query filter cobre o caso X porque Y"), nunca como cortesia.

## Como adicionar novas features (a pedido do usuário)

Quando o usuário pedir uma feature nova:
1. Adicione-a ao `04-BACKLOG.md` com descrição, valor e complexidade estimada (P/M/G).
2. Se a feature afeta arquitetura (novo aggregate, mudança de schema, novo fluxo de auth),
   registre um ADR em `02-ARQUITETURA.md`.
3. Se a feature muda o escopo do produto, atualize `01-VISAO.md`.
4. Encaixe-a no `03-ROADMAP.md` na fase apropriada — e diga honestamente se
   ela deve esperar (ex.: SSO antes de RBAC estar pronto é ordem errada).

## Regras de código

- .NET: nullable habilitado, `TreatWarningsAsErrors`, testes com xUnit.
- Toda entidade tenant-scoped tem `TenantId` e é coberta por Global Query Filter.
  Nunca confie apenas em `WHERE` manual.
- Endpoints: Minimal APIs agrupadas por slice. Um slice = uma pasta em
  `Features/<Área>/<CasoDeUso>/`.
- Frontend: TypeScript estrito, chamadas de API centralizadas, nunca armazenar
  access token em `localStorage` (usar memória + refresh token em cookie httpOnly).
- Commits pequenos e descritivos ao fim de cada bloco funcional.

## O que NÃO fazer

- Não gerar código fora do escopo da sessão sem aprovação.
- Não marcar tarefa como concluída sem que compile e os testes passem.
- Não suavizar avaliações. O usuário pediu explicitamente crítica dura.
- Não deixar `TODO` no código sem registro correspondente no backlog.
