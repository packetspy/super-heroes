# 🦸‍♂️ Catálogo Super Hero | Viceri-SEIDOR

## 📋 Visão Geral

**Catálogo Super Hero** é uma aplicação web full-stack desenvolvida como solução para um desafio técnico. A aplicação gerencia um catálogo de super-heróis com suas características e superpoderes, implementando todas as funcionalidades CRUD com uma arquitetura moderna e escalável.

![.NET 8](https://img.shields.io/badge/.NET-8-purple)
![Vue.js 3](https://img.shields.io/badge/Vue.js-3-green)
![TypeScript](https://img.shields.io/badge/TypeScript-5-blue)

### Pré-requisitos

- [Docker](https://www.docker.com/get-started) e [Docker Compose](https://docs.docker.com/compose/install/)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (para desenvolvimento)
- [Node.js 18+](https://nodejs.org/) (para desenvolvimento frontend)
- [SQL Server 2022](https://www.microsoft.com/sql-server/sql-server-downloads) (opcional)

### 🐳 Execução com Docker (Recomendado)

A maneira mais simples de executar toda a aplicação:

```bash
# Clone o repositório (se aplicável)
# git clone <repositorio>

# Suba todos os containers
docker-compose up -d
```

#### Acesso após execução:

- 🌐 Frontend: http://localhost:3000
- 📚 API Swagger: http://localhost:7000/swagger
- 🗄️ SQL Server: localhost:5433 (usuário: sa, senha: 4bgXt6NwsQ&LkPvK)

### 🔧 Modo de Desenvolvimento

Para desenvolvimento com hot-reload e debugging:

Backend (.NET 8)

```bash
cd backend/src
dotnet restore
dotnet run

# API disponível em: http://localhost:7000
```

Frontend (Vue.js 3 + TypeScript)

```bash
cd frontend
npm install
npm run dev

# App disponível em: http://localhost:3000
```

## 🏗️ Arquitetura

### **Backend (.NET 8)**

```text
backend/src/
├── SuperHeroApi.Domain/          # Entidades de domínio e interfaces
├── SuperHeroApi.Application/     # DTOs, serviços e mapeamento
├── SuperHeroApi.Infrastructure/  # Repositórios e DbContext
├── SuperHeroApi.Api/             # Controllers, Swagger
└── SuperHeroApi.Tests/           # Testes unitários com xUnit
```

#### Principais características:

- DDD (Domain-Driven Design) com separação em camadas
- Entity Framework Core 8 com suporte a InMemory e SQL Server
- Primary Constructors para código mais limpo
- Mapeamento manual de DTOs (sem AutoMapper)
- Swagger/OpenAPI com documentação completa
- Validações (nome único, data, etc.)

### **Frontend (Vue.js 3 + TypeScript + Tailwind)**

```
frontend/
├── src/
│   ├── components/                 # Componentes reutilizáveis
│   │   ├── ConfirmationModal.vue   # Modal de confirmação
│   │   ├── HeroCard.vue            # Card de herói
│   │   ├── HeroModal.vue           # Modal de criação/edição
│   │   ├── MultiSelectTags.vue     # Select com tags
│   │   └── SearchBar.vue           # Campo de busca
│   ├── composables/                # Lógica reutilizável
│   │   └── useHeroes.ts            # Gerenciamento de estado
│   ├── services/                   # Comunicação com API
│   │   └── api.ts                  # Cliente HTTP tipado
│   ├── types/                      # Definições TypeScript
│   └── views/                      # Páginas/views
```

#### Principais características:

- Vue 3 Composition API com `<script setup>`
- TypeScript com tipagem forte em toda aplicação
- Tailwind CSS v4 com tema customizado
- Componentes modulares e reutilizáveis
- Composables para lógica de negócio
- Design responsivo inspirado em quadrinhos

### **Testes (xUnit)**

```bash
cd backend/src/SuperHeroApi.Tests
dotnet test
```

#### Cobertura de testes:

- Testes para service
- Testes para repository
- Testes para controllers

## 📊 Banco de Dados

### **Diagrama**

```text
┌─────────────┐       ┌─────────────────┐       ┌───────────────┐
│   Heroes    │       │ HeroSuperpowers │       │  Superpowers  │
├─────────────┤       ├─────────────────┤       ├───────────────┤
│ id (PK)     │◄──────┤ HeroId (FK)     │       │ id (PK)       │
│ name        │       │ SuperpowerId(FK)│──────►│ name          │
│ heroName    │       └─────────────────┘       │ description   │
│ birthDate   │                                 └───────────────┘
│ height      │
│ weight      │
└─────────────┘
```

#### Configurações

- Modo Desenvolvimento: Entity Framework InMemory
- Modo Produção: SQL Server via Docker
- Migrations: Code-First com Entity Framework
- Seed Data: Superpoderes pré-cadastrados

## ✅ Requisitos Atendidos

| Requisito                  | Status | Detalhes                                  |
| -------------------------- | :----: | ----------------------------------------- |
| CRUD Completo              |   ✅   | Create, Read, Update, Delete              |
| Entity Framework           |   ✅   | InMemory + SQL Server                     |
| Validação Nome Único       |   ✅   | HeroName único por herói                  |
| Gerenciamento Superpoderes |   ✅   | Tabela de junção N-N                      |
| Tratamento de Erros HTTP   |   ✅   | Códigos apropriados + mensagens           |
| Documentação Swagger       |   ✅   | OpenAPI com exemplos                      |
| Testes Unitários (xUnit)   |   ✅   | Cobertura de serviços e repositórios      |
| Frontend Vue.js 3          |   ✅   | TypeScript + Tailwind CSS                 |
| Interface Moderna          |   ✅   | Design responsivo inspirado em quadrinhos |

## 🛡️ Considerações de Segurança

### Implementadas

- Validação de entrada: Proteção contra dados malformados
- CORS restrito: Apenas frontend autorizado
- SQL Injection Prevention: Entity Framework parametriza queries

### Recomendações para Produção

- Autenticação/Autorização: Implementar JWT ou OAuth 2.0
- Rate Limiting: Limitar requisições por IP
- Health Checks: Monitoramento de saúde da API
- Logging Centralizado: ELK Stack ou Application Insights
- Secrets Management: Azure Key Vault / AWS Secrets Manager

## 🚀 Melhorias Técnicas Sugeridas

### Alta Prioridade

- Identificadores Únicos: Substituir int por Guid para maior segurança
- Paginação: Implementar paginação em listagens grandes
- Cache Redis: Cache de consultas frequentes
- Background Jobs: Processamento assíncrono de operações pesadas

### Médio Prazo

- API Versioning: Suporte a múltiplas versões da API
- GraphQL: Endpoint alternativo para consultas complexas
- Docker Multi-stage: Otimização de imagens Docker
- CI/CD Pipeline: GitHub Actions/GitLab CI

### Longo Prazo

- Microserviços: Dividir por domínios (Heróis, Superpoderes, Batalhas)
- Event Sourcing: Rastreabilidade completa de alterações
- Kubernetes: Orquestração de containers em escala
- Service Mesh: Istio para observabilidade e segurança

## 🎮 Sugestões para Roadmap de Evolução

- Internacionalização (i18n)
- Upload de Imagens: Avatar para cada herói
- Sidekicks: Associação de ajudantes
- Histórias: Background e histórias dos personagens
- Equipes de Heróis: Criar e gerenciar equipes
- Sistema de Vilões: Adversários e arcos de história
- Batalhas: Sistema de combate entre heróis/vilões
- Ranking e Conquistas: Sistema de progressão

## 📈 Métricas e Monitoramento

### Sugestões para produção:

- Application Insights: Telemetria detalhada
- Health Checks: /health, /ready, /live
- Metrics: Prometheus + Grafana
- Logging Structured: Serilog com enriquecimento
- APM: New Relic/Datadog para performance

<br><br><br><br>
Desenvolvido com ❤️ para o desafio técnico Viceri-SEIDOR
