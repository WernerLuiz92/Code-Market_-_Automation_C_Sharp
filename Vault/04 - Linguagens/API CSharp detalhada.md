---
tipo: referencia-api
linguagem: "C#"
metodos: 81
origem: DLL
validacao: Pendente
build: Desconhecida
jira: "https://wgottschaltprojects.atlassian.net/browse/CODE-6"
cssclasses: [table-max, cm-api]
---
# API do Code Market em C#

[[Guia das linguagens|Linguagens do jogo]] · [[Constantes|Constantes da API]] · [[Cartas da API|Desbloqueios da API]]

O adaptador converte nomes para PascalCase. A assinatura de referência usa `Order` mesmo quando a descrição admite `null`. Já os enums opcionais recebem `?`. Compare coordenadas com `a.Equals(b)`. A página C# diz que duas consultas podem criar objetos distintos para a mesma célula. A lista usa `Count`, `[0]` e `Add(Product.Tomato)`. Veja também `Game/C#/main.cs`.

## Como ler as tabelas

As 81 assinaturas foram reconstruídas a partir dos registros e conversores locais em 16/12/2026. Build desconhecida. As chamadas ilustram a sintaxe e usam variáveis de exemplo. Só `robot` e `store` são globais da loja e do robô. As regras de jogo vêm do cadastro comum. Falta conferir a exibição na tela.

A coluna de acesso mostra a carta padrão ou o filtro de produto. O traço indica que a consulta não encontrou condição específica. ¹ Indisponível em Endless. ² Em Endless usa `code.api.register`. ³ Admite uma carta antiga. Veja [[Cartas da API|Desbloqueios da API]].

