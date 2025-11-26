# GameStore - Loja de Jogos de Video Game

Aplicação web desenvolvida com **.NET 9** aplicando **Clean Architecture**, **Domain-Driven Design (DDD)** e as melhores práticas de desenvolvimento. Atende a todos os requisitos obrigatórios com CRUD completo, validações personalizadas, busca dinâmica com AJAX e padrões de arquitetura corporativa.

##  Arquitetura em Camadas

O projeto está estruturado em 4 camadas seguindo os princípios de Clean Architecture:

### **Domain (Domínio)**
- `Entities/`: Entidades ricas do domínio (Game, Category)
- `Validations/`: Validações personalizadas (MinimumPrice, ValidGameTitle)
- Contém a lógica de negócio central e regras do domínio

### **Application (Aplicação)**
- `ViewModels/`: DTOs para transferência de dados entre camadas
- `Interfaces/`: Contratos de serviços (IGameService, ICategoryService)
- `Services/`: Implementação da lógica de aplicação
- `Mapping/`: Configuração Mapster para mapeamento de objetos

### **Infrastructure (Infraestrutura)**
- `Data/`: DbContext, configurações EF Core e seed data
- `Repositories/`: Implementação de repositórios genéricos e específicos
- `Interfaces/`: Contratos de repositórios
- `Factories/`: Factory pattern para criação de repositórios

### **Presentation (Apresentação)**
- `Controllers/`: Controllers MVC (GamesController, CategoriesController)
- `Views/`: Views Razor com interface responsiva

##  Funcionalidades Implementadas

### CRUD Completo
- Criar, Listar, Editar e Excluir Jogos
- Criar, Listar, Editar e Excluir Categorias
- Relacionamento 1:N entre Game e Category

### Busca Dinâmica com AJAX
- Busca em tempo real por título, desenvolvedora ou descrição
- Filtro por categoria
- Sem recarregamento de página (AJAX)
- Interface responsiva com Bootstrap 5

### Validações Personalizadas
1. **MinimumPriceAttribute**: Valida preço mínimo de R$ 9,99
2. **ValidGameTitleAttribute**: Valida que o título contém letras e não excede caracteres especiais

### Mapeamento com Mapster
- Mapeamento automático entre Game ↔ GameViewModel
- Mapeamento automático entre Category ↔ CategoryViewModel
- Sem acoplamento entre camadas de domínio e apresentação

### Entity Framework Core
- Migrations automáticas
- Configurações de entidades explícitas
- Relacionamento com cascata restrita (OnDelete.Restrict)
- Seed data com jogos populares

##  Tecnologias Utilizadas

- **.NET 9** - Framework web moderno
- **ASP.NET Core MVC** - Padrão MVC
- **Entity Framework Core 9** - ORM para acesso a dados
- **SQL Server** - Banco de dados relacional
- **Mapster 7.4.0** - Mapeamento de objetos
- **Bootstrap 5** - Framework CSS responsivo
- **Data Annotations** - Validações declarativas
- **jQuery** - Busca dinâmica com AJAX

##  Pré-requisitos

- .NET 9 SDK instalado
- SQL Server (LocalDB, Express ou instância completa)
- Visual Studio 2022 / VS Code
- Git (opcional)


## 📖 Guia de Uso

### Adicionar um Jogo
1. Navegue para "Jogos"
2. Clique em "Adicionar Novo Jogo"
3. Preencha os campos obrigatórios
4. Clique em "Criar"

### Buscar Jogos
1. Na página de Jogos, use a barra de busca
2. Digite o título, desenvolvedora ou descrição
3. Resultados aparecem em tempo real via AJAX
4. Filtre por categoria conforme necessário

### Editar Jogo
1. Na listagem, clique no botão "Editar"
2. Modifique os campos desejados
3. Clique em "Salvar"

### Excluir Jogo
1. Na listagem, clique no botão "Excluir"
2. Confirme a exclusão

## Princípios de Arquitetura

- **Clean Architecture**: Separação clara entre responsabilidades e camadas
- **DDD**: Entidades ricas com comportamento e validações
- **SOLID**: Aplicação de todos os 5 princípios SOLID
- **Repository Pattern**: Abstração de acesso a dados
- **Factory Pattern**: Criação flexível de repositórios
- **Dependency Injection**: Inversão de controle via DI container
- **Separation of Concerns**: Cada camada com sua responsabilidade

