# Constantes da API

[[API do Code Market]] · [[Guia das linguagens|Linguagens do jogo]] · [[Produtos]]

No cadastro comum há 82 valores. Escolha o grupo pelo tipo do parâmetro. Para `robot.pick` use `Product`. Para `store.find` use `Entity`. Em Go, a constante aparece sem o nome do tipo.

As grafias abaixo foram derivadas de `GameScripting.Enums`, `MakeEntityName`, `ProductName` e dos conversores de cada adaptador. A lista de entidades inclui `BAG`, adicionada depois de percorrer `StoreObjectType`. As sentinelas de ausência ficam fora das sugestões de argumentos.

**Nomes compostos.** `ProductName` converte o identificador inteiro em maiúsculas. A transformação de volta para PascalCase usa os sublinhados como separadores. Por isso `IceCream` gera `ICECREAM` e depois `Icecream`. O mesmo ocorre com `EasterCake`. Essas duas grafias precisam de conferência no editor do jogo. `Entity` passa por outra regra e preserva os limites das palavras.

## Direction

| Java, Python e JavaScript | C# | C++ e Rust | PHP | Go |
|---|---|---|---|---|
| `Direction.UP` | `Direction.Up` | `Direction::Up` | `Direction::UP` | `Up` |
| `Direction.DOWN` | `Direction.Down` | `Direction::Down` | `Direction::DOWN` | `Down` |
| `Direction.LEFT` | `Direction.Left` | `Direction::Left` | `Direction::LEFT` | `Left` |
| `Direction.RIGHT` | `Direction.Right` | `Direction::Right` | `Direction::RIGHT` | `Right` |

## Entity

