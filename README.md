# 🧾 Controle de Pedidos – API de Gestão.

API desenvolvida em .NET para gerenciar pedidos, incluindo cadastro de itens, criação de pedidos, listagem e controle básico de fluxo.


## 📌 Sobre o Projeto:

É uma API REST construída em ASP.NET Core que simula o backend para controle e criação de pedidos.

Ela permite:

- Listar Cardápio;
- Criar pedidos;
- Listar pedidos;
- Calcular valores;
- Registrar itens do cardápio;
- Salvar dados em banco via Entity Framework Core.

O objetivo é demonstrar:

- Organização em camadas;
- Uso de EF Core com Migrations;
- Boas práticas de API REST;
- Separação de responsabilidades.


## 🚀 Como Rodar o Projeto:

Abaixo estão os passos completos para iniciar localmente.

1️ Requisitos: 

Certifique-se de que você tem instalado:

- .NET 8;
- SQL Server (LocalDB, Docker ou servidor local);
- Visual Studio / VS Code.

2️ Configurar a Connection String:

No arquivo appsettings.json, configure sua conexão:

```
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=GoodHamburgerDB;Trusted_Connection=True;"
}
```

3️ Aplicar as Migrations e Criar o Banco:

No terminal, na raiz do projeto:

```
dotnet ef database update
```

Caso precise gerar novamente:

```
dotnet ef migrations add Inicial
dotnet ef database update

```

4️⃣ Rodar a API:

No terminal:

```
dotnet run
```

5️ Testar as Rotas da API: 

Via Swagger.

<img width="1001" height="575" alt="Swagger" src="https://github.com/user-attachments/assets/d90b4354-ae95-4363-aeb9-cc9b8e93a455" />


## 📌 Tecnologias Utilizadas:

- ASP.NET Core;
- Entity Framework Core;
- SQL Server;
- LINQ;
- Injeção de Dependência;
- Swagger UI.
