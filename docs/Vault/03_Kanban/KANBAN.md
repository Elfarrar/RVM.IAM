# Kanban — RVM.IAM

> Kanban **local**, criado em 02/08/2026 (TASK-824). Numeração: `IAM-NNN`.

## 🔴 Estado: só documentação. **Nenhuma linha de código.**

O próprio `STATE.md` do projeto diz: *"Apenas a documentação. Nenhuma linha de código."* · Sessão 01
não iniciada · Fase do roadmap: Fase 1 — Fundação · Build: n/a · Testes: n/a.

Existem `01-VISAO.md`, `02-ARQUITETURA.md`, `03-ROADMAP.md`, `04-BACKLOG.md`, `AVALIACAO.md`,
`GUIA-SESSAO-01.md`, `SESSAO-01.md`, `STATE.md`, um `.slnx`, `docker-compose.yml` e diretórios `src/`
e `tests/` — mas o código nunca começou. O único commit é o CI.

## ⚠️ Antes de escrever a primeira linha: a pergunta que ninguém fez

**O ecossistema já teve um IdP próprio e o desativou de propósito.** O RVM.AUTH foi **decomissionado
em 12/06/2026** pelo ADR-007, e o ERPAgro passou a ter Identity **in-app** (OpenIddict embutido) — em
produção desde então, sem RVM.AUTH. A decisão registrada foi: um IdP central separado custava mais do
que entregava para três apps.

O RVM.IAM é, no desenho, exatamente o que foi desligado. **Isso pode estar certo** — as razões mudam,
e um IAM como *produto* (vendável) é diferente de um IAM como *infra interna*. Mas a razão precisa
estar escrita antes do primeiro commit, senão o projeto reconstrói o que foi removido sem saber.

- [[IAM-001]] — (P0) **Registrar a justificativa** em ADR: por que o RVM.IAM existe dado que o
  RVM.AUTH foi decomissionado; se é produto ou infra; e o que ele faz que o Identity in-app do ERPAgro
  não faz. **Precede qualquer código.** Ver `Projetos/Vault/04_Decisions/ADR-007-*`.

## 🔲 Decisões em aberto (do próprio STATE.md)

- [[IAM-002]] — Confirmar a **versão do .NET**. ⚠️ O `STATE.md` sugere "8 LTS ou 9" — mas **todo o
  ecossistema RVM está em .NET 10**. Escolher 8 ou 9 aqui criaria o único repo fora do padrão, sem
  ganho visível. Recomendação: **.NET 10**, como os outros 11.
- [[IAM-003]] — Confirmar o **nome** ("Sentinel" era sugestão). Trocar agora custa zero; depois dos
  namespaces, não.

## Recomendação honesta

Enquanto o `IAM-001` não estiver respondido, **este é o repo de menor prioridade dos 12**: é o único
sem uma linha de código, competindo por atenção com três produtos que têm usuário e receita em jogo
(ERPAgro, Canivete, Fiscal). Não há nada aqui que se perca por esperar.