| Java, Python e JavaScript | C# | C++ e Rust | PHP | Go |
|---|---|---|---|---|
| `Entity.BREAD_SHELF` | `Entity.BreadShelf` | `Entity::BreadShelf` | `Entity::BREAD_SHELF` | `BreadShelf` |
| `Entity.REGISTER` | `Entity.Register` | `Entity::Register` | `Entity::REGISTER` | `Register` |
| `Entity.FRIDGE` | `Entity.Fridge` | `Entity::Fridge` | `Entity::FRIDGE` | `Fridge` |
| `Entity.PUMPKIN_TABLE` | `Entity.PumpkinTable` | `Entity::PumpkinTable` | `Entity::PUMPKIN_TABLE` | `PumpkinTable` |
| `Entity.PLANT` | `Entity.Plant` | `Entity::Plant` | `Entity::PLANT` | `Plant` |
| `Entity.BOXES` | `Entity.Boxes` | `Entity::Boxes` | `Entity::BOXES` | `Boxes` |
| `Entity.FLOWER` | `Entity.Flower` | `Entity::Flower` | `Entity::FLOWER` | `Flower` |
| `Entity.TOMATO_TABLE` | `Entity.TomatoTable` | `Entity::TomatoTable` | `Entity::TOMATO_TABLE` | `TomatoTable` |
| `Entity.BEER_FRIDGE` | `Entity.BeerFridge` | `Entity::BeerFridge` | `Entity::BEER_FRIDGE` | `BeerFridge` |
| `Entity.CIGARETTE_STAND` | `Entity.CigaretteStand` | `Entity::CigaretteStand` | `Entity::CIGARETTE_STAND` | `CigaretteStand` |
| `Entity.WINE_STAND` | `Entity.WineStand` | `Entity::WineStand` | `Entity::WINE_STAND` | `WineStand` |
| `Entity.MILK_STAND` | `Entity.MilkStand` | `Entity::MilkStand` | `Entity::MILK_STAND` | `MilkStand` |
| `Entity.TULIP_COUNTER` | `Entity.TulipCounter` | `Entity::TulipCounter` | `Entity::TULIP_COUNTER` | `TulipCounter` |
| `Entity.HONEY_STALL` | `Entity.HoneyStall` | `Entity::HoneyStall` | `Entity::HONEY_STALL` | `HoneyStall` |
| `Entity.WATERMELON_TABLE` | `Entity.WatermelonTable` | `Entity::WatermelonTable` | `Entity::WATERMELON_TABLE` | `WatermelonTable` |
| `Entity.TANGERINE_TABLE` | `Entity.TangerineTable` | `Entity::TangerineTable` | `Entity::TANGERINE_TABLE` | `TangerineTable` |
| `Entity.STRAWBERRY_STAND` | `Entity.StrawberryStand` | `Entity::StrawberryStand` | `Entity::STRAWBERRY_STAND` | `StrawberryStand` |
| `Entity.EASTER_TABLE` | `Entity.EasterTable` | `Entity::EasterTable` | `Entity::EASTER_TABLE` | `EasterTable` |
| `Entity.FIREWORKS_STAND` | `Entity.FireworksStand` | `Entity::FireworksStand` | `Entity::FIREWORKS_STAND` | `FireworksStand` |
| `Entity.TREE_STAND` | `Entity.TreeStand` | `Entity::TreeStand` | `Entity::TREE_STAND` | `TreeStand` |
| `Entity.SIGN_BOARD` | `Entity.SignBoard` | `Entity::SignBoard` | `Entity::SIGN_BOARD` | `SignBoard` |
| `Entity.PALM_TREE` | `Entity.PalmTree` | `Entity::PalmTree` | `Entity::PALM_TREE` | `PalmTree` |
| `Entity.FAN_PALM` | `Entity.FanPalm` | `Entity::FanPalm` | `Entity::FAN_PALM` | `FanPalm` |
| `Entity.MONSTERA` | `Entity.Monstera` | `Entity::Monstera` | `Entity::MONSTERA` | `Monstera` |
| `Entity.DRACAENA` | `Entity.Dracaena` | `Entity::Dracaena` | `Entity::DRACAENA` | `Dracaena` |
| `Entity.MEAT_FRIDGE` | `Entity.MeatFridge` | `Entity::MeatFridge` | `Entity::MEAT_FRIDGE` | `MeatFridge` |
| `Entity.TRUFFLE_FRIDGE` | `Entity.TruffleFridge` | `Entity::TruffleFridge` | `Entity::TRUFFLE_FRIDGE` | `TruffleFridge` |
| `Entity.CAVIAR_FRIDGE` | `Entity.CaviarFridge` | `Entity::CaviarFridge` | `Entity::CAVIAR_FRIDGE` | `CaviarFridge` |
| `Entity.LOBSTER_FRIDGE` | `Entity.LobsterFridge` | `Entity::LobsterFridge` | `Entity::LOBSTER_FRIDGE` | `LobsterFridge` |
| `Entity.VENDING_MACHINE` | `Entity.VendingMachine` | `Entity::VendingMachine` | `Entity::VENDING_MACHINE` | `VendingMachine` |
| `Entity.POPCORN_MACHINE` | `Entity.PopcornMachine` | `Entity::PopcornMachine` | `Entity::POPCORN_MACHINE` | `PopcornMachine` |
| `Entity.COFFEE_MACHINE` | `Entity.CoffeeMachine` | `Entity::CoffeeMachine` | `Entity::COFFEE_MACHINE` | `CoffeeMachine` |
| `Entity.CHRISTMAS_TREE` | `Entity.ChristmasTree` | `Entity::ChristmasTree` | `Entity::CHRISTMAS_TREE` | `ChristmasTree` |
| `Entity.ICE_CREAM_COUNTER` | `Entity.IceCreamCounter` | `Entity::IceCreamCounter` | `Entity::ICE_CREAM_COUNTER` | `IceCreamCounter` |
| `Entity.JAM_TABLE` | `Entity.JamTable` | `Entity::JamTable` | `Entity::JAM_TABLE` | `JamTable` |
| `Entity.FERTILIZER_TABLE` | `Entity.FertilizerTable` | `Entity::FertilizerTable` | `Entity::FERTILIZER_TABLE` | `FertilizerTable` |
| `Entity.MASK_STAND` | `Entity.MaskStand` | `Entity::MaskStand` | `Entity::MASK_STAND` | `MaskStand` |
| `Entity.WHISKY_CABINET` | `Entity.WhiskyCabinet` | `Entity::WhiskyCabinet` | `Entity::WHISKY_CABINET` | `WhiskyCabinet` |
| `Entity.COGNAC_CABINET` | `Entity.CognacCabinet` | `Entity::CognacCabinet` | `Entity::COGNAC_CABINET` | `CognacCabinet` |
| `Entity.AQUARIUM` | `Entity.Aquarium` | `Entity::Aquarium` | `Entity::AQUARIUM` | `Aquarium` |
| `Entity.WATER_COOLER` | `Entity.WaterCooler` | `Entity::WaterCooler` | `Entity::WATER_COOLER` | `WaterCooler` |
| `Entity.BALLOONS` | `Entity.Balloons` | `Entity::Balloons` | `Entity::BALLOONS` | `Balloons` |
| `Entity.FORTUNE_WHEEL` | `Entity.FortuneWheel` | `Entity::FortuneWheel` | `Entity::FORTUNE_WHEEL` | `FortuneWheel` |
| `Entity.DAISIES` | `Entity.Daisies` | `Entity::Daisies` | `Entity::DAISIES` | `Daisies` |
| `Entity.BAG` | `Entity.Bag` | `Entity::Bag` | `Entity::BAG` | `Bag` |

