# Árvore de habilidades e progressão

[[Catálogo de melhorias|139 melhorias nas três abas]] · [[Melhorias - Código.canvas|Canvas da aba Código]]

Fonte: captura de tela enviada pelo usuário em 15/12/2026. A imagem não mostra a versão do jogo nem a linguagem selecionada.

## Transcrição

Cada nível de recuo representa uma ligação na imagem. Os ramos seguem a ordem da esquerda para a direita. A tela mostra `while` em verde, `print()` em amarelo e os demais nós em cinza.

```text
while — comprado
└── print() — $15
    ├── a < b — $50
    │   ├── a + b — $50
    │   │   └── a - b — $50
    │   │       └── a * b — $50
    │   │           └── a / b — $50
    │   │               └── a % b — $50
    │   ├── ArrayList — $150
    │   │   └── int[] a — $225
    │   │       └── HashMap — $338
    │   └── i++ — $75
    │       └── for (;;) — $113
    ├── void f() — $100
    │   └── class — $150
    │       └── extends — $225
    │           └── import — $338
    ├── if (x) — $25
    │   ├── !a — $50
    │   │   └── a && b — $50
    │   │       └── a || b — $50
    │   ├── switch — $150
    │   │   └── ? : — $225
    │   ├── try/catch — $150
    │   ├── Aleatório — $150
    │   └── Processador ×2 — 0/3 · $150
    ├── Caixa — $100
    │   └── Relógio — $150
    │       └── Estação — $225
    ├── Caminhão — $100
    │   └── Prateleiras — $150
    ├── Posição — $100
    │   └── Visão — $150
    │       └── Mapa — $225
    │           └── Busca — $5000
    ├── Velocidade ×2 — $15
    │   └── Velocidade ×3 — $2500
    │       └── Velocidade ×4 — $5000
    ├── Dicas de tipo — $75
    │   └── Dicas de classes — $250
    ├── Logger — $100
    │   └── Parênteses coloridos — $150
    │       └── Recuo automático — $225
    │           └── Números de linha — $125
    └── Ranking — $2500
```

## Aplicação à extensão

Na inspeção local, o enum `JavaMarket.Java.LanguageFeature` contém `Variables`, `If`, `While`, `For`, `Methods`, `Arrays`, `Lists`, `Classes`, `Inheritance`, `Imports`, `Maps`, `Random`, `Comparisons`, `Arithmetic`, `Logic`, `Increments`, `Switch`, `Ternary`, `Print`, `Or`, `Not`, `Subtract`, `Multiply`, `Divide`, `Remainder` e `Exceptions`. Não há um valor `Else`. Isso reforça a hipótese de desbloqueio conjunto em Java. A equivalência em C# continua pendente.

A inspeção de 16/12/2026 em `JavaMarket.dll` encontrou `code.if` com pré-requisito `code.print`. A descrição menciona `if / else`. O registro `code.for` exige `code.increments`. Esses vínculos vêm do inicializador de `UpgradeCatalog`, nos argumentos `id` e `requires` de `Upgrade`. A descrição reforça a hipótese de que a mesma carta libera as duas ramificações. Falta observar o resultado em C#.

Veja [[Cartas da API|Desbloqueios da API]] para as cartas de métodos, incluindo `code.api.search` para `store.getStock(x, y)`.

- **Observado** — `if (x)` aparece abaixo de `print()`. O caminho até `for (;;)` passa por `a < b` e `i++`. Não há um nó separado para `else` na captura.
- **Inferido** — `ArrayList`, `HashMap` e `extends` sugerem Java. As linhas sugerem pré-requisitos de compra.
- **A confirmar** — Conferir a árvore em C# e verificar se comprar `if (x)` também libera `else` em um mundo novo no modo Clássico. [CODE-5](https://wgottschaltprojects.atlassian.net/browse/CODE-5)