## Estrutura do Projeto

\`\`\`
GameStore/
├── Domain/
│   ├── Entities/
│   │   ├── Entity.cs
│   │   ├── Category.cs
│   │   └── Game.cs
│   └── Validations/
│       ├── MinimumPriceAttribute.cs
│       └── ValidGameTitleAttribute.cs
├── Application/
│   ├── ViewModels/
│   │   ├── CategoryViewModel.cs
│   │   └── GameViewModel.cs
│   ├── Interfaces/
│   │   ├── ICategoryService.cs
│   │   └── IGameService.cs
│   ├── Services/
│   │   ├── CategoryService.cs
│   │   └── GameService.cs
│   └── Mapping/
│       └── MappingConfig.cs
├── Infrastructure/
│   ├── Data/
│   │   └── GameStoreDbContext.cs
│   ├── Repositories/
│   │   ├── Repository.cs
│   │   ├── CategoryRepository.cs
│   │   └── GameRepository.cs
│   ├── Interfaces/
│   │   ├── IRepository.cs
│   │   ├── ICategoryRepository.cs
│   │   └── IGameRepository.cs
│   └── Factories/
│       └── RepositoryFactory.cs
├── Presentation/
│   ├── Controllers/
│   │   ├── HomeController.cs
│   │   ├── GamesController.cs
│   │   └── CategoriesController.cs
│   └── Views/
│       ├── Games/
│       │   ├── Index.cshtml
│       │   ├── Create.cshtml
│       │   ├── Edit.cshtml
│       │   ├── Details.cshtml
│       │   ├── Delete.cshtml
│       │   └── _GamesTable.cshtml
│       ├── Categories/
│       ├── Home/
│       └── Shared/
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── appsettings.json
├── Program.cs
└── GameStore.csproj
\`\`\`

##  Comandos Úteis

# Criar nova migration
dotnet ef migrations add NomeMigration

# Aplicar migrations
dotnet ef database update

# Remover última migration
dotnet ef migrations remove

# Listar migrations
dotnet ef migrations list

# Restaurar pacotes NuGet
dotnet restore

# Build
dotnet build

# Executar com ambiente Development
dotnet run --configuration Development

##  Dados de Exemplo

O projeto inclui seed data automático com:

**Categorias:**
- Ação (ID: 11111111-1111-1111-1111-111111111111)
- RPG (ID: 22222222-2222-2222-2222-222222222222)
- Esportes (ID: 33333333-3333-3333-3333-333333333333)

**Jogos:**
- The Legend of Zelda: Breath of the Wild - R$ 299,90
- Elden Ring - R$ 249,90
- FIFA 24 - R$ 299,90

##  Requisitos Atendidos

-  Estrutura em 4 camadas (Domain, Application, Infrastructure, Presentation)
-  Relacionamento 1:N (Category → Games)
-  Mapeamento com Mapster
-  Persistência com EF Core + SQL Server
-  CRUD completo funcional
-  2 Validações personalizadas (MinimumPrice, ValidGameTitle)
-  Busca dinâmica com AJAX
-  Injeção de Dependências (DI) e Inversão de Controle (IoC)
-  Código limpo e bem organizado
-  Projeto totalmente executável

##  Solução de Problemas

### Erro de conexão com banco de dados
- Verifique se SQL Server está em execução
- Corrija a connection string em `appsettings.json`
- Certifique-se que o banco de dados foi criado

### AJAX não está funcionando
- Verificar se jQuery está carregado
- Abrir console do navegador para ver erros
- Validar que o endpoint `/Games/Search` está correto

### Migrations não funcionam
\`\`\`bash
# Limpar e recriar
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
\`\`\`

##  Recursos Adicionais

- [Documentação .NET 9](https://learn.microsoft.com/pt-br/dotnet/)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Domain-Driven Design](https://www.domainlanguage.com/ddd/)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)

Para caso o projeto não rode, professor, por favor tentar instalar as seguintes depenencias:

dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.Design

Migrations:
dotnet ef migrations add InitialCreate -c GameStoreDbContext -o Infrastructure/Migrations
dotnet ef database update -c GameStoreDbContext
