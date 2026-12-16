---
tipo: referencia-api
linguagem: "Rust"
metodos: 81
origem: DLL
validacao: Pendente
build: Desconhecida
jira: "https://wgottschaltprojects.atlassian.net/browse/CODE-12"
cssclasses: [table-max, cm-api]
---
# API do Code Market em Rust

[[Guia das linguagens|Linguagens do jogo]] · [[Constantes|Constantes da API]] · [[Cartas da API|Desbloqueios da API]]

`move` é convertido em `step` por `RustApiNames.Method`. A ajuda usa `Option<T>` para ausência. Extraia o valor com `if let Some(order)` antes de acessar o pedido. `Cell` admite `==`. A lista persistente usa `ProductList` com `push` e `len`. `store.call_delivery(&list)` recebe uma fatia. A página de `Shelf` indica que consultar estoque fora de posição interrompe o programa.

## Como ler as tabelas

As 81 assinaturas foram reconstruídas a partir dos registros e conversores locais em 16/12/2026. Build desconhecida. As chamadas ilustram a sintaxe e usam variáveis de exemplo. Só `robot` e `store` são globais da loja e do robô. As regras de jogo vêm do cadastro comum. Falta conferir a exibição na tela.

A coluna de acesso mostra a carta padrão ou o filtro de produto. O traço indica que a consulta não encontrou condição específica. ¹ Indisponível em Endless. ² Em Endless usa `code.api.register`. ³ Admite uma carta antiga. Veja [[Cartas da API|Desbloqueios da API]].

