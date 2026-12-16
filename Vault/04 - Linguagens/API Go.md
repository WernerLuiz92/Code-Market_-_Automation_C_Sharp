---
tipo: referencia-api
linguagem: "Go"
metodos: 81
origem: DLL
validacao: Pendente
build: Desconhecida
jira: "https://wgottschaltprojects.atlassian.net/browse/CODE-11"
cssclasses: [table-max, cm-api]
---
# API do Code Market em Go

[[Guia das linguagens|Linguagens do jogo]] · [[Constantes|Constantes da API]] · [[Cartas da API|Desbloqueios da API]]

Os globais começam em minúscula e os métodos são exportados. Trate `nil` antes de acessar o resultado. A ajuda admite `==` entre ponteiros para a mesma célula. A lista persistente usa `Len()`, `Get(0)` e `Add(Tomato)`. Passe `list.Items()...` em `store.CallDelivery`. A carga comum usa `len(hands)`. Veja `Game/Go/main.go`.

## Como ler as tabelas

As 81 assinaturas foram reconstruídas a partir dos registros e conversores locais em 16/12/2026. Build desconhecida. As chamadas ilustram a sintaxe e usam variáveis de exemplo. Só `robot` e `store` são globais da loja e do robô. As regras de jogo vêm do cadastro comum. Falta conferir a exibição na tela.

A coluna de acesso mostra a carta padrão ou o filtro de produto. O traço indica que a consulta não encontrou condição específica. ¹ Indisponível em Endless. ² Em Endless usa `code.api.register`. ³ Admite uma carta antiga. Veja [[Cartas da API|Desbloqueios da API]].

