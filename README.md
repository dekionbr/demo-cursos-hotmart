# Demo Cursos: assinaturas com Hotmart em .NET 10

Plataforma de cursos mínima que acompanha a série de artigos
**"Assinaturas com Hotmart em .NET 10"** no Medium.

A ideia é reproduzir, num projeto aberto, o problema real de uma integração de
assinatura: **o acesso do aluno depende de um pagamento que acontece fora da
aplicação.**

| Parte | Assunto | Status |
|---|---|---|
| 1 | A base: domínio, PostgreSQL, Docker e CI com testes unitários | ✅ este código |
| 2 | Integração com a Hotmart: Webhook 2.0, hottok, fila e idempotência | em breve |
| 3 | Testar sem depender do sandbox: payloads gravados e replay de eventos | em breve |

## Rodando

Só precisa de Docker:

```bash
docker compose up --build
```

Abra <http://localhost:8080>, entre com qualquer nome e e-mail, e assine pelo
**checkout simulado**. As aulas marcadas como prévia ficam abertas para todos.

Para rodar fora do contêiner (SDK .NET 10):

```bash
docker compose up -d db
dotnet run --project src/Cursos.Web
dotnet test
```

## Estrutura

```
src/
  Cursos.Dominio   Aluno, Curso, Aula, Assinatura (máquina de estados) e RegraDeAcesso
  Cursos.Infra     EF Core + PostgreSQL, migrações e o CheckoutSimulado
  Cursos.Web       ASP.NET Core MVC
tests/
  Cursos.Testes    xUnit: regras da assinatura e de acesso
```

### A assinatura como máquina de estados

```
Pendente ──Ativar──▶ Ativa ──MarcarAtraso──▶ Atrasada (carência de 3 dias)
                      ▲  │                      │
                      │  └──Cancelar──▶ Cancelada (acesso até o fim do período pago)
                      └────Ativar───────────────┘
Qualquer estado ──Revogar──▶ Revogada (reembolso/chargeback: acesso cai na hora; estado final)
```

Na Parte 1 as transições são disparadas pela própria aplicação. Na Parte 2 elas
passam a vir dos eventos da Hotmart, sem mudar o domínio: entra uma nova
implementação de `IProvedorDePagamento` no lugar do `CheckoutSimulado`.

## CI

O GitHub Actions roda, a cada push e pull request: restore com lock file,
build com warnings como erro, testes unitários e build da imagem Docker.

## Avisos

- O login é de demonstração (nome e e-mail, sem senha).
- As migrações rodam na subida da aplicação para simplificar a demo.
