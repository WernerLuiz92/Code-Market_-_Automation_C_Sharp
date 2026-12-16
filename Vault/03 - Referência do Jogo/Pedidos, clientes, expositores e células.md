# Pedidos, clientes, expositores e células

[[API do Code Market]] · [[Movimentos e mapa]] · [[Produtos]]

Os registros vêm de `JavaMarket.Scripting` em `JavaMarket.dll`. A coluna C# adapta os tipos e a grafia. **Uso** indica uma chamada encontrada em `Game/C#/main.cs`. **Derivada** indica a grafia reconstruída a partir do adaptador. Veja [[API CSharp detalhada|API CSharp]] e [[Cartas da API|Desbloqueios da API]]. Os retornos e comportamentos vêm do cadastro comum.

## Order

Fonte local em `OrderCommands`. Use `order` como exemplo de variável.

| Cadastro | Assinatura C# | Evidência C# | Comportamento |
|---|---|---|---|
| `getProducts` | `List<Product> GetProducts()` | Derivada | Produtos distintos na ordem em que o cliente os pediu. |
| `getCount` | `int GetCount(Product product)` | Uso | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `getRemaining` | `int GetRemaining(Product product)` | Uso | Quantidade desse produto que ainda falta embalar. |
| `getTotal` | `int GetTotal()` | Derivada | Total de unidades do pedido. |
| `isDone` | `bool IsDone()` | Derivada | Indica se tudo foi embalado. O cliente então paga e sai. |
| `remove` | `bool Remove(Product product)` | Uso | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna false se nada mudou. |
| `removeRemaining` | `bool RemoveRemaining()` | Derivada | Cancela tudo que falta embalar. Retorna false se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

Fonte local em `CustomerCommands`. Use `customer` como exemplo de variável.

| Cadastro | Assinatura C# | Evidência C# | Comportamento |
|---|---|---|---|
| `isAdult` | `bool IsAdult()` | Uso | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `getPatience` | `int GetPatience()` | Derivada | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

Fonte local em `ShelfCommands`. Use `shelf` como exemplo de variável.

| Cadastro | Assinatura C# | Evidência C# | Comportamento |
|---|---|---|---|
| `getProduct` | `Product GetProduct()` | Derivada | Produto aceito pelo expositor. |
| `getCount` | `int GetCount()` | Derivada | Estoque atual. Consultar longe do expositor causa erro. Para consulta remota, veja store.GetStock. |
| `getCapacity` | `int GetCapacity()` | Derivada | Capacidade máxima do expositor. |
| `isFull` | `bool IsFull()` | Derivada | Indica se está cheio. Exige ficar diante dele. |
| `isEmpty` | `bool IsEmpty()` | Uso | Indica se está vazio. Exige ficar diante dele. |

## Cell

Fonte local em `CellCommands`. Use `cell` como exemplo de variável.

| Cadastro | Assinatura C# | Evidência C# | Comportamento |
|---|---|---|---|
| `getX` | `int GetX()` | Derivada | Coordenada horizontal da célula. |
| `getY` | `int GetY()` | Derivada | Coordenada vertical da célula. |
| `equals` | `bool Equals(object other)` | Derivada | Compara coordenadas. A página C# orienta usar `Equals` para comparar células obtidas separadamente. Veja [[Guia das linguagens\|Linguagens do jogo]]. |
