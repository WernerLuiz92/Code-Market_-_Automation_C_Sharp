---
tipo: referencia-api
linguagem: "JavaScript"
metodos: 81
origem: DLL
validacao: Pendente
build: Desconhecida
jira: "https://wgottschaltprojects.atlassian.net/browse/CODE-9"
cssclasses: [table-max, cm-api]
---
# API do Code Market em JavaScript

[[Guia das linguagens|Linguagens do jogo]] · [[Constantes|Constantes da API]] · [[Cartas da API|Desbloqueios da API]]

As assinaturas têm anotações no estilo TypeScript para consulta. Insira apenas a chamada no script JavaScript. A ajuda indica `a === b` para células. Use `list.length` e `list.push(Product.TOMATO)`. Um índice ausente devolve `undefined`, enquanto a API pode devolver `null`. Verifique o índice antes de usar `splice`.

## Como ler as tabelas

As 81 assinaturas foram reconstruídas a partir dos registros e conversores locais em 16/12/2026. Build desconhecida. As chamadas ilustram a sintaxe e usam variáveis de exemplo. Só `robot` e `store` são globais da loja e do robô. As regras de jogo vêm do cadastro comum. Falta conferir a exibição na tela.

A coluna de acesso mostra a carta padrão ou o filtro de produto. O traço indica que a consulta não encontrou condição específica. ¹ Indisponível em Endless. ² Em Endless usa `code.api.register`. ³ Admite uma carta antiga. Veja [[Cartas da API|Desbloqueios da API]].

