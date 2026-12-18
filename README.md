
# 🛒💻 TechStore

**E-commerce Full Stack em .NET 8, ASP.NET Core & Blazor WebAssembly**  

[![Acessar TechStore Online](https://img.shields.io/badge/Acessar%20Projeto-Online-4f46e5?style=for-the-badge&logo=netlify&logoColor=white)](https://lojatechstore.netlify.app/)
[![Repositório no GitHub](https://img.shields.io/badge/Repositório-GitHub-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/dalieneroque/TechStore)

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?style=flat-square&logo=blazor&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Render-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![Acessibilidade WCAG 2.2](https://img.shields.io/badge/Acessibilidade-WCAG%202.2-10b981?style=flat-square)


---

## Sobre o Projeto

O **TechStore** é uma aplicação completa de **e-commerce** construída para simular um ambiente real de software corporativo. O projeto integra um **backend em ASP.NET Core Web API** com um **frontend em Blazor WebAssembly**, aplicando arquitetura em camadas, boas práticas de engenharia de software e **inclusão digital (WCAG 2.2)**.

---

## Deploy em Produção

A aplicação está totalmente publicada em nuvem e pronta para uso:

| Camada | Tecnologia | Hospedagem |
| :--- | :--- | :--- |
| **Frontend** | Blazor WebAssembly | [Netlify](https://lojatechstore.netlify.app/) |
| **Backend** | ASP.NET Core Web API | Render |
| **Banco de Dados** | PostgreSQL | Render |

---

## Design System & Acessibilidade (WCAG 2.2)

A interface foi projetada com foco em **usabilidade, contraste e acessibilidade para pessoas com deficiência visual**:

- **Dark Mode & Light Mode:** Tema escuro como padrão, com seletor para tema claro e persistência automática no `localStorage` do navegador.
- **Navegação por Teclado:** *Skip link* (*"Pular para o conteúdo principal"*), anéis de foco visíveis de alto contraste (`:focus-visible`) e envio semântico de formulários.
- **Compatibilidade com Leitores de Tela (NVDA, TalkBack, VoiceOver):** Uso criterioso de `aria-label`, `aria-live`, `role="status"`, `role="alert"`, `aria-busy`, `aria-hidden` em ícones decorativos, `<caption>` em tabelas e `for`/`id` em formulários.
- **Conforto Visual:** Suporte a `@media (prefers-reduced-motion: reduce)` para usuários com sensibilidade a movimento.
- **CSS Escalável:** Tokens de design centralizados em `wwwroot/css/app.css`, organizados em camadas (Base, Acessibilidade, Componentes, Blazor UI e Overrides de Tema).

---

## Funcionalidades

### 🔐 Autenticação & Perfil
- Registro de usuários e login com autenticação **JWT**.
- Alteração de senha na área de perfil.
- Controle de acesso baseado em *Roles* (`Admin` / usuário comum).

### 🛍️ Catálogo de Produtos
- Listagem de produtos com destaque na página inicial e carrossel acessível.
- Busca de produtos por nome e página de detalhes.
- Controle de estoque, relacionamento **Categoria ↔ Produtos** e exclusão lógica (*Soft Delete*).

### 🛒 Carrinho de Compras & Pedidos
- Adição e remoção de itens com cálculo automático do valor total.
- Carrinho vinculado ao usuário autenticado.
- Finalização de pedido integrada ao `PedidosController`, limpeza automática do carrinho e tela de confirmação.

### 🛠️ Painel Administrativo
- Acesso restrito por *Role* (`Admin`).
- Cadastro de categorias e produtos.
- Edição de nome, descrição, preço, estoque, categoria e URL da imagem com pré-visualização dinâmica.
- Exclusão de produtos com confirmação e feedback acessível.

---

## Arquitetura

O projeto segue uma estrutura modular em camadas:

```
TechStore/
├── API/             # Controllers e endpoints REST
├── Application/     # Regras de negócio e DTOs
├── Core/            # Entidades de domínio e interfaces de repositório
├── Infrastructure/  # Persistência de dados, DbContext e Migrations
├── Web/             # Frontend Blazor WebAssembly e Design System (CSS/ARIA)
└── Tests/           # Projeto preparado para testes automatizados

```

**Padrões e princípios aplicados:**

* Repository Pattern
* DTO Pattern
* Dependency Injection (DI)
* Princípios SOLID
* Separação de responsabilidades

---

## Stack Tecnológica

| Área | Tecnologias |
| --- | --- |
| **Backend** | C#, .NET 8, ASP.NET Core Web API, Entity Framework Core, AutoMapper, Swagger/OpenAPI |
| **Banco de Dados** | PostgreSQL *(migrado a partir do SQL Server)* |
| **Frontend** | Blazor WebAssembly, HTML5, CSS3, Bootstrap 5, Bootstrap Icons |
| **Ferramentas** | Git, GitHub, REST API, Netlify, Render |

---

## Status do Projeto

* [x] Backend em ASP.NET Core e autenticação JWT
* [x] Migração de banco de dados (SQL Server → PostgreSQL)
* [x] Frontend em Blazor WebAssembly integrado à API
* [x] Carrinho de compras, busca de produtos e fluxo de pedidos
* [x] Painel administrativo completo (produtos e categorias)
* [x] Design System com Modo Escuro/Claro e Acessibilidade WCAG 2.2
* [x] Deploy em produção (Netlify + Render)
* [ ] Expansão da cobertura de testes unitários

---


## 💻 Como Executar Localmente

Para rodar o **TechStore** na sua máquina, siga os passos abaixo:

1. **Pré-requisitos:** Certifique-se de ter o [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), o [PostgreSQL](https://www.postgresql.org/download/) e o [Git](https://git-scm.com/) instalados.
2. **Clonar o repositório:** No terminal, execute:

```
   git clone https://github.com/dalieneroque/TechStore.git
   cd TechStore
```


3. **Configurar o Banco e JWT:** No arquivo `appsettings.json` (ou `appsettings.Development.json`) do projeto `TechStore.API`, informe a string de conexão do seu PostgreSQL local em `ConnectionStrings:DefaultConnection` e uma chave secreta em `Jwt:Key`.
4. **Aplicar as Migrations:** Com o PostgreSQL em execução, crie as tabelas do banco com:
```
dotnet ef database update --project TechStore.Infrastructure --startup-project TechStore.API
```



5. **Executar o Backend (API):** Inicie a API com:

```
dotnet run --project TechStore.API
```
A documentação interativa do Swagger ficará disponível no endereço local exibido no terminal.

6. **Executar o Frontend (Web):** Em um segundo terminal, suba a aplicação Blazor WebAssembly com:
```
dotnet run --project TechStore.Web
```



*(Verifique apenas se a URL base da API no projeto Web aponta para o endereço local onde a API está rodando.)*



---

## Contato


[![LinkedIn](https://custom-icon-badges.demolab.com/badge/LinkedIn-0A66C2?logo=linkedin-white&logoColor=fff)](https://www.linkedin.com/in/daliene-roque-a5b167269/)
[![GitHub](https://img.shields.io/badge/GitHub-%23121011.svg?logo=github&logoColor=white)](https://github.com/DalieneRoque)
[![YouTube](https://img.shields.io/badge/YouTube-%23FF0000.svg?logo=YouTube&logoColor=white)](https://www.youtube.com/channel/UCzS1CS4ll7-4kWyIwYVhz9w)
[![Discord](https://img.shields.io/badge/Discord-%235865F2.svg?&logo=discord&logoColor=white)](https://discord.gg/5EsYDnNDky)
[![Instagram](https://img.shields.io/badge/Instagram-%23E4405F.svg?logo=Instagram&logoColor=white)](https://www.instagram.com/dalieneroque/)
[![Linktree](https://img.shields.io/badge/LinkTree-1de9b6?logo=linktree&logoColor=white)](https://linktr.ee/dalieneroque)

<hr />

*Este projeto representa minha evolução prática em **Engenharia de Software**, unindo arquitetura em camadas, desenvolvimento full stack e acessibilidade digital.*



