---
tipo: referencia-api
linguagem: "Java"
metodos: 81
origem: DLL
validacao: Pendente
build: Desconhecida
jira: "https://wgottschaltprojects.atlassian.net/browse/CODE-7"
cssclasses: [table-max, cm-api]
---
# API do Code Market em Java

[[Guia das linguagens|Linguagens do jogo]] · [[Constantes|Constantes da API]] · [[Cartas da API|Desbloqueios da API]]

Use `robot` e `store` com ponto e nomes em camelCase. `Cell.equals` compara as coordenadas. Na ajuda Java, `==` compara referências. `List<Product>` usa `size()`, `get(0)` e `add(Product.TOMATO)`. Verifique `null` antes de chamar um método no objeto retornado.

## Como ler as tabelas

As 81 assinaturas foram reconstruídas a partir dos registros e conversores locais em 16/12/2026. Build desconhecida. As chamadas ilustram a sintaxe e usam variáveis de exemplo. Só `robot` e `store` são globais da loja e do robô. As regras de jogo vêm do cadastro comum. Falta conferir a exibição na tela.

A coluna de acesso mostra a carta padrão ou o filtro de produto. O traço indica que a consulta não encontrou condição específica. ¹ Indisponível em Endless. ² Em Endless usa `code.api.register`. ³ Admite uma carta antiga. Veja [[Cartas da API|Desbloqueios da API]].