[[#Robot]] · [[#Store]] · [[#Order]] · [[#Customer]] · [[#Shelf]] · [[#Cell]] · [[#Product]]

## Robot

[[Métodos do robô]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `fn step(&self, direction: Direction) -> bool` | `robot.step(direction)` | — | Tenta avançar uma célula. Retorna false com o caminho bloqueado. |
| `fn turn(&self, direction: Direction)` | `robot.turn(direction)` | — | Vira na direção indicada sem mudar de célula. |
| `fn get_x(&self) -> i32` | `robot.get_x()` | code.api.position | Coluna atual. |
| `fn get_y(&self) -> i32` | `robot.get_y()` | code.api.position | Linha atual. |
| `fn get_facing(&self) -> Direction` | `robot.get_facing()` | code.api.position | Direção para a qual o robô olha. |
| `fn get_number(&self) -> i32` | `robot.get_number()` | code.api.position | Identificador do robô que executa o script, começando em 1. |
| `fn can_move(&self, direction: Direction) -> bool` | `robot.can_move(direction)` | code.api.sight | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô. |
| `fn look(&self, direction: Direction) -> Option<Entity>` | `robot.look(direction)` | code.api.sight | Consulta a célula vizinha nessa direção. Retorna `None` se não houver entidade. |
| `fn is_facing(&self, entity: Entity) -> bool` | `robot.is_facing(entity)` | code.api.sight | Verifica se a entidade está imediatamente à frente. |
| `fn pick(&self, product: Product) -> bool` | `robot.pick(product)` | — | Pega uma unidade no expositor ou caminhão. Retorna false se faltar o produto ou espaço nas mãos. |
| `fn get_load(&self) -> i32` | `robot.get_load()` | — | Número de unidades nas mãos. |
| `fn get_capacity(&self) -> i32` | `robot.get_capacity()` | — | Limite de carga, ampliável por melhorias. |
| `fn has(&self, product: Product) -> bool` | `robot.has(product)` | — | Verifica se carrega pelo menos uma unidade. |
| `fn get_carried(&self) -> Vec<Product>` | `robot.get_carried()` | — | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga. |
| `fn get_list(&self) -> ProductList` | `robot.get_list()` | — | Lista editável do robô. As alterações persistem entre execuções e são salvas com a partida. |
| `fn is_at_pickup(&self) -> bool` | `robot.is_at_pickup()` | code.api.sight | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `fn get_shelf(&self) -> Option<Shelf>` | `robot.get_shelf()` | code.api.shelves ¹ | Expositor à frente ou `None` quando não há um. |
| `fn put_on_shelf(&self, product: Product) -> bool` | `robot.put_on_shelf(product)` | — | Repõe uma unidade. Retorna false sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro. |
| `fn is_at_truck(&self) -> bool` | `robot.is_at_truck()` | code.api.truck ¹ | Confirma posição diante do portão e caminhão aberto para coleta. |
| `fn get_delivery(&self) -> Vec<Product>` | `robot.get_delivery()` | code.api.truck ¹ | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta. |
| `fn is_at_register(&self) -> bool` | `robot.is_at_register()` | code.api.register | Verifica posição e orientação diante da tela do caixa. |
| `fn get_customer(&self) -> Option<Customer>` | `robot.get_customer()` | code.api.register | Cliente aguardando ou `None` fora da tela do caixa ou sem cliente. |
| `fn take_order(&self) -> Option<Order>` | `robot.take_order()` | — | Aceita o pedido. Retorna `None` se o robô não está junto à tela do caixa ou ninguém aguarda. |
| `fn is_at_bag(&self) -> bool` | `robot.is_at_bag()` | code.api.register | Verifica posição e orientação diante da sacola. |
| `fn put_in_bag(&self, product: Product) -> bool` | `robot.put_in_bag(product)` | — | Embala uma unidade. Retorna false fora da posição, sem o item em mãos ou se o pedido não precisa dele. |

## Store

[[Métodos da loja]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `fn get_width(&self) -> i32` | `store.get_width()` | code.api.map | Largura em células. |
| `fn get_height(&self) -> i32` | `store.get_height()` | code.api.map | Profundidade em células. |
| `fn is_free(&self, x: i32, y: i32) -> bool` | `store.is_free(x, y)` | code.api.search | Indica se a célula existe e está livre. |
| `fn get_entity(&self, x: i32, y: i32) -> Option<Entity>` | `store.get_entity(x, y)` | code.api.map | Entidade na célula ou `None` se vazia ou fora do mapa. |
| `fn get_cashier_cell(&self, x: i32, y: i32) -> Option<Cell>` | `store.get_cashier_cell(x, y)` | code.api.map | Posição atrás da tela. Retorna `None` se não for caixa ou a posição estiver obstruída. |
| `fn get_packer_cell(&self, x: i32, y: i32) -> Option<Cell>` | `store.get_packer_cell(x, y)` | code.api.map | Posição atrás da sacola. Retorna `None` se não for caixa ou a posição estiver obstruída. |
| `fn get_register_side(&self, x: i32, y: i32) -> Option<Direction>` | `store.get_register_side(x, y)` | code.api.map | Direção para atender e embalar. Retorna `None` se não for caixa. |
| `fn get_register_number(&self, x: i32, y: i32) -> i32` | `store.get_register_number(x, y)` | code.api.map | Ao instalar o caixa, recebe o menor número livre de 1 a 5. O número acompanha o caixa quando ele muda de lugar. Zero se não for caixa. |
| `fn get_stock(&self, x: i32, y: i32) -> i32` | `store.get_stock(x, y)` | code.api.search ³ | Consulta remota do estoque. Zero sem mercadoria ou fora do mapa. |
| `fn find(&self, entity: Entity) -> Option<Cell>` | `store.find(entity)` | code.api.search | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna `None` se ausente. |
| `fn find_all(&self, entity: Entity) -> Vec<Cell>` | `store.find_all(entity)` | code.api.search | Percorre as linhas em ordem crescente de y, da esquerda para a direita e inclui todas as células, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `fn get_pickup_directions(&self, x: i32, y: i32, product: Product) -> Vec<Direction>` | `store.get_pickup_directions(x, y, product)` | code.api.search | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `fn get_hour(&self) -> i32` | `store.get_hour()` | code.api.clock | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `fn get_minute(&self) -> i32` | `store.get_minute()` | code.api.clock | Minuto de 0 a 59. |
| `fn get_day(&self) -> i32` | `store.get_day()` | code.api.clock | Dia da partida, a partir de 1. |
| `fn get_season(&self) -> Season` | `store.get_season()` | code.api.season | Estação atual. Cada estação dura 10 dias. |
| `fn get_waiting_customer(&self) -> Option<Customer>` | `store.get_waiting_customer()` | store.patience | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna `None` se ninguém aguarda. |
| `fn get_money(&self) -> i32` | `store.get_money()` | code.api.truck ² | Saldo da loja. |
| `fn get_buy_price(&self, product: Product) -> i32` | `store.get_buy_price(product)` | code.api.truck ¹ | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `fn get_truck_capacity(&self) -> i32` | `store.get_truck_capacity()` | code.api.truck ¹ | Máximo de unidades por entrega. |
| `fn call_delivery(&self, goods: &[Product]) -> bool` | `store.call_delivery(&goods)` | — ¹ | Solicita uma unidade por entrada e debita imediatamente. Retorna false com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. Cada unidade fora da estação gera multa de $10 e fica fora da entrega. |
| `fn get_remaining(&self, product: Product) -> i32` | `store.get_remaining(product)` | — ¹ | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `fn is_truck_here(&self) -> bool` | `store.is_truck_here()` | code.api.truck ¹ | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `fn is_truck_away(&self) -> bool` | `store.is_truck_away()` | code.api.truck ¹ | Indica se o caminhão está disponível para outra entrega. |
| `fn get_garage_x(&self) -> i32` | `store.get_garage_x()` | code.api.truck ¹ | Coluna de coleta na garagem. Se uma das duas células junto à porta estiver obstruída, indica a outra. |
| `fn get_garage_y(&self) -> i32` | `store.get_garage_y()` | code.api.truck ¹ | Linha da mesma posição de acesso. |
| `fn get_garage_side(&self) -> Direction` | `store.get_garage_side()` | code.api.truck ¹ | Direção para olhar para o portão. |
| `fn send_truck_away(&self) -> bool` | `store.send_truck_away()` | — ¹ | Dispensa o caminhão e reembolsa a carga restante. O caminhão vazio sai sozinho. Retorna false se ele não estiver na garagem. |

## Order

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `fn get_products(&self) -> Vec<Product>` | `order.get_products()` | — | Produtos distintos na ordem em que o cliente os pediu. |
| `fn get_count(&self, product: Product) -> i32` | `order.get_count(product)` | — | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `fn get_remaining(&self, product: Product) -> i32` | `order.get_remaining(product)` | — | Quantidade desse produto que ainda falta embalar. |
| `fn get_total(&self) -> i32` | `order.get_total()` | — | Total de unidades do pedido. |
| `fn is_done(&self) -> bool` | `order.is_done()` | — | Indica se tudo foi embalado. O cliente então paga e sai. |
| `fn remove(&self, product: Product) -> bool` | `order.remove(product)` | — | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna false se nada mudou. |
| `fn remove_remaining(&self) -> bool` | `order.remove_remaining()` | — | Cancela tudo que falta embalar. Retorna false se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `fn is_adult(&self) -> bool` | `customer.is_adult()` | code.api.register | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `fn get_patience(&self) -> i32` | `customer.get_patience()` | store.patience | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `fn get_product(&self) -> Product` | `shelf.get_product()` | code.api.shelves ¹ | Produto aceito pelo expositor. |
| `fn get_count(&self) -> i32` | `shelf.get_count()` | code.api.shelves ¹ | Estoque atual. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `fn get_capacity(&self) -> i32` | `shelf.get_capacity()` | code.api.shelves ¹ | Capacidade máxima do expositor. |
| `fn is_full(&self) -> bool` | `shelf.is_full()` | code.api.shelves ¹ | Indica se está cheio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `fn is_empty(&self) -> bool` | `shelf.is_empty()` | code.api.shelves ¹ | Indica se está vazio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |

## Cell

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `fn get_x(&self) -> i32` | `cell.get_x()` | code.api.map | Coordenada horizontal da célula. |
| `fn get_y(&self) -> i32` | `cell.get_y()` | code.api.map | Coordenada vertical da célula. |
| `fn equals(&self, other: Cell) -> bool` | `cell.equals(other)` | code.api.map | Compara as coordenadas de duas células. |

## Product

[[Produtos]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `fn is_alcohol(&self) -> bool` | `product.is_alcohol()` | AdultGoods | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `fn is_adults_only(&self) -> bool` | `product.is_adults_only()` | AdultGoods | Bebidas alcoólicas e cigarros. |
| `fn is_premium(&self) -> bool` | `product.is_premium()` | IsPremium | Bife e trufa. |
| `fn is_vending(&self) -> bool` | `product.is_vending()` | IsVending | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `fn is_infinite(&self) -> bool` | `product.is_infinite()` | IsInfinite | Café dispensa reposição. |
| `fn is_elite(&self) -> bool` | `product.is_elite()` | IsElite | Caviar e lagosta. |
| `fn get_price(&self) -> i32` | `product.get_price()` | — | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `fn get_name(&self) -> String` | `product.get_name()` | — | Nome no idioma do jogo. |
| `fn get_rack(&self) -> Entity` | `product.get_rack()` | — | Tipo de expositor desse produto. |
| `fn get_season(&self) -> Option<Season>` | `product.get_season()` | Seasons | Estação exigida ou `None` para produtos disponíveis o ano todo. |
| `fn is_in_season(&self) -> bool` | `product.is_in_season()` | Seasons | Indica se a entrega pode trazer o produto agora. Fora da estação, a loja paga $10 por unidade e o caminhão não traz o item. |

## Origem

RustGame.Signature, RustApiNames.Method e RustLanguagePages.AddGame. Consulte [[Fontes do jogo|Referência do jogo]] para identificar os arquivos e [[API do Code Market]] para os critérios de interpretação.
