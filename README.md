# PedidoSync

Integração de pedidos e estoque entre um ERP e uma loja virtual, em **.NET 10**.

Projeto pessoal para aplicar, num domínio que conheço da prática (integração ERP ↔ e-commerce), arquitetura em camadas, testes e mensageria. Ele é construído em etapas, e cada etapa fecha com testes passando.

## Arquitetura

```
src/
  PedidoSync.Domain          → entidades e regras de negócio (sem dependências externas)
  PedidoSync.Application     → casos de uso
  PedidoSync.Infrastructure  → persistência e integrações
  PedidoSync.Api             → ASP.NET Core Web API
tests/
  PedidoSync.Domain.Tests    → testes de unidade (xUnit)
```

As referências apontam sempre para dentro: o Domain não conhece banco, framework nem API. Trocar o banco de dados mexe só em Infrastructure e na configuração da Api.

## O que já está pronto

- Estrutura em camadas com dependências unidirecionais
- Entidade `Produto` com invariantes protegidas: estoque e preço não ficam inválidos, setters privados, construtor privado reservado ao ORM
- `DomainException` para violações de regra de negócio
- 10 testes de unidade com xUnit (`Fact` / `Theory`, padrão Arrange-Act-Assert)

## Roteiro

- [x] Estrutura da solução em camadas
- [x] Entidade de domínio com invariantes
- [x] Testes de unidade (xUnit)
- [ ] EF Core code-first + PostgreSQL (Docker)
- [ ] API REST + injeção de dependência (ciclos de vida scoped/transient/singleton)
- [ ] Consultas otimizadas (AsNoTracking, Include, projeções)
- [ ] Mensageria com RabbitMQ + BackgroundService + consumo idempotente
- [ ] Testes de integração
- [ ] CI com GitHub Actions

## Como rodar

Pré-requisito: .NET SDK 10.0.403 (fixado no `global.json`).

```bash
dotnet build
dotnet test
```

## Autor

Rafael Nascimento · [github.com/Rafasgn](https://github.com/Rafasgn)