[[#Robot]] · [[#Store]] · [[#Order]] · [[#Customer]] · [[#Shelf]] · [[#Cell]] · [[#Product]]

## Robot

[[Métodos do robô]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `boolean move(Direction direction)` | `robot.move(direction)` | — | Tenta avançar uma célula. Retorna false com o caminho bloqueado. |
| `void turn(Direction direction)` | `robot.turn(direction)` | — | Vira na direção indicada sem mudar de célula. |
| `int getX()` | `robot.getX()` | code.api.position | Coluna atual. |
| `int getY()` | `robot.getY()` | code.api.position | Linha atual. |
| `Direction getFacing()` | `robot.getFacing()` | code.api.position | Direção para a qual o robô olha. |
| `int getNumber()` | `robot.getNumber()` | code.api.position | Identificador do robô que executa o script, começando em 1. |
| `boolean canMove(Direction direction)` | `robot.canMove(direction)` | code.api.sight | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô. |
| `Entity look(Direction direction)` | `robot.look(direction)` | code.api.sight | Consulta a célula vizinha nessa direção. Retorna `null` se não houver entidade. |
| `boolean isFacing(Entity entity)` | `robot.isFacing(entity)` | code.api.sight | Verifica se a entidade está imediatamente à frente. |
| `boolean pick(Product product)` | `robot.pick(product)` | — | Pega uma unidade no expositor ou caminhão. Retorna false se faltar o produto ou espaço nas mãos. |
| `int getLoad()` | `robot.getLoad()` | — | Número de unidades nas mãos. |
| `int getCapacity()` | `robot.getCapacity()` | — | Limite de carga, ampliável por melhorias. |
| `boolean has(Product product)` | `robot.has(product)` | — | Verifica se carrega pelo menos uma unidade. |
| `List<Product> getCarried()` | `robot.getCarried()` | — | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga. |
| `List<Product> getList()` | `robot.getList()` | — | Lista editável do robô. As alterações persistem entre execuções e são salvas com a partida. |
| `boolean isAtPickup()` | `robot.isAtPickup()` | code.api.sight | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `Shelf getShelf()` | `robot.getShelf()` | code.api.shelves ¹ | Expositor à frente ou `null` quando não há um. |
| `boolean putOnShelf(Product product)` | `robot.putOnShelf(product)` | — | Repõe uma unidade. Retorna false sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro. |
| `boolean isAtTruck()` | `robot.isAtTruck()` | code.api.truck ¹ | Confirma posição diante do portão e caminhão aberto para coleta. |
| `List<Product> getDelivery()` | `robot.getDelivery()` | code.api.truck ¹ | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta. |
| `boolean isAtRegister()` | `robot.isAtRegister()` | code.api.register | Verifica posição e orientação diante da tela do caixa. |
| `Customer getCustomer()` | `robot.getCustomer()` | code.api.register | Cliente aguardando ou `null` fora da tela do caixa ou sem cliente. |
| `Order takeOrder()` | `robot.takeOrder()` | — | Aceita o pedido. Retorna `null` se o robô não está junto à tela do caixa ou ninguém aguarda. |
| `boolean isAtBag()` | `robot.isAtBag()` | code.api.register | Verifica posição e orientação diante da sacola. |
| `boolean putInBag(Product product)` | `robot.putInBag(product)` | — | Embala uma unidade. Retorna false fora da posição, sem o item em mãos ou se o pedido não precisa dele. |

## Store

[[Métodos da loja]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `int getWidth()` | `store.getWidth()` | code.api.map | Largura em células. |
| `int getHeight()` | `store.getHeight()` | code.api.map | Profundidade em células. |
| `boolean isFree(int x, int y)` | `store.isFree(x, y)` | code.api.search | Indica se a célula existe e está livre. |
| `Entity getEntity(int x, int y)` | `store.getEntity(x, y)` | code.api.map | Entidade na célula ou `null` se vazia ou fora do mapa. |
| `Cell getCashierCell(int x, int y)` | `store.getCashierCell(x, y)` | code.api.map | Posição atrás da tela. Retorna `null` se não for caixa ou a posição estiver obstruída. |
| `Cell getPackerCell(int x, int y)` | `store.getPackerCell(x, y)` | code.api.map | Posição atrás da sacola. Retorna `null` se não for caixa ou a posição estiver obstruída. |
| `Direction getRegisterSide(int x, int y)` | `store.getRegisterSide(x, y)` | code.api.map | Direção para atender e embalar. Retorna `null` se não for caixa. |
| `int getRegisterNumber(int x, int y)` | `store.getRegisterNumber(x, y)` | code.api.map | Ao instalar o caixa, recebe o menor número livre de 1 a 5. O número acompanha o caixa quando ele muda de lugar. Zero se não for caixa. |
| `int getStock(int x, int y)` | `store.getStock(x, y)` | code.api.search ³ | Consulta remota do estoque. Zero sem mercadoria ou fora do mapa. |
| `Cell find(Entity entity)` | `store.find(entity)` | code.api.search | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna `null` se ausente. |
| `List<Cell> findAll(Entity entity)` | `store.findAll(entity)` | code.api.search | Percorre as linhas em ordem crescente de y, da esquerda para a direita e inclui todas as células, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `List<Direction> getPickupDirections(int x, int y, Product product)` | `store.getPickupDirections(x, y, product)` | code.api.search | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `int getHour()` | `store.getHour()` | code.api.clock | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `int getMinute()` | `store.getMinute()` | code.api.clock | Minuto de 0 a 59. |
| `int getDay()` | `store.getDay()` | code.api.clock | Dia da partida, a partir de 1. |
| `Season getSeason()` | `store.getSeason()` | code.api.season | Estação atual. Cada estação dura 10 dias. |
| `Customer getWaitingCustomer()` | `store.getWaitingCustomer()` | store.patience | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna `null` se ninguém aguarda. |
| `int getMoney()` | `store.getMoney()` | code.api.truck ² | Saldo da loja. |
| `int getBuyPrice(Product product)` | `store.getBuyPrice(product)` | code.api.truck ¹ | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `int getTruckCapacity()` | `store.getTruckCapacity()` | code.api.truck ¹ | Máximo de unidades por entrega. |
| `boolean callDelivery(List<Product> goods)` | `store.callDelivery(goods)` | — ¹ | Solicita uma unidade por entrada e debita imediatamente. Retorna false com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. Cada unidade fora da estação gera multa de $10 e fica fora da entrega. |
| `int getRemaining(Product product)` | `store.getRemaining(product)` | — ¹ | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `boolean isTruckHere()` | `store.isTruckHere()` | code.api.truck ¹ | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `boolean isTruckAway()` | `store.isTruckAway()` | code.api.truck ¹ | Indica se o caminhão está disponível para outra entrega. |
| `int getGarageX()` | `store.getGarageX()` | code.api.truck ¹ | Coluna de coleta na garagem. Se uma das duas células junto à porta estiver obstruída, indica a outra. |
| `int getGarageY()` | `store.getGarageY()` | code.api.truck ¹ | Linha da mesma posição de acesso. |
| `Direction getGarageSide()` | `store.getGarageSide()` | code.api.truck ¹ | Direção para olhar para o portão. |
| `boolean sendTruckAway()` | `store.sendTruckAway()` | — ¹ | Dispensa o caminhão e reembolsa a carga restante. O caminhão vazio sai sozinho. Retorna false se ele não estiver na garagem. |

## Order

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `List<Product> getProducts()` | `order.getProducts()` | — | Produtos distintos na ordem em que o cliente os pediu. |
| `int getCount(Product product)` | `order.getCount(product)` | — | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `int getRemaining(Product product)` | `order.getRemaining(product)` | — | Quantidade desse produto que ainda falta embalar. |
| `int getTotal()` | `order.getTotal()` | — | Total de unidades do pedido. |
| `boolean isDone()` | `order.isDone()` | — | Indica se tudo foi embalado. O cliente então paga e sai. |
| `boolean remove(Product product)` | `order.remove(product)` | — | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna false se nada mudou. |
| `boolean removeRemaining()` | `order.removeRemaining()` | — | Cancela tudo que falta embalar. Retorna false se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `boolean isAdult()` | `customer.isAdult()` | code.api.register | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `int getPatience()` | `customer.getPatience()` | store.patience | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `Product getProduct()` | `shelf.getProduct()` | code.api.shelves ¹ | Produto aceito pelo expositor. |
| `int getCount()` | `shelf.getCount()` | code.api.shelves ¹ | Estoque atual. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `int getCapacity()` | `shelf.getCapacity()` | code.api.shelves ¹ | Capacidade máxima do expositor. |
| `boolean isFull()` | `shelf.isFull()` | code.api.shelves ¹ | Indica se está cheio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `boolean isEmpty()` | `shelf.isEmpty()` | code.api.shelves ¹ | Indica se está vazio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |

## Cell

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `int getX()` | `cell.getX()` | code.api.map | Coordenada horizontal da célula. |
| `int getY()` | `cell.getY()` | code.api.map | Coordenada vertical da célula. |
| `boolean equals(Object other)` | `cell.equals(other)` | code.api.map | Compara as coordenadas de duas células. |

## Product

[[Produtos]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `boolean isAlcohol()` | `product.isAlcohol()` | AdultGoods | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `boolean isAdultsOnly()` | `product.isAdultsOnly()` | AdultGoods | Bebidas alcoólicas e cigarros. |
| `boolean isPremium()` | `product.isPremium()` | IsPremium | Bife e trufa. |
| `boolean isVending()` | `product.isVending()` | IsVending | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `boolean isInfinite()` | `product.isInfinite()` | IsInfinite | Café dispensa reposição. |
| `boolean isElite()` | `product.isElite()` | IsElite | Caviar e lagosta. |
| `int getPrice()` | `product.getPrice()` | — | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `String getName()` | `product.getName()` | — | Nome no idioma do jogo. |
| `Entity getRack()` | `product.getRack()` | — | Tipo de expositor desse produto. |
| `Season getSeason()` | `product.getSeason()` | Seasons | Estação exigida ou `null` para produtos disponíveis o ano todo. |
| `boolean isInSeason()` | `product.isInSeason()` | Seasons | Indica se a entrega pode trazer o produto agora. Fora da estação, a loja paga $10 por unidade e o caminhão não traz o item. |

## Origem

ApiMethod.get_Signature e GameScripting.CreateHost. Consulte [[Fontes do jogo|Referência do jogo]] para identificar os arquivos e [[API do Code Market]] para os critérios de interpretação.