## Product

| Java, Python e JavaScript | C# | C++ e Rust | PHP | Go |
|---|---|---|---|---|
| `Product.TOMATO` | `Product.Tomato` | `Product::Tomato` | `Product::TOMATO` | `Tomato` |
| `Product.PUMPKIN` | `Product.Pumpkin` | `Product::Pumpkin` | `Product::PUMPKIN` | `Pumpkin` |
| `Product.BREAD` | `Product.Bread` | `Product::Bread` | `Product::BREAD` | `Bread` |
| `Product.SODA` | `Product.Soda` | `Product::Soda` | `Product::SODA` | `Soda` |
| `Product.BEER` | `Product.Beer` | `Product::Beer` | `Product::BEER` | `Beer` |
| `Product.CIGARETTES` | `Product.Cigarettes` | `Product::Cigarettes` | `Product::CIGARETTES` | `Cigarettes` |
| `Product.WINE` | `Product.Wine` | `Product::Wine` | `Product::WINE` | `Wine` |
| `Product.MILK` | `Product.Milk` | `Product::Milk` | `Product::MILK` | `Milk` |
| `Product.TULIPS` | `Product.Tulips` | `Product::Tulips` | `Product::TULIPS` | `Tulips` |
| `Product.HONEY` | `Product.Honey` | `Product::Honey` | `Product::HONEY` | `Honey` |
| `Product.WATERMELON` | `Product.Watermelon` | `Product::Watermelon` | `Product::WATERMELON` | `Watermelon` |
| `Product.TANGERINE` | `Product.Tangerine` | `Product::Tangerine` | `Product::TANGERINE` | `Tangerine` |
| `Product.STRAWBERRY` | `Product.Strawberry` | `Product::Strawberry` | `Product::STRAWBERRY` | `Strawberry` |
| `Product.EASTERCAKE` | `Product.Eastercake` | `Product::Eastercake` | `Product::EASTERCAKE` | `Eastercake` |
| `Product.FIREWORKS` | `Product.Fireworks` | `Product::Fireworks` | `Product::FIREWORKS` | `Fireworks` |
| `Product.TREE` | `Product.Tree` | `Product::Tree` | `Product::TREE` | `Tree` |
| `Product.STEAK` | `Product.Steak` | `Product::Steak` | `Product::STEAK` | `Steak` |
| `Product.TRUFFLE` | `Product.Truffle` | `Product::Truffle` | `Product::TRUFFLE` | `Truffle` |
| `Product.CAVIAR` | `Product.Caviar` | `Product::Caviar` | `Product::CAVIAR` | `Caviar` |
| `Product.LOBSTER` | `Product.Lobster` | `Product::Lobster` | `Product::LOBSTER` | `Lobster` |
| `Product.CHOCOLATE` | `Product.Chocolate` | `Product::Chocolate` | `Product::CHOCOLATE` | `Chocolate` |
| `Product.POPCORN` | `Product.Popcorn` | `Product::Popcorn` | `Product::POPCORN` | `Popcorn` |
| `Product.COFFEE` | `Product.Coffee` | `Product::Coffee` | `Product::COFFEE` | `Coffee` |
| `Product.ICECREAM` | `Product.Icecream` | `Product::Icecream` | `Product::ICECREAM` | `Icecream` |
| `Product.JAM` | `Product.Jam` | `Product::Jam` | `Product::JAM` | `Jam` |
| `Product.FERTILIZER` | `Product.Fertilizer` | `Product::Fertilizer` | `Product::FERTILIZER` | `Fertilizer` |
| `Product.MASK` | `Product.Mask` | `Product::Mask` | `Product::MASK` | `Mask` |
| `Product.WHISKY` | `Product.Whisky` | `Product::Whisky` | `Product::WHISKY` | `Whisky` |
| `Product.COGNAC` | `Product.Cognac` | `Product::Cognac` | `Product::COGNAC` | `Cognac` |

## Season

| Java, Python e JavaScript | C# | C++ e Rust | PHP | Go |
|---|---|---|---|---|
| `Season.SUMMER` | `Season.Summer` | `Season::Summer` | `Season::SUMMER` | `Summer` |
| `Season.AUTUMN` | `Season.Autumn` | `Season::Autumn` | `Season::AUTUMN` | `Autumn` |
| `Season.WINTER` | `Season.Winter` | `Season::Winter` | `Season::WINTER` | `Winter` |
| `Season.SPRING` | `Season.Spring` | `Season::Spring` | `Season::SPRING` | `Spring` |