[[#Robot]] · [[#Store]] · [[#Order]] · [[#Customer]] · [[#Shelf]] · [[#Cell]] · [[#Product]]

## Robot

[[Métodos do robô]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `bool Move(Direction direction)` | `robot.Move(direction)` | — | Tenta avançar uma célula. Retorna false com o caminho bloqueado. |
| `void Turn(Direction direction)` | `robot.Turn(direction)` | — | Vira na direção indicada sem mudar de célula. |
| `int GetX()` | `robot.GetX()` | code.api.position | Coluna atual. |
| `int GetY()` | `robot.GetY()` | code.api.position | Linha atual. |
| `Direction GetFacing()` | `robot.GetFacing()` | code.api.position | Direção para a qual o robô olha. |
| `int GetNumber()` | `robot.GetNumber()` | code.api.position | Identificador do robô que executa o script, começando em 1. |
| `bool CanMove(Direction direction)` | `robot.CanMove(direction)` | code.api.sight | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô. |
| `Entity? Look(Direction direction)` | `robot.Look(direction)` | code.api.sight | Consulta a célula vizinha nessa direção. Retorna `null` se não houver entidade. |
| `bool IsFacing(Entity entity)` | `robot.IsFacing(entity)` | code.api.sight | Verifica se a entidade está imediatamente à frente. |
| `bool Pick(Product product)` | `robot.Pick(product)` | — | Pega uma unidade no expositor ou caminhão. Retorna false se faltar o produto ou espaço nas mãos. |
| `int GetLoad()` | `robot.GetLoad()` | — | Número de unidades nas mãos. |
| `int GetCapacity()` | `robot.GetCapacity()` | — | Limite de carga, ampliável por melhorias. |
| `bool Has(Product product)` | `robot.Has(product)` | — | Verifica se carrega pelo menos uma unidade. |
| `List<Product> GetCarried()` | `robot.GetCarried()` | — | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga. |
| `List<Product> GetList()` | `robot.GetList()` | — | Lista editável do robô. As alterações persistem entre execuções e são salvas com a partida. |
| `bool IsAtPickup()` | `robot.IsAtPickup()` | code.api.sight | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `Shelf GetShelf()` | `robot.GetShelf()` | code.api.shelves ¹ | Expositor à frente ou `null` quando não há um. |
| `bool PutOnShelf(Product product)` | `robot.PutOnShelf(product)` | — | Repõe uma unidade. Retorna false sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro. |
| `bool IsAtTruck()` | `robot.IsAtTruck()` | code.api.truck ¹ | Confirma posição diante do portão e caminhão aberto para coleta. |
| `List<Product> GetDelivery()` | `robot.GetDelivery()` | code.api.truck ¹ | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta. |
| `bool IsAtRegister()` | `robot.IsAtRegister()` | code.api.register | Verifica posição e orientação diante da tela do caixa. |
| `Customer GetCustomer()` | `robot.GetCustomer()` | code.api.register | Cliente aguardando ou `null` fora da tela do caixa ou sem cliente. |
| `Order TakeOrder()` | `robot.TakeOrder()` | — | Aceita o pedido. Retorna `null` se o robô não está junto à tela do caixa ou ninguém aguarda. |
| `bool IsAtBag()` | `robot.IsAtBag()` | code.api.register | Verifica posição e orientação diante da sacola. |
| `bool PutInBag(Product product)` | `robot.PutInBag(product)` | — | Embala uma unidade. Retorna false fora da posição, sem o item em mãos ou se o pedido não precisa dele. |

## Store

[[Métodos da loja]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `int GetWidth()` | `store.GetWidth()` | code.api.map | Largura em células. |
| `int GetHeight()` | `store.GetHeight()` | code.api.map | Profundidade em células. |
| `bool IsFree(int x, int y)` | `store.IsFree(x, y)` | code.api.search | Indica se a célula existe e está livre. |
| `Entity? GetEntity(int x, int y)` | `store.GetEntity(x, y)` | code.api.map | Entidade na célula ou `null` se vazia ou fora do mapa. |
| `Cell GetCashierCell(int x, int y)` | `store.GetCashierCell(x, y)` | code.api.map | Posição atrás da tela. Retorna `null` se não for caixa ou a posição estiver obstruída. |
| `Cell GetPackerCell(int x, int y)` | `store.GetPackerCell(x, y)` | code.api.map | Posição atrás da sacola. Retorna `null` se não for caixa ou a posição estiver obstruída. |
| `Direction? GetRegisterSide(int x, int y)` | `store.GetRegisterSide(x, y)` | code.api.map | Direção para atender e embalar. Retorna `null` se não for caixa. |
| `int GetRegisterNumber(int x, int y)` | `store.GetRegisterNumber(x, y)` | code.api.map | Ao instalar o caixa, recebe o menor número livre de 1 a 5. O número acompanha o caixa quando ele muda de lugar. Zero se não for caixa. |
| `int GetStock(int x, int y)` | `store.GetStock(x, y)` | code.api.search ³ | Consulta remota do estoque. Zero sem mercadoria ou fora do mapa. |
| `Cell Find(Entity entity)` | `store.Find(entity)` | code.api.search | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna `null` se ausente. |
| `List<Cell> FindAll(Entity entity)` | `store.FindAll(entity)` | code.api.search | Percorre as linhas em ordem crescente de y, da esquerda para a direita e inclui todas as células, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `List<Direction> GetPickupDirections(int x, int y, Product product)` | `store.GetPickupDirections(x, y, product)` | code.api.search | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `int GetHour()` | `store.GetHour()` | code.api.clock | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `int GetMinute()` | `store.GetMinute()` | code.api.clock | Minuto de 0 a 59. |
| `int GetDay()` | `store.GetDay()` | code.api.clock | Dia da partida, a partir de 1. |
| `Season GetSeason()` | `store.GetSeason()` | code.api.season | Estação atual. Cada estação dura 10 dias. |
| `Customer GetWaitingCustomer()` | `store.GetWaitingCustomer()` | store.patience | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna `null` se ninguém aguarda. |
| `int GetMoney()` | `store.GetMoney()` | code.api.truck ² | Saldo da loja. |
| `int GetBuyPrice(Product product)` | `store.GetBuyPrice(product)` | code.api.truck ¹ | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `int GetTruckCapacity()` | `store.GetTruckCapacity()` | code.api.truck ¹ | Máximo de unidades por entrega. |
| `bool CallDelivery(List<Product> goods)` | `store.CallDelivery(goods)` | — ¹ | Solicita uma unidade por entrada e debita imediatamente. Retorna false com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. Cada unidade fora da estação gera multa de $10 e fica fora da entrega. |
| `int GetRemaining(Product product)` | `store.GetRemaining(product)` | — ¹ | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `bool IsTruckHere()` | `store.IsTruckHere()` | code.api.truck ¹ | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `bool IsTruckAway()` | `store.IsTruckAway()` | code.api.truck ¹ | Indica se o caminhão está disponível para outra entrega. |
| `int GetGarageX()` | `store.GetGarageX()` | code.api.truck ¹ | Coluna de coleta na garagem. Se uma das duas células junto à porta estiver obstruída, indica a outra. |
| `int GetGarageY()` | `store.GetGarageY()` | code.api.truck ¹ | Linha da mesma posição de acesso. |
| `Direction GetGarageSide()` | `store.GetGarageSide()` | code.api.truck ¹ | Direção para olhar para o portão. |
| `bool SendTruckAway()` | `store.SendTruckAway()` | — ¹ | Dispensa o caminhão e reembolsa a carga restante. O caminhão vazio sai sozinho. Retorna false se ele não estiver na garagem. |

## Order

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `List<Product> GetProducts()` | `order.GetProducts()` | — | Produtos distintos na ordem em que o cliente os pediu. |
| `int GetCount(Product product)` | `order.GetCount(product)` | — | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `int GetRemaining(Product product)` | `order.GetRemaining(product)` | — | Quantidade desse produto que ainda falta embalar. |
| `int GetTotal()` | `order.GetTotal()` | — | Total de unidades do pedido. |
| `bool IsDone()` | `order.IsDone()` | — | Indica se tudo foi embalado. O cliente então paga e sai. |
| `bool Remove(Product product)` | `order.Remove(product)` | — | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna false se nada mudou. |
| `bool RemoveRemaining()` | `order.RemoveRemaining()` | — | Cancela tudo que falta embalar. Retorna false se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `bool IsAdult()` | `customer.IsAdult()` | code.api.register | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `int GetPatience()` | `customer.GetPatience()` | store.patience | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `Product GetProduct()` | `shelf.GetProduct()` | code.api.shelves ¹ | Produto aceito pelo expositor. |
| `int GetCount()` | `shelf.GetCount()` | code.api.shelves ¹ | Estoque atual. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `int GetCapacity()` | `shelf.GetCapacity()` | code.api.shelves ¹ | Capacidade máxima do expositor. |
| `bool IsFull()` | `shelf.IsFull()` | code.api.shelves ¹ | Indica se está cheio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `bool IsEmpty()` | `shelf.IsEmpty()` | code.api.shelves ¹ | Indica se está vazio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |

## Cell

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `int GetX()` | `cell.GetX()` | code.api.map | Coordenada horizontal da célula. |
| `int GetY()` | `cell.GetY()` | code.api.map | Coordenada vertical da célula. |
| `bool Equals(object other)` | `cell.Equals(other)` | code.api.map | Compara as coordenadas de duas células. |

## Product

[[Produtos]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `bool IsAlcohol()` | `product.IsAlcohol()` | AdultGoods | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `bool IsAdultsOnly()` | `product.IsAdultsOnly()` | AdultGoods | Bebidas alcoólicas e cigarros. |
| `bool IsPremium()` | `product.IsPremium()` | IsPremium | Bife e trufa. |
| `bool IsVending()` | `product.IsVending()` | IsVending | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `bool IsInfinite()` | `product.IsInfinite()` | IsInfinite | Café dispensa reposição. |
| `bool IsElite()` | `product.IsElite()` | IsElite | Caviar e lagosta. |
| `int GetPrice()` | `product.GetPrice()` | — | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `string GetName()` | `product.GetName()` | — | Nome no idioma do jogo. |
| `Entity GetRack()` | `product.GetRack()` | — | Tipo de expositor desse produto. |
| `Season? GetSeason()` | `product.GetSeason()` | Seasons | Estação exigida ou `null` para produtos disponíveis o ano todo. |
| `bool IsInSeason()` | `product.IsInSeason()` | Seasons | Indica se a entrega pode trazer o produto agora. Fora da estação, a loja paga $10 por unidade e o caminhão não traz o item. |

## Origem

CsGame.TypeOf, CodeText.Signature e CSharpLanguagePages.AddGame. Consulte [[Fontes do jogo|Referência do jogo]] para identificar os arquivos e [[API do Code Market]] para os critérios de interpretação.
