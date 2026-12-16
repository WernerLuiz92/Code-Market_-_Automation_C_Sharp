# Produtos

[[API do Code Market]] · [[Métodos da loja]] · [[Métodos do robô]]

## Catálogo local

Os 29 identificadores vêm de `JavaMarket.World.Product`. O preço-base, o expositor e a estação vêm de `ProductCatalog.Info`. Os nomes em português são traduções de apoio. Os identificadores de expositor são internos. Consulte [[Constantes|Constantes da API]] para a grafia de cada linguagem. A coluna de identificadores usa os nomes internos de `Product`. Em C#, a conversão indica `Product.Icecream` e `Product.Eastercake`, ainda a conferir no jogo.

| Produto | Identificador | Preço-base | Expositor interno | Disponibilidade |
|---|---|---:|---|---|
| Tomate | `Product.Tomato` | $6 | `TomatoTable` | Ano todo |
| Abóbora | `Product.Pumpkin` | $9 | `PumpkinTable` | Ano todo |
| Pão | `Product.Bread` | $13 | `BreadShelf` | Ano todo |
| Refrigerante | `Product.Soda` | $15 | `Fridge` | Ano todo |
| Leite | `Product.Milk` | $17 | `MilkStand` | Ano todo |
| Cerveja | `Product.Beer` | $25 | `BeerFridge` | Ano todo |
| Cigarros | `Product.Cigarettes` | $30 | `CigaretteStand` | Ano todo |
| Vinho | `Product.Wine` | $85 | `WineStand` | Ano todo |
| Uísque | `Product.Whisky` | $150 | `WhiskyCabinet` | Ano todo |
| Conhaque | `Product.Cognac` | $220 | `CognacCabinet` | Ano todo |
| Bife | `Product.Steak` | $100 | `MeatFridge` | Ano todo |
| Trufa | `Product.Truffle` | $125 | `TruffleFridge` | Ano todo |
| Caviar | `Product.Caviar` | $180 | `CaviarFridge` | Ano todo |
| Lagosta | `Product.Lobster` | $260 | `LobsterFridge` | Ano todo |
| Chocolate | `Product.Chocolate` | $10 | `VendingMachine` | Ano todo |
| Pipoca | `Product.Popcorn` | $20 | `PopcornMachine` | Ano todo |
| Café | `Product.Coffee` | $30 | `CoffeeMachine` | Ano todo |
| Melancia | `Product.Watermelon` | $32 | `WatermelonTable` | Verão |
| Morango | `Product.Strawberry` | $75 | `StrawberryStand` | Verão |
| Sorvete | `Product.IceCream` | $65 | `IceCreamCounter` | Verão |
| Mel | `Product.Honey` | $45 | `HoneyStall` | Outono |
| Geleia | `Product.Jam` | $30 | `JamTable` | Outono |
| Máscara | `Product.Mask` | $40 | `MaskStand` | Outono |
| Tangerina | `Product.Tangerine` | $30 | `TangerineTable` | Inverno |
| Fogos | `Product.Fireworks` | $55 | `FireworksStand` | Inverno |
| Árvore | `Product.Tree` | $80 | `TreeStand` | Inverno |
| Tulipas | `Product.Tulips` | $80 | `TulipCounter` | Primavera |
| Bolo de Páscoa | `Product.EasterCake` | $50 | `EasterTable` | Primavera |
| Fertilizante | `Product.Fertilizer` | $35 | `FertilizerTable` | Primavera |

## Métodos de Product

O registro `GameScripting.ProductMethods` usa as formas abaixo. As assinaturas C# derivam de `CsGame.CreateHost`. Em C#, o produto é o receptor. Em C++, cada operação recebe um argumento explícito. Veja [[API Cpp]] e [[Cartas da API|Desbloqueios da API]].

| Cadastro | C# derivado | Resultado |
|---|---|---|
| `isAlcohol` | `bool IsAlcohol()` | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `isAdultsOnly` | `bool IsAdultsOnly()` | Bebidas alcoólicas e cigarros. |
| `isPremium` | `bool IsPremium()` | Bife e trufa. |
| `isElite` | `bool IsElite()` | Caviar e lagosta. |
| `isVending` | `bool IsVending()` | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `isInfinite` | `bool IsInfinite()` | Café dispensa reposição. |
| `getPrice` | `int GetPrice()` | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `getName` | `string GetName()` | Nome no idioma do jogo. |
| `getRack` | `Entity GetRack()` | Tipo de expositor desse produto. |
| `getSeason` | `Season? GetSeason()` | Estação exigida ou null para produtos disponíveis o ano todo. |
| `isInSeason` | `bool IsInSeason()` | Indica se a entrega pode trazer o produto agora. |

As estações internas são `Summer`, `Autumn`, `Winter` e `Spring`. Cada uma dura dez dias. Fora da estação, a entrega não traz o item e cobra $10 por unidade solicitada.

## Na gameplay

O script usa `Product.Tomato`, `Pumpkin`, `Bread`, `Soda`, `Milk`, `Beer`, `Cigarettes`, `Chocolate` e `Fertilizer`. A presença de chocolate no script merece revisão porque o cadastro descreve a venda por máquina.
