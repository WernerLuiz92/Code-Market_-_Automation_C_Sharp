# Catálogo de melhorias

[[Início]] · [[Árvore de habilidades|Captura da aba Código]] · [[Fontes do jogo]]

| Aba | Entradas | Fichas | Diagrama |
|---|---:|---|---|
| Código | 45 | [[Melhorias - Código]] | [[Melhorias - Código.canvas\|Abrir Canvas]] |
| Serviços | 68 | [[Melhorias - Serviços]] | [[Melhorias - Serviços.canvas\|Abrir Canvas]] |
| Loja | 26 | [[Melhorias - Loja]] | [[Melhorias - Loja.canvas\|Abrir Canvas]] |
| **Total** | **139** | | |

## O que foi observado

- `UpgradeCatalog` registra as fichas. `UpgradeBranch` define as três abas. `UpgradeTreeWindow.CreateBranch` monta cada árvore com os registros retornados por `UpgradeCatalog.Shown`.
- Cada ficha reúne o efeito associado à compra e as cartas que passam a ter esse pré-requisito atendido. Algumas também exigem um nível de jogador, comparado por `UpgradeState.LevelReached`.
- Os preços nas fichas vêm de `Upgrade.CostOfNext`, das funções de preço do catálogo e, quando aplicável, de `ShopCatalog`. As melhorias graduais mostram o preço-base de cada compra. O valor exibido passa pelo divisor do mundo, com arredondamento para cima, e pelo desconto de 5% por nível de `store.discount.card`, até 25%. Por exemplo, o preço-base de `code.if` é $50 e a captura mostra $25.
- `UpgradeCatalog.Hidden` oculta seis entradas em Endless. `ParentOf` pode pular um pré-requisito oculto ao desenhar a árvore. Os Canvas mostram as ligações do catálogo e marcam as seis entradas afetadas.
- `Upgrade.Describe` pode adaptar descrições à linguagem e ao nível comprado. As descrições do vault resumem a fonte interna. Os cartões de API usam as chaves comuns do catálogo. [[Cartas da API]]

## A conferir no jogo

- Build exibida pelo jogo, nomes em português, valores finais das compras e estados iniciais em Clássico e Endless.
- Sintaxe de cada recurso na linguagem selecionada, com prioridade para `if`, `else` e `for` em C#. [CODE-5](https://wgottschaltprojects.atlassian.net/browse/CODE-5)
- Efeitos das compras graduais, pré-requisitos que dependem do estado da loja e diferenças entre o catálogo e as cartas visíveis.

## Imagens e fonte

Inspeção estática de `Game/Game Files/Managed/JavaMarket.dll`, identificada em [[Fontes do jogo]]. A build Steam continua pendente. `UpgradePictures.For` seleciona a arte e `ItemIcons.Picture` chama a renderização da Unity para os ícones de objetos e de várias melhorias. A correspondência com imagens isoladas dos arquivos locais segue pendente.

A imagem de abertura é a capa oficial da [página do Code Market na Steam](https://store.steampowered.com/app/5451260/Code_Market/), de igoroja.