[[#Robot]] · [[#Store]] · [[#Order]] · [[#Customer]] · [[#Shelf]] · [[#Cell]] · [[#Product]]

## Robot

[[Métodos do robô]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `func (r *Robot) Move(direction Direction) bool` | `robot.Move(direction)` | — | Tenta avançar uma célula. Retorna false com o caminho bloqueado. |
| `func (r *Robot) Turn(direction Direction)` | `robot.Turn(direction)` | — | Vira na direção indicada sem mudar de célula. |
| `func (r *Robot) GetX() int` | `robot.GetX()` | code.api.position | Coluna atual. |
| `func (r *Robot) GetY() int` | `robot.GetY()` | code.api.position | Linha atual. |
| `func (r *Robot) GetFacing() Direction` | `robot.GetFacing()` | code.api.position | Direção para a qual o robô olha. |
| `func (r *Robot) GetNumber() int` | `robot.GetNumber()` | code.api.position | Identificador do robô que executa o script, começando em 1. |
| `func (r *Robot) CanMove(direction Direction) bool` | `robot.CanMove(direction)` | code.api.sight | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô. |
| `func (r *Robot) Look(direction Direction) *Entity` | `robot.Look(direction)` | code.api.sight | Consulta a célula vizinha nessa direção. Retorna `nil` se não houver entidade. |
| `func (r *Robot) IsFacing(entity Entity) bool` | `robot.IsFacing(entity)` | code.api.sight | Verifica se a entidade está imediatamente à frente. |
| `func (r *Robot) Pick(product Product) bool` | `robot.Pick(product)` | — | Pega uma unidade no expositor ou caminhão. Retorna false se faltar o produto ou espaço nas mãos. |
| `func (r *Robot) GetLoad() int` | `robot.GetLoad()` | — | Número de unidades nas mãos. |
| `func (r *Robot) GetCapacity() int` | `robot.GetCapacity()` | — | Limite de carga, ampliável por melhorias. |
| `func (r *Robot) Has(product Product) bool` | `robot.Has(product)` | — | Verifica se carrega pelo menos uma unidade. |
| `func (r *Robot) GetCarried() []Product` | `robot.GetCarried()` | — | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga. |
| `func (r *Robot) GetList() *ProductList` | `robot.GetList()` | — | Lista editável do robô. As alterações persistem entre execuções e são salvas com a partida. |
| `func (r *Robot) IsAtPickup() bool` | `robot.IsAtPickup()` | code.api.sight | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `func (r *Robot) GetShelf() *Shelf` | `robot.GetShelf()` | code.api.shelves ¹ | Expositor à frente ou `nil` quando não há um. |
| `func (r *Robot) PutOnShelf(product Product) bool` | `robot.PutOnShelf(product)` | — | Repõe uma unidade. Retorna false sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro. |
| `func (r *Robot) IsAtTruck() bool` | `robot.IsAtTruck()` | code.api.truck ¹ | Confirma posição diante do portão e caminhão aberto para coleta. |
| `func (r *Robot) GetDelivery() []Product` | `robot.GetDelivery()` | code.api.truck ¹ | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta. |
| `func (r *Robot) IsAtRegister() bool` | `robot.IsAtRegister()` | code.api.register | Verifica posição e orientação diante da tela do caixa. |
| `func (r *Robot) GetCustomer() *Customer` | `robot.GetCustomer()` | code.api.register | Cliente aguardando ou `nil` fora da tela do caixa ou sem cliente. |
| `func (r *Robot) TakeOrder() *Order` | `robot.TakeOrder()` | — | Aceita o pedido. Retorna `nil` se o robô não está junto à tela do caixa ou ninguém aguarda. |
| `func (r *Robot) IsAtBag() bool` | `robot.IsAtBag()` | code.api.register | Verifica posição e orientação diante da sacola. |
| `func (r *Robot) PutInBag(product Product) bool` | `robot.PutInBag(product)` | — | Embala uma unidade. Retorna false fora da posição, sem o item em mãos ou se o pedido não precisa dele. |

## Store

[[Métodos da loja]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `func (s *Store) GetWidth() int` | `store.GetWidth()` | code.api.map | Largura em células. |
| `func (s *Store) GetHeight() int` | `store.GetHeight()` | code.api.map | Profundidade em células. |
| `func (s *Store) IsFree(x int, y int) bool` | `store.IsFree(x, y)` | code.api.search | Indica se a célula existe e está livre. |
| `func (s *Store) GetEntity(x int, y int) *Entity` | `store.GetEntity(x, y)` | code.api.map | Entidade na célula ou `nil` se vazia ou fora do mapa. |
| `func (s *Store) GetCashierCell(x int, y int) *Cell` | `store.GetCashierCell(x, y)` | code.api.map | Posição atrás da tela. Retorna `nil` se não for caixa ou a posição estiver obstruída. |
| `func (s *Store) GetPackerCell(x int, y int) *Cell` | `store.GetPackerCell(x, y)` | code.api.map | Posição atrás da sacola. Retorna `nil` se não for caixa ou a posição estiver obstruída. |
| `func (s *Store) GetRegisterSide(x int, y int) *Direction` | `store.GetRegisterSide(x, y)` | code.api.map | Direção para atender e embalar. Retorna `nil` se não for caixa. |
| `func (s *Store) GetRegisterNumber(x int, y int) int` | `store.GetRegisterNumber(x, y)` | code.api.map | Ao instalar o caixa, recebe o menor número livre de 1 a 5. O número acompanha o caixa quando ele muda de lugar. Zero se não for caixa. |
| `func (s *Store) GetStock(x int, y int) int` | `store.GetStock(x, y)` | code.api.search ³ | Consulta remota do estoque. Zero sem mercadoria ou fora do mapa. |
| `func (s *Store) Find(entity Entity) *Cell` | `store.Find(entity)` | code.api.search | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna `nil` se ausente. |
| `func (s *Store) FindAll(entity Entity) []*Cell` | `store.FindAll(entity)` | code.api.search | Percorre as linhas em ordem crescente de y, da esquerda para a direita e inclui todas as células, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `func (s *Store) GetPickupDirections(x int, y int, product Product) []Direction` | `store.GetPickupDirections(x, y, product)` | code.api.search | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `func (s *Store) GetHour() int` | `store.GetHour()` | code.api.clock | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `func (s *Store) GetMinute() int` | `store.GetMinute()` | code.api.clock | Minuto de 0 a 59. |
| `func (s *Store) GetDay() int` | `store.GetDay()` | code.api.clock | Dia da partida, a partir de 1. |
| `func (s *Store) GetSeason() Season` | `store.GetSeason()` | code.api.season | Estação atual. Cada estação dura 10 dias. |
| `func (s *Store) GetWaitingCustomer() *Customer` | `store.GetWaitingCustomer()` | store.patience | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna `nil` se ninguém aguarda. |
| `func (s *Store) GetMoney() int` | `store.GetMoney()` | code.api.truck ² | Saldo da loja. |
| `func (s *Store) GetBuyPrice(product Product) int` | `store.GetBuyPrice(product)` | code.api.truck ¹ | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `func (s *Store) GetTruckCapacity() int` | `store.GetTruckCapacity()` | code.api.truck ¹ | Máximo de unidades por entrega. |
| `func (s *Store) CallDelivery(goods ...Product) bool` | `store.CallDelivery(goods...)` | — ¹ | Solicita uma unidade por entrada e debita imediatamente. Retorna false com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. Cada unidade fora da estação gera multa de $10 e fica fora da entrega. |
| `func (s *Store) GetRemaining(product Product) int` | `store.GetRemaining(product)` | — ¹ | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `func (s *Store) IsTruckHere() bool` | `store.IsTruckHere()` | code.api.truck ¹ | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `func (s *Store) IsTruckAway() bool` | `store.IsTruckAway()` | code.api.truck ¹ | Indica se o caminhão está disponível para outra entrega. |
| `func (s *Store) GetGarageX() int` | `store.GetGarageX()` | code.api.truck ¹ | Coluna de coleta na garagem. Se uma das duas células junto à porta estiver obstruída, indica a outra. |
| `func (s *Store) GetGarageY() int` | `store.GetGarageY()` | code.api.truck ¹ | Linha da mesma posição de acesso. |
| `func (s *Store) GetGarageSide() Direction` | `store.GetGarageSide()` | code.api.truck ¹ | Direção para olhar para o portão. |
| `func (s *Store) SendTruckAway() bool` | `store.SendTruckAway()` | — ¹ | Dispensa o caminhão e reembolsa a carga restante. O caminhão vazio sai sozinho. Retorna false se ele não estiver na garagem. |

## Order

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `func (o *Order) GetProducts() []Product` | `order.GetProducts()` | — | Produtos distintos na ordem em que o cliente os pediu. |
| `func (o *Order) GetCount(product Product) int` | `order.GetCount(product)` | — | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `func (o *Order) GetRemaining(product Product) int` | `order.GetRemaining(product)` | — | Quantidade desse produto que ainda falta embalar. |
| `func (o *Order) GetTotal() int` | `order.GetTotal()` | — | Total de unidades do pedido. |
| `func (o *Order) IsDone() bool` | `order.IsDone()` | — | Indica se tudo foi embalado. O cliente então paga e sai. |
| `func (o *Order) Remove(product Product) bool` | `order.Remove(product)` | — | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna false se nada mudou. |
| `func (o *Order) RemoveRemaining() bool` | `order.RemoveRemaining()` | — | Cancela tudo que falta embalar. Retorna false se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `func (c *Customer) IsAdult() bool` | `customer.IsAdult()` | code.api.register | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `func (c *Customer) GetPatience() int` | `customer.GetPatience()` | store.patience | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `func (s *Shelf) GetProduct() Product` | `shelf.GetProduct()` | code.api.shelves ¹ | Produto aceito pelo expositor. |
| `func (s *Shelf) GetCount() int` | `shelf.GetCount()` | code.api.shelves ¹ | Estoque atual. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `func (s *Shelf) GetCapacity() int` | `shelf.GetCapacity()` | code.api.shelves ¹ | Capacidade máxima do expositor. |
| `func (s *Shelf) IsFull() bool` | `shelf.IsFull()` | code.api.shelves ¹ | Indica se está cheio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `func (s *Shelf) IsEmpty() bool` | `shelf.IsEmpty()` | code.api.shelves ¹ | Indica se está vazio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |

## Cell

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `func (c *Cell) GetX() int` | `cell.GetX()` | code.api.map | Coordenada horizontal da célula. |
| `func (c *Cell) GetY() int` | `cell.GetY()` | code.api.map | Coordenada vertical da célula. |
| `func (c *Cell) Equals(other *Cell) bool` | `cell.Equals(other)` | code.api.map | Compara as coordenadas de duas células. |

## Product

[[Produtos]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `func (p Product) IsAlcohol() bool` | `product.IsAlcohol()` | AdultGoods | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `func (p Product) IsAdultsOnly() bool` | `product.IsAdultsOnly()` | AdultGoods | Bebidas alcoólicas e cigarros. |
| `func (p Product) IsPremium() bool` | `product.IsPremium()` | IsPremium | Bife e trufa. |
| `func (p Product) IsVending() bool` | `product.IsVending()` | IsVending | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `func (p Product) IsInfinite() bool` | `product.IsInfinite()` | IsInfinite | Café dispensa reposição. |
| `func (p Product) IsElite() bool` | `product.IsElite()` | IsElite | Caviar e lagosta. |
| `func (p Product) GetPrice() int` | `product.GetPrice()` | — | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `func (p Product) GetName() string` | `product.GetName()` | — | Nome no idioma do jogo. |
| `func (p Product) GetRack() Entity` | `product.GetRack()` | — | Tipo de expositor desse produto. |
| `func (p Product) GetSeason() *Season` | `product.GetSeason()` | Seasons | Estação exigida ou `nil` para produtos disponíveis o ano todo. |
| `func (p Product) IsInSeason() bool` | `product.IsInSeason()` | Seasons | Indica se a entrega pode trazer o produto agora. Fora da estação, a loja paga $10 por unidade e o caminhão não traz o item. |

## Origem

GoGame.Signature, GoNames.Exported e GoLanguagePages.AddGame. Consulte [[Fontes do jogo|Referência do jogo]] para identificar os arquivos e [[API do Code Market]] para os critérios de interpretação.
