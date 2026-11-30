# 📦 CBTSWE2_Prova2 - Sistema Integrado (API, Desktop e Web)

> Prova II desenvolvida para a disciplina de **CBTSWE2 - ADS 671** (Professor: Wellington Tuler Moraes).
> Solução composta por uma Web API com ASP.NET Core, uma aplicação Desktop (Windows Forms) para gestão de usuários e um Web Site (ASP.NET Core MVC) com autenticação para gestão de produtos, utilizando Entity Framework Core e banco de dados local SQLite.

## 👨‍💻 Autores

| Nome | Prontuário |
| :--- | :--- |
| **ADRIANO JÚNIOR DE SOUZA ALMEIDA** | CB3030644 |
| **ARTHUR LANZILOTTI FARJANES** | CB3031306 |

## ✨ Funcionalidades

- [x] **Banco de Dados Local (SQLite):** Armazenamento das entidades **Usuário** (`Id`, `Nome`, `Senha`, `Status`) e **Produto** (`Id`, `Nome`, `Preco`, `Status`, `IdUsuarioCadastro`, `IdUsuarioUpdate`), gerado automaticamente ao iniciar a API.
- [x] **Web API RESTful (`Prova2.API`):** Endpoints completos para criação, leitura, atualização e exclusão (CRUD) de **Usuários** e **Produtos**, além de autenticação de usuários ativos.
- [x] **Aplicação Desktop (`Prova2.Desktop`):** Interface gráfica em Windows Forms destinada à gestão completa de usuários (cadastro, listagem, atualização, ativação/inativação e exclusão) consumindo a API.
- [x] **Web Site (`Prova2.Web`):** Aplicação ASP.NET Core MVC protegida por login via sessão; permite que apenas usuários ativos autenticados realizem o CRUD de produtos.
- [x] **Rastreabilidade de Produtos:** Registro automático do usuário responsável pelo cadastro (`IdUsuarioCadastro`) e do último usuário responsável por alterações no produto (`IdUsuarioUpdate`), incluindo mudanças de status.
- [x] **Documentação Interativa:** Swagger integrado na API para testes rápidos dos endpoints.

## 🛠️ Tecnologias Utilizadas

- **Plataforma:** .NET 8.0
- **Linguagem:** C#
- **API:** ASP.NET Core Web API
- **Desktop:** Windows Forms (.NET 8.0)
- **Web:** ASP.NET Core MVC (Razor Views e Bootstrap)
- **Banco de Dados:** SQLite
- **ORM:** Entity Framework Core

## 🚀 Como Executar

1. Clone este repositório em sua máquina local.
2. Abra a solução `CBTSWE2_Prova2.sln` no **Visual Studio 2022**.
3. No **Gerenciador de Soluções**, clique com o botão direito sobre a solução `CBTSWE2_Prova2` e selecione **Configurar Projetos de Inicialização...**.
4. Marque a opção **Vários projetos de inicialização** e defina a ação **Iniciar** para os três projetos: `Prova2.API`, `Prova2.Desktop` e `Prova2.Web`.
5. Clique em **Executar (F5)** ou no botão **Iniciar** (o arquivo do banco SQLite `prova2.db` será criado automaticamente).
6. Na aplicação **Desktop**, cadastre um usuário com o status **Ativo**.
7. No navegador, acesse **`http://localhost:5001`** (`Prova2.Web`), faça login com o usuário cadastrado e gerencie os produtos.
8. *(Opcional)* Para testar os endpoints diretamente pelo Swagger, acesse **`http://localhost:5000/swagger`**.