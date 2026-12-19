# O que é este projeto

Este é projeto se trata de um sistema para uma empresa/loja de impressão 3D, tendo funcionalidades desde gerenciamento de impressoras até exportação dedados e leitura de notas fiscais

## Como Utilizar

```bash
git clone (este repo)
cd (este repo)
dotnet run (camada exata)/Program.cs
```

## Arquitetura

(talvez vá remover os icones depois)
```md
 .
├──  docs
├── 󰣞 src
│   ├──  LayerFlow.Application
│   ├──  LayerFlow.Domain
│   │   ├──  Entities
│   │   └──  Enums
│   └──  LayerFlow.Infrastructure
└──  tests
    └──  LayerFlow.UnitTests
        ├──  Application
        ├──  Domain
        │   ├──  Builders
        │   └──  Factories
        └──  Infracstructure
```

O sistema segue uma arquitetura de camadas, mais especificamente (Onion, eu imagino)

- LayerFlow.Application: Camada de aplicação, possui os serviços e funcionalidades do sistema
- LayerFlow.Domain: Camada de domínio, contém os tipos, enums, classes em uso por todo o sistema, além das regras de negócio essenciais
- LayerFlow.Infrastructure: Camada de infraestrutura, conexão com o DB e operações I/O, no geral é aonde dados entram e são retirados
- LayerFlow.UnitTests: Camada de testes, aonde ficam os testes