[[#Robot]] · [[#Store]] · [[#Order]] · [[#Customer]] · [[#Shelf]] · [[#Cell]] · [[#Product]]

## Robot

[[Métodos do robô]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `move(direction: Direction): boolean` | `robot.move(direction)` | — | Tenta avançar uma célula. Retorna false com o caminho bloqueado. |
| `turn(direction: Direction): void` | `robot.turn(direction)` | — | Vira na direção indicada sem mudar de célula. |
| `getX(): number` | `robot.getX()` | code.api.position | Coluna atual. |
| `getY(): number` | `robot.getY()` | code.api.position | Linha atual. |
| `getFacing(): Direction` | `robot.getFacing()` | code.api.position | Direção para a qual o robô olha. |
| `getNumber(): number` | `robot.getNumber()` | code.api.position | Identificador do robô que executa o script, começando em 1. |
| `canMove(direction: Direction): boolean` | `robot.canMove(direction)` | code.api.sight | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô. |
| `look(direction: Direction): Entity \| null` | `robot.look(direction)` | code.api.sight | Consulta a célula vizinha nessa direção. Retorna `null` se não houver entidade. |
| `isFacing(entity: Entity): boolean` | `robot.isFacing(entity)` | code.api.sight | Verifica se a entidade está imediatamente à frente. |
| `pick(product: Product): boolean` | `robot.pick(product)` | — | Pega uma unidade no expositor ou caminhão. Retorna false se faltar o produto ou espaço nas mãos. |
| `getLoad(): number` | `robot.getLoad()` | — | Número de unidades nas mãos. |
| `getCapacity(): number` | `robot.getCapacity()` | — | Limite de carga, ampliável por melhorias. |
| `has(product: Product): boolean` | `robot.has(product)` | — | Verifica se carrega pelo menos uma unidade. |
| `getCarried(): Product[]` | `robot.getCarried()` | — | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga. |
| `getList(): Product[]` | `robot.getList()` | — | Lista editável do robô. As alterações persistem entre execuções e são salvas com a partida. |
| `isAtPickup(): boolean` | `robot.isAtPickup()` | code.api.sight | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `getShelf(): Shelf \| null` | `robot.getShelf()` | code.api.shelves ¹ | Expositor à frente ou `null` quando não há um. |
| `putOnShelf(product: Product): boolean` | `robot.putOnShelf(product)` | — | Repõe uma unidade. Retorna false sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro. |
| `isAtTruck(): boolean` | `robot.isAtTruck()` | code.api.truck ¹ | Confirma posição diante do portão e caminhão aberto para coleta. |
| `getDelivery(): Product[]` | `robot.getDelivery()` | code.api.truck ¹ | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta. |
| `isAtRegister(): boolean` | `robot.isAtRegister()` | code.api.register | Verifica posição e orientação diante da tela do caixa. |
| `getCustomer(): Customer \| null` | `robot.getCustomer()` | code.api.register | Cliente aguardando ou `null` fora da tela do caixa ou sem cliente. |
| `takeOrder(): Order \| null` | `robot.takeOrder()` | — | Aceita o pedido. Retorna `null` se o robô não está junto à tela do caixa ou ninguém aguarda. |
| `isAtBag(): boolean` | `robot.isAtBag()` | code.api.register | Verifica posição e orientação diante da sacola. |
| `putInBag(product: Product): boolean` | `robot.putInBag(product)` | — | Embala uma unidade. Retorna false fora da posição, sem o item em mãos ou se o pedido não precisa dele. |

## Store

[[Métodos da loja]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `getWidth(): number` | `store.getWidth()` | code.api.map | Largura em células. |
| `getHeight(): number` | `store.getHeight()` | code.api.map | Profundidade em células. |
| `isFree(x: number, y: number): boolean` | `store.isFree(x, y)` | code.api.search | Indica se a célula existe e está livre. |
| `getEntity(x: number, y: number): Entity \| null` | `store.getEntity(x, y)` | code.api.map | Entidade na célula ou `null` se vazia ou fora do mapa. |
| `getCashierCell(x: number, y: number): Cell \| null` | `store.getCashierCell(x, y)` | code.api.map | Posição atrás da tela. Retorna `null` se não for caixa ou a posição estiver obstruída. |
| `getPackerCell(x: number, y: number): Cell \| null` | `store.getPackerCell(x, y)` | code.api.map | Posição atrás da sacola. Retorna `null` se não for caixa ou a posição estiver obstruída. |
| `getRegisterSide(x: number, y: number): Direction \| null` | `store.getRegisterSide(x, y)` | code.api.map | Direção para atender e embalar. Retorna `null` se não for caixa. |
| `getRegisterNumber(x: number, y: number): number` | `store.getRegisterNumber(x, y)` | code.api.map | Ao instalar o caixa, recebe o menor número livre de 1 a 5. O número acompanha o caixa quando ele muda de lugar. Zero se não for caixa. |
| `getStock(x: number, y: number): number` | `store.getStock(x, y)` | code.api.search ³ | Consulta remota do estoque. Zero sem mercadoria ou fora do mapa. |
| `find(entity: Entity): Cell \| null` | `store.find(entity)` | code.api.search | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna `null` se ausente. |
| `findAll(entity: Entity): Cell[]` | `store.findAll(entity)` | code.api.search | Percorre as linhas em ordem crescente de y, da esquerda para a direita e inclui todas as células, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `getPickupDirections(x: number, y: number, product: Product): Direction[]` | `store.getPickupDirections(x, y, product)` | code.api.search | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `getHour(): number` | `store.getHour()` | code.api.clock | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `getMinute(): number` | `store.getMinute()` | code.api.clock | Minuto de 0 a 59. |
| `getDay(): number` | `store.getDay()` | code.api.clock | Dia da partida, a partir de 1. |
| `getSeason(): Season` | `store.getSeason()` | code.api.season | Estação atual. Cada estação dura 10 dias. |
| `getWaitingCustomer(): Customer \| null` | `store.getWaitingCustomer()` | store.patience | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna `null` se ninguém aguarda. |
| `getMoney(): number` | `store.getMoney()` | code.api.truck ² | Saldo da loja. |
| `getBuyPrice(product: Product): number` | `store.getBuyPrice(product)` | code.api.truck ¹ | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `getTruckCapacity(): number` | `store.getTruckCapacity()` | code.api.truck ¹ | Máximo de unidades por entrega. |
| `callDelivery(goods: Product[]): boolean` | `store.callDelivery(goods)` | — ¹ | Solicita uma unidade por entrada e debita imediatamente. Retorna false com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. Cada unidade fora da estação gera multa de $10 e fica fora da entrega. |
| `getRemaining(product: Product): number` | `store.getRemaining(product)` | — ¹ | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `isTruckHere(): boolean` | `store.isTruckHere()` | code.api.truck ¹ | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `isTruckAway(): boolean` | `store.isTruckAway()` | code.api.truck ¹ | Indica se o caminhão está disponível para outra entrega. |
| `getGarageX(): number` | `store.getGarageX()` | code.api.truck ¹ | Coluna de coleta na garagem. Se uma das duas células junto à porta estiver obstruída, indica a outra. |
| `getGarageY(): number` | `store.getGarageY()` | code.api.truck ¹ | Linha da mesma posição de acesso. |
| `getGarageSide(): Direction` | `store.getGarageSide()` | code.api.truck ¹ | Direção para olhar para o portão. |
| `sendTruckAway(): boolean` | `store.sendTruckAway()` | — ¹ | Dispensa o caminhão e reembolsa a carga restante. O caminhão vazio sai sozinho. Retorna false se ele não estiver na garagem. |

## Order

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `getProducts(): Product[]` | `order.getProducts()` | — | Produtos distintos na ordem em que o cliente os pediu. |
| `getCount(product: Product): number` | `order.getCount(product)` | — | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `getRemaining(product: Product): number` | `order.getRemaining(product)` | — | Quantidade desse produto que ainda falta embalar. |
| `getTotal(): number` | `order.getTotal()` | — | Total de unidades do pedido. |
| `isDone(): boolean` | `order.isDone()` | — | Indica se tudo foi embalado. O cliente então paga e sai. |
| `remove(product: Product): boolean` | `order.remove(product)` | — | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna false se nada mudou. |
| `removeRemaining(): boolean` | `order.removeRemaining()` | — | Cancela tudo que falta embalar. Retorna false se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `isAdult(): boolean` | `customer.isAdult()` | code.api.register | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `getPatience(): number` | `customer.getPatience()` | store.patience | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `getProduct(): Product` | `shelf.getProduct()` | code.api.shelves ¹ | Produto aceito pelo expositor. |
| `getCount(): number` | `shelf.getCount()` | code.api.shelves ¹ | Estoque atual. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `getCapacity(): number` | `shelf.getCapacity()` | code.api.shelves ¹ | Capacidade máxima do expositor. |
| `isFull(): boolean` | `shelf.isFull()` | code.api.shelves ¹ | Indica se está cheio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `isEmpty(): boolean` | `shelf.isEmpty()` | code.api.shelves ¹ | Indica se está vazio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |

## Cell

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `getX(): number` | `cell.getX()` | code.api.map | Coordenada horizontal da célula. |
| `getY(): number` | `cell.getY()` | code.api.map | Coordenada vertical da célula. |
| `equals(other: Cell): boolean` | `cell.equals(other)` | code.api.map | Compara as coordenadas de duas células. |

## Product

[[Produtos]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `isAlcohol(): boolean` | `product.isAlcohol()` | AdultGoods | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `isAdultsOnly(): boolean` | `product.isAdultsOnly()` | AdultGoods | Bebidas alcoólicas e cigarros. |
| `isPremium(): boolean` | `product.isPremium()` | IsPremium | Bife e trufa. |
| `isVending(): boolean` | `product.isVending()` | IsVending | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `isInfinite(): boolean` | `product.isInfinite()` | IsInfinite | Café dispensa reposição. |
| `isElite(): boolean` | `product.isElite()` | IsElite | Caviar e lagosta. |
| `getPrice(): number` | `product.getPrice()` | — | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `getName(): string` | `product.getName()` | — | Nome no idioma do jogo. |
| `getRack(): Entity` | `product.getRack()` | — | Tipo de expositor desse produto. |
| `getSeason(): Season \| null` | `product.getSeason()` | Seasons | Estação exigida ou `null` para produtos disponíveis o ano todo. |
| `isInSeason(): boolean` | `product.isInSeason()` | Seasons | Indica se a entrega pode trazer o produto agora. Fora da estação, a loja paga $10 por unidade e o caminhão não traz o item. |

## Origem

JavaScriptGame.Signature e JsLanguagePages.AddGame. Consulte [[Fontes do jogo|Referência do jogo]] para identificar os arquivos e [[API do Code Market]] para os critérios de interpretação.
