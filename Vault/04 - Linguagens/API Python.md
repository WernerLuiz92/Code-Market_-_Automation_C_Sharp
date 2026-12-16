---
tipo: referencia-api
linguagem: "Python"
metodos: 81
origem: DLL
validacao: Pendente
build: Desconhecida
jira: "https://wgottschaltprojects.atlassian.net/browse/CODE-8"
cssclasses: [table-max, cm-api]
---
# API do Code Market em Python

[[Guia das linguagens|Linguagens do jogo]] · [[Constantes|Constantes da API]] · [[Cartas da API|Desbloqueios da API]]

Os nomes usam snake_case. A ajuda mostra anotações de tipos. Trate `None` com `is None`. A ajuda aceita `a == b` para células. Use `len(items)` e `items.append(Product.TOMATO)`. Atribuir outra lista à variável local não atualiza a lista do robô.

## Como ler as tabelas

As 81 assinaturas foram reconstruídas a partir dos registros e conversores locais em 16/12/2026. Build desconhecida. As chamadas ilustram a sintaxe e usam variáveis de exemplo. Só `robot` e `store` são globais da loja e do robô. As regras de jogo vêm do cadastro comum. Falta conferir a exibição na tela.

A coluna de acesso mostra a carta padrão ou o filtro de produto. O traço indica que a consulta não encontrou condição específica. ¹ Indisponível em Endless. ² Em Endless usa `code.api.register`. ³ Admite uma carta antiga. Veja [[Cartas da API|Desbloqueios da API]].

