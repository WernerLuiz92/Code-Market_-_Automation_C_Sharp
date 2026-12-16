# Desbloqueios da API

[[API do Code Market]] · [[Árvore de habilidades|Árvore de habilidades e progressão]] · [[Guia das linguagens|Linguagens do jogo]]

## Como a ajuda decide o que mostrar

`ReferenceCatalog.MethodPage` associa a entrada a `WithCardOf`. A consulta usa `UpgradeCatalog.CardFor` com o receptor e o nome de cadastro. Primeiro procura o método, depois o tipo. Quando existe uma carta, a ajuda verifica se o nível é maior que zero. Em `UpgradeCatalog.MethodOpen` também entram o modo de jogo e a compatibilidade com cartas antigas.

Os 40 vínculos de `MethodCards` e os três padrões de `ObjectCards` resultam na tabela abaixo. Por exemplo, `customer.getPatience` tem regra própria e `customer.isAdult` herda a do tipo. Os identificadores são internos. O progresso do mundo precisa ser informado pelo jogador.

| Carta padrão | Chamadas no cadastro comum |
|---|---|
| `code.api.clock` | `store.getHour`, `store.getMinute`, `store.getDay` |
| `code.api.map` | `store.getWidth`, `store.getHeight`, `store.getEntity`, `store.getCashierCell`, `store.getPackerCell`, `store.getRegisterSide`, `store.getRegisterNumber`, `cell.getX`, `cell.getY`, `cell.equals` |
| `code.api.position` | `robot.getX`, `robot.getY`, `robot.getFacing`, `robot.getNumber` |
| `code.api.register` | `robot.isAtRegister`, `robot.getCustomer`, `robot.isAtBag`, `customer.isAdult` |
| `code.api.search` | `store.isFree`, `store.getStock`, `store.find`, `store.findAll`, `store.getPickupDirections` |
| `code.api.season` | `store.getSeason` |
| `code.api.shelves` | `robot.getShelf`, `shelf.getProduct`, `shelf.getCount`, `shelf.getCapacity`, `shelf.isFull`, `shelf.isEmpty` |
| `code.api.sight` | `robot.canMove`, `robot.look`, `robot.isFacing`, `robot.isAtPickup` |
| `code.api.truck` | `robot.isAtTruck`, `robot.getDelivery`, `store.getMoney`, `store.getBuyPrice`, `store.getTruckCapacity`, `store.isTruckHere`, `store.isTruckAway`, `store.getGarageX`, `store.getGarageY`, `store.getGarageSide` |
| `store.patience` | `store.getWaitingCustomer`, `customer.getPatience` |
| Sem carta associada | `robot.move`, `robot.turn`, `robot.pick`, `robot.getLoad`, `robot.getCapacity`, `robot.has`, `robot.getCarried`, `robot.getList`, `robot.putOnShelf`, `robot.takeOrder`, `robot.putInBag`, `store.callDelivery`, `store.getRemaining`, `store.sendTruckAway`, `order.getProducts`, `order.getCount`, `order.getRemaining`, `order.getTotal`, `order.isDone`, `order.remove`, `order.removeRemaining` |

## Exceções

- Em Endless, `UpgradeCatalog.Gone` exclui todas as operações de `Shelf` e estas 13 chamadas de `EndlessGone` — `robot.getDelivery`, `robot.getShelf`, `robot.isAtTruck`, `store.callDelivery`, `store.getBuyPrice`, `store.getGarageSide`, `store.getGarageX`, `store.getGarageY`, `store.getRemaining`, `store.getTruckCapacity`, `store.isTruckAway`, `store.isTruckHere`, `store.sendTruckAway`.
- Em Endless, `store.getMoney` passa de `code.api.truck` para `code.api.register`.
- Para `store.getStock`, `MethodOpen` também aceita nível positivo em `code.api.stock.kept`. O acesso remoto difere de `Shelf.getCount`, `isEmpty` e `isFull`, que exigem posição e orientação corretas segundo `ShelfApi.Invoke`.

## Filtros da página de Product

`ReferenceCatalog.ProductMethodOpen` usa o progresso para montar a lista de operações visíveis. `ReferenceProgress.AnyGoods` busca ao menos um produto da categoria cujo expositor esteja aberto. `IsOpen` considera a liberação do expositor ou sua posse. Esses filtros descrevem a página de ajuda. A execução de cada operação ainda precisa de conferência.

| Filtro | Operações | Critério |
|---|---|---|
| AdultGoods | `isAlcohol`, `isAdultsOnly` | Algum produto restrito a adultos |
| IsPremium, IsElite | `isPremium`, `isElite` | Produto da respectiva categoria |
| IsVending, IsInfinite | `isVending`, `isInfinite` | Produto de máquina ou de estoque infinito, respectivamente |
| Seasons | `getSeason`, `isInSeason` | Produto sazonal |
| Sem filtro específico | `getName`, `getPrice`, `getRack` | Caminho padrão |

## Evidência e limites

Inspeção estática de `JavaMarket.dll` em 16/12/2026. Build instalada desconhecida. A falta de uma carta específica permite outras restrições, como obter o receptor, possuir um expositor, atender um cliente ou ter o caminhão na posição certa. Para o IntelliSense, registre o modo e os níveis por mundo. Quando esses dados forem desconhecidos, mostre o requisito como informação.