[[#Robot]] · [[#Store]] · [[#Order]] · [[#Customer]] · [[#Shelf]] · [[#Cell]] · [[#Product]]

## Robot

[[Métodos do robô]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `move(direction: Direction) -> bool` | `robot.move(direction)` | — | Tenta avançar uma célula. Retorna False com o caminho bloqueado. |
| `turn(direction: Direction) -> None` | `robot.turn(direction)` | — | Vira na direção indicada sem mudar de célula. |
| `get_x() -> int` | `robot.get_x()` | code.api.position | Coluna atual. |
| `get_y() -> int` | `robot.get_y()` | code.api.position | Linha atual. |
| `get_facing() -> Direction` | `robot.get_facing()` | code.api.position | Direção para a qual o robô olha. |
| `get_number() -> int` | `robot.get_number()` | code.api.position | Identificador do robô que executa o script, começando em 1. |
| `can_move(direction: Direction) -> bool` | `robot.can_move(direction)` | code.api.sight | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô. |
| `look(direction: Direction) -> Entity \| None` | `robot.look(direction)` | code.api.sight | Consulta a célula vizinha nessa direção. Retorna `None` se não houver entidade. |
| `is_facing(entity: Entity) -> bool` | `robot.is_facing(entity)` | code.api.sight | Verifica se a entidade está imediatamente à frente. |
| `pick(product: Product) -> bool` | `robot.pick(product)` | — | Pega uma unidade no expositor ou caminhão. Retorna False se faltar o produto ou espaço nas mãos. |
| `get_load() -> int` | `robot.get_load()` | — | Número de unidades nas mãos. |
| `get_capacity() -> int` | `robot.get_capacity()` | — | Limite de carga, ampliável por melhorias. |
| `has(product: Product) -> bool` | `robot.has(product)` | — | Verifica se carrega pelo menos uma unidade. |
| `get_carried() -> list[Product]` | `robot.get_carried()` | — | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga. |
| `get_list() -> list[Product]` | `robot.get_list()` | — | Lista editável do robô. As alterações persistem entre execuções e são salvas com a partida. |
| `is_at_pickup() -> bool` | `robot.is_at_pickup()` | code.api.sight | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `get_shelf() -> Shelf \| None` | `robot.get_shelf()` | code.api.shelves ¹ | Expositor à frente ou `None` quando não há um. |
| `put_on_shelf(product: Product) -> bool` | `robot.put_on_shelf(product)` | — | Repõe uma unidade. Retorna False sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro. |
| `is_at_truck() -> bool` | `robot.is_at_truck()` | code.api.truck ¹ | Confirma posição diante do portão e caminhão aberto para coleta. |
| `get_delivery() -> list[Product]` | `robot.get_delivery()` | code.api.truck ¹ | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta. |
| `is_at_register() -> bool` | `robot.is_at_register()` | code.api.register | Verifica posição e orientação diante da tela do caixa. |
| `get_customer() -> Customer \| None` | `robot.get_customer()` | code.api.register | Cliente aguardando ou `None` fora da tela do caixa ou sem cliente. |
| `take_order() -> Order \| None` | `robot.take_order()` | — | Aceita o pedido. Retorna `None` se o robô não está junto à tela do caixa ou ninguém aguarda. |
| `is_at_bag() -> bool` | `robot.is_at_bag()` | code.api.register | Verifica posição e orientação diante da sacola. |
| `put_in_bag(product: Product) -> bool` | `robot.put_in_bag(product)` | — | Embala uma unidade. Retorna False fora da posição, sem o item em mãos ou se o pedido não precisa dele. |

## Store

[[Métodos da loja]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `get_width() -> int` | `store.get_width()` | code.api.map | Largura em células. |
| `get_height() -> int` | `store.get_height()` | code.api.map | Profundidade em células. |
| `is_free(x: int, y: int) -> bool` | `store.is_free(x, y)` | code.api.search | Indica se a célula existe e está livre. |
| `get_entity(x: int, y: int) -> Entity \| None` | `store.get_entity(x, y)` | code.api.map | Entidade na célula ou `None` se vazia ou fora do mapa. |
| `get_cashier_cell(x: int, y: int) -> Cell \| None` | `store.get_cashier_cell(x, y)` | code.api.map | Posição atrás da tela. Retorna `None` se não for caixa ou a posição estiver obstruída. |
| `get_packer_cell(x: int, y: int) -> Cell \| None` | `store.get_packer_cell(x, y)` | code.api.map | Posição atrás da sacola. Retorna `None` se não for caixa ou a posição estiver obstruída. |
| `get_register_side(x: int, y: int) -> Direction \| None` | `store.get_register_side(x, y)` | code.api.map | Direção para atender e embalar. Retorna `None` se não for caixa. |
| `get_register_number(x: int, y: int) -> int` | `store.get_register_number(x, y)` | code.api.map | Ao instalar o caixa, recebe o menor número livre de 1 a 5. O número acompanha o caixa quando ele muda de lugar. Zero se não for caixa. |
| `get_stock(x: int, y: int) -> int` | `store.get_stock(x, y)` | code.api.search ³ | Consulta remota do estoque. Zero sem mercadoria ou fora do mapa. |
| `find(entity: Entity) -> Cell \| None` | `store.find(entity)` | code.api.search | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna `None` se ausente. |
| `find_all(entity: Entity) -> list[Cell]` | `store.find_all(entity)` | code.api.search | Percorre as linhas em ordem crescente de y, da esquerda para a direita e inclui todas as células, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `get_pickup_directions(x: int, y: int, product: Product) -> list[Direction]` | `store.get_pickup_directions(x, y, product)` | code.api.search | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `get_hour() -> int` | `store.get_hour()` | code.api.clock | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `get_minute() -> int` | `store.get_minute()` | code.api.clock | Minuto de 0 a 59. |
| `get_day() -> int` | `store.get_day()` | code.api.clock | Dia da partida, a partir de 1. |
| `get_season() -> Season` | `store.get_season()` | code.api.season | Estação atual. Cada estação dura 10 dias. |
| `get_waiting_customer() -> Customer \| None` | `store.get_waiting_customer()` | store.patience | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna `None` se ninguém aguarda. |
| `get_money() -> int` | `store.get_money()` | code.api.truck ² | Saldo da loja. |
| `get_buy_price(product: Product) -> int` | `store.get_buy_price(product)` | code.api.truck ¹ | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `get_truck_capacity() -> int` | `store.get_truck_capacity()` | code.api.truck ¹ | Máximo de unidades por entrega. |
| `call_delivery(goods: list[Product]) -> bool` | `store.call_delivery(goods)` | — ¹ | Solicita uma unidade por entrada e debita imediatamente. Retorna False com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. Cada unidade fora da estação gera multa de $10 e fica fora da entrega. |
| `get_remaining(product: Product) -> int` | `store.get_remaining(product)` | — ¹ | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `is_truck_here() -> bool` | `store.is_truck_here()` | code.api.truck ¹ | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `is_truck_away() -> bool` | `store.is_truck_away()` | code.api.truck ¹ | Indica se o caminhão está disponível para outra entrega. |
| `get_garage_x() -> int` | `store.get_garage_x()` | code.api.truck ¹ | Coluna de coleta na garagem. Se uma das duas células junto à porta estiver obstruída, indica a outra. |
| `get_garage_y() -> int` | `store.get_garage_y()` | code.api.truck ¹ | Linha da mesma posição de acesso. |
| `get_garage_side() -> Direction` | `store.get_garage_side()` | code.api.truck ¹ | Direção para olhar para o portão. |
| `send_truck_away() -> bool` | `store.send_truck_away()` | — ¹ | Dispensa o caminhão e reembolsa a carga restante. O caminhão vazio sai sozinho. Retorna False se ele não estiver na garagem. |

## Order

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `get_products() -> list[Product]` | `order.get_products()` | — | Produtos distintos na ordem em que o cliente os pediu. |
| `get_count(product: Product) -> int` | `order.get_count(product)` | — | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `get_remaining(product: Product) -> int` | `order.get_remaining(product)` | — | Quantidade desse produto que ainda falta embalar. |
| `get_total() -> int` | `order.get_total()` | — | Total de unidades do pedido. |
| `is_done() -> bool` | `order.is_done()` | — | Indica se tudo foi embalado. O cliente então paga e sai. |
| `remove(product: Product) -> bool` | `order.remove(product)` | — | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna False se nada mudou. |
| `remove_remaining() -> bool` | `order.remove_remaining()` | — | Cancela tudo que falta embalar. Retorna False se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `is_adult() -> bool` | `customer.is_adult()` | code.api.register | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `get_patience() -> int` | `customer.get_patience()` | store.patience | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `get_product() -> Product` | `shelf.get_product()` | code.api.shelves ¹ | Produto aceito pelo expositor. |
| `get_count() -> int` | `shelf.get_count()` | code.api.shelves ¹ | Estoque atual. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `get_capacity() -> int` | `shelf.get_capacity()` | code.api.shelves ¹ | Capacidade máxima do expositor. |
| `is_full() -> bool` | `shelf.is_full()` | code.api.shelves ¹ | Indica se está cheio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `is_empty() -> bool` | `shelf.is_empty()` | code.api.shelves ¹ | Indica se está vazio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |

## Cell

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `get_x() -> int` | `cell.get_x()` | code.api.map | Coordenada horizontal da célula. |
| `get_y() -> int` | `cell.get_y()` | code.api.map | Coordenada vertical da célula. |
| `equals(other: Cell) -> bool` | `cell.equals(other)` | code.api.map | Compara as coordenadas de duas células. |

## Product

[[Produtos]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `is_alcohol() -> bool` | `product.is_alcohol()` | AdultGoods | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `is_adults_only() -> bool` | `product.is_adults_only()` | AdultGoods | Bebidas alcoólicas e cigarros. |
| `is_premium() -> bool` | `product.is_premium()` | IsPremium | Bife e trufa. |
| `is_vending() -> bool` | `product.is_vending()` | IsVending | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `is_infinite() -> bool` | `product.is_infinite()` | IsInfinite | Café dispensa reposição. |
| `is_elite() -> bool` | `product.is_elite()` | IsElite | Caviar e lagosta. |
| `get_price() -> int` | `product.get_price()` | — | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `get_name() -> str` | `product.get_name()` | — | Nome no idioma do jogo. |
| `get_rack() -> Entity` | `product.get_rack()` | — | Tipo de expositor desse produto. |
| `get_season() -> Season \| None` | `product.get_season()` | Seasons | Estação exigida ou `None` para produtos disponíveis o ano todo. |
| `is_in_season() -> bool` | `product.is_in_season()` | Seasons | Indica se a entrega pode trazer o produto agora. Fora da estação, a loja paga $10 por unidade e o caminhão não traz o item. |

## Origem

PythonGame.Signature, PyNames.Snake e PythonLanguagePages.AddGame. Consulte [[Fontes do jogo|Referência do jogo]] para identificar os arquivos e [[API do Code Market]] para os critérios de interpretação.
