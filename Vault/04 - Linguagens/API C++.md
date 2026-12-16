---
tipo: referencia-api
linguagem: "C++"
metodos: 81
origem: DLL
validacao: Pendente
build: Desconhecida
jira: "https://wgottschaltprojects.atlassian.net/browse/CODE-10"
cssclasses: [table-max, cm-api]
---
# API do Code Market em C++

[[Guia das linguagens|Linguagens do jogo]] · [[Constantes|Constantes da API]] · [[Cartas da API|Desbloqueios da API]]

Use ponto nos globais e `->` nos ponteiros de objetos retornados, após verificar `nullptr`. A ajuda remove `?` do tipo e usa sentinelas para enums, como `Entity::None`. Confirme `Season::None` na tela. Consultas recebem `const`. As operações de produto são funções livres. Para editar a lista persistente use `auto& list = robot.get_list()`. A cópia por valor perde o vínculo.

## Como ler as tabelas

As 81 assinaturas foram reconstruídas a partir dos registros e conversores locais em 16/12/2026. Build desconhecida. As chamadas ilustram a sintaxe e usam variáveis de exemplo. Só `robot` e `store` são globais da loja e do robô. As regras de jogo vêm do cadastro comum. Falta conferir a exibição na tela.

A coluna de acesso mostra a carta padrão ou o filtro de produto. O traço indica que a consulta não encontrou condição específica. ¹ Indisponível em Endless. ² Em Endless usa `code.api.register`. ³ Admite uma carta antiga. Veja [[Cartas da API|Desbloqueios da API]].

[[#Robot]] · [[#Store]] · [[#Order]] · [[#Customer]] · [[#Shelf]] · [[#Cell]] · [[#Product]]

## Robot

[[Métodos do robô]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `bool move(Direction direction)` | `robot.move(direction)` | — | Tenta avançar uma célula. Retorna false com o caminho bloqueado. |
| `void turn(Direction direction)` | `robot.turn(direction)` | — | Vira na direção indicada sem mudar de célula. |
| `int get_x() const` | `robot.get_x()` | code.api.position | Coluna atual. |
| `int get_y() const` | `robot.get_y()` | code.api.position | Linha atual. |
| `Direction get_facing() const` | `robot.get_facing()` | code.api.position | Direção para a qual o robô olha. |
| `int get_number() const` | `robot.get_number()` | code.api.position | Identificador do robô que executa o script, começando em 1. |
| `bool can_move(Direction direction) const` | `robot.can_move(direction)` | code.api.sight | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô. |
| `Entity look(Direction direction) const` | `robot.look(direction)` | code.api.sight | Consulta a célula vizinha nessa direção. Retorna `Entity::None` se não houver entidade. |
| `bool is_facing(Entity entity) const` | `robot.is_facing(entity)` | code.api.sight | Verifica se a entidade está imediatamente à frente. |
| `bool pick(Product product)` | `robot.pick(product)` | — | Pega uma unidade no expositor ou caminhão. Retorna false se faltar o produto ou espaço nas mãos. |
| `int get_load() const` | `robot.get_load()` | — | Número de unidades nas mãos. |
| `int get_capacity() const` | `robot.get_capacity()` | — | Limite de carga, ampliável por melhorias. |
| `bool has(Product product) const` | `robot.has(product)` | — | Verifica se carrega pelo menos uma unidade. |
| `std::vector<Product> get_carried() const` | `robot.get_carried()` | — | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga. |
| `std::vector<Product>& get_list() const` | `robot.get_list()` | — | Lista editável do robô. As alterações persistem entre execuções e são salvas com a partida. |
| `bool is_at_pickup() const` | `robot.is_at_pickup()` | code.api.sight | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `Shelf* get_shelf() const` | `robot.get_shelf()` | code.api.shelves ¹ | Expositor à frente ou `nullptr` quando não há um. |
| `bool put_on_shelf(Product product)` | `robot.put_on_shelf(product)` | — | Repõe uma unidade. Retorna false sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro. |
| `bool is_at_truck() const` | `robot.is_at_truck()` | code.api.truck ¹ | Confirma posição diante do portão e caminhão aberto para coleta. |
| `std::vector<Product> get_delivery() const` | `robot.get_delivery()` | code.api.truck ¹ | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta. |
| `bool is_at_register() const` | `robot.is_at_register()` | code.api.register | Verifica posição e orientação diante da tela do caixa. |
| `Customer* get_customer() const` | `robot.get_customer()` | code.api.register | Cliente aguardando ou `nullptr` fora da tela do caixa ou sem cliente. |
| `Order* take_order()` | `robot.take_order()` | — | Aceita o pedido. Retorna `nullptr` se o robô não está junto à tela do caixa ou ninguém aguarda. |
| `bool is_at_bag() const` | `robot.is_at_bag()` | code.api.register | Verifica posição e orientação diante da sacola. |
| `bool put_in_bag(Product product)` | `robot.put_in_bag(product)` | — | Embala uma unidade. Retorna false fora da posição, sem o item em mãos ou se o pedido não precisa dele. |

## Store

[[Métodos da loja]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `int get_width() const` | `store.get_width()` | code.api.map | Largura em células. |
| `int get_height() const` | `store.get_height()` | code.api.map | Profundidade em células. |
| `bool is_free(int x, int y) const` | `store.is_free(x, y)` | code.api.search | Indica se a célula existe e está livre. |
| `Entity get_entity(int x, int y) const` | `store.get_entity(x, y)` | code.api.map | Entidade na célula ou `Entity::None` se vazia ou fora do mapa. |
| `Cell* get_cashier_cell(int x, int y) const` | `store.get_cashier_cell(x, y)` | code.api.map | Posição atrás da tela. Retorna `nullptr` se não for caixa ou a posição estiver obstruída. |
| `Cell* get_packer_cell(int x, int y) const` | `store.get_packer_cell(x, y)` | code.api.map | Posição atrás da sacola. Retorna `nullptr` se não for caixa ou a posição estiver obstruída. |
| `Direction get_register_side(int x, int y) const` | `store.get_register_side(x, y)` | code.api.map | Direção para atender e embalar. Retorna `Direction::None` se não for caixa. |
| `int get_register_number(int x, int y) const` | `store.get_register_number(x, y)` | code.api.map | Ao instalar o caixa, recebe o menor número livre de 1 a 5. O número acompanha o caixa quando ele muda de lugar. Zero se não for caixa. |
| `int get_stock(int x, int y) const` | `store.get_stock(x, y)` | code.api.search ³ | Consulta remota do estoque. Zero sem mercadoria ou fora do mapa. |
| `Cell* find(Entity entity) const` | `store.find(entity)` | code.api.search | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna `nullptr` se ausente. |
| `std::vector<Cell*> find_all(Entity entity) const` | `store.find_all(entity)` | code.api.search | Percorre as linhas em ordem crescente de y, da esquerda para a direita e inclui todas as células, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `std::vector<Direction> get_pickup_directions(int x, int y, Product product) const` | `store.get_pickup_directions(x, y, product)` | code.api.search | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `int get_hour() const` | `store.get_hour()` | code.api.clock | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `int get_minute() const` | `store.get_minute()` | code.api.clock | Minuto de 0 a 59. |
| `int get_day() const` | `store.get_day()` | code.api.clock | Dia da partida, a partir de 1. |
| `Season get_season() const` | `store.get_season()` | code.api.season | Estação atual. Cada estação dura 10 dias. |
| `Customer* get_waiting_customer() const` | `store.get_waiting_customer()` | store.patience | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna `nullptr` se ninguém aguarda. |
| `int get_money() const` | `store.get_money()` | code.api.truck ² | Saldo da loja. |
| `int get_buy_price(Product product) const` | `store.get_buy_price(product)` | code.api.truck ¹ | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `int get_truck_capacity() const` | `store.get_truck_capacity()` | code.api.truck ¹ | Máximo de unidades por entrega. |
| `bool call_delivery(const std::vector<Product>& goods)` | `store.call_delivery(goods)` | — ¹ | Solicita uma unidade por entrada e debita imediatamente. Retorna false com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. Cada unidade fora da estação gera multa de $10 e fica fora da entrega. |
| `int get_remaining(Product product) const` | `store.get_remaining(product)` | — ¹ | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `bool is_truck_here() const` | `store.is_truck_here()` | code.api.truck ¹ | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `bool is_truck_away() const` | `store.is_truck_away()` | code.api.truck ¹ | Indica se o caminhão está disponível para outra entrega. |
| `int get_garage_x() const` | `store.get_garage_x()` | code.api.truck ¹ | Coluna de coleta na garagem. Se uma das duas células junto à porta estiver obstruída, indica a outra. |
| `int get_garage_y() const` | `store.get_garage_y()` | code.api.truck ¹ | Linha da mesma posição de acesso. |
| `Direction get_garage_side() const` | `store.get_garage_side()` | code.api.truck ¹ | Direção para olhar para o portão. |
| `bool send_truck_away()` | `store.send_truck_away()` | — ¹ | Dispensa o caminhão e reembolsa a carga restante. O caminhão vazio sai sozinho. Retorna false se ele não estiver na garagem. |

## Order

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `std::vector<Product> get_products() const` | `order->get_products()` | — | Produtos distintos na ordem em que o cliente os pediu. |
| `int get_count(Product product) const` | `order->get_count(product)` | — | Quantidade solicitada desse produto. Zero se estiver ausente. |
| `int get_remaining(Product product) const` | `order->get_remaining(product)` | — | Quantidade desse produto que ainda falta embalar. |
| `int get_total() const` | `order->get_total()` | — | Total de unidades do pedido. |
| `bool is_done() const` | `order->is_done()` | — | Indica se tudo foi embalado. O cliente então paga e sai. |
| `bool remove(Product product)` | `order->remove(product)` | — | Cancela todas as unidades ainda não embaladas desse produto. O cliente paga pelas já embaladas. Retorna false se nada mudou. |
| `bool remove_remaining()` | `order->remove_remaining()` | — | Cancela tudo que falta embalar. Retorna false se nada mudou. O cliente paga pelo que já está na sacola. |

## Customer

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `bool is_adult() const` | `customer->is_adult()` | code.api.register | Indica se o cliente é adulto. Vender itens 18+ a crianças custa $150 por unidade na sacola. |
| `int get_patience() const` | `customer->get_patience()` | store.patience | Segundos até desistir. O contador para quando o pedido é aceito. |

## Shelf

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `Product get_product() const` | `shelf->get_product()` | code.api.shelves ¹ | Produto aceito pelo expositor. |
| `int get_count() const` | `shelf->get_count()` | code.api.shelves ¹ | Estoque atual. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `int get_capacity() const` | `shelf->get_capacity()` | code.api.shelves ¹ | Capacidade máxima do expositor. |
| `bool is_full() const` | `shelf->is_full()` | code.api.shelves ¹ | Indica se está cheio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |
| `bool is_empty() const` | `shelf->is_empty()` | code.api.shelves ¹ | Indica se está vazio. Exige que o robô esteja diante deste expositor, olhando para ele. Fora de posição, a consulta causa erro. |

## Cell

[[Pedidos, clientes, expositores e células]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `int get_x() const` | `cell->get_x()` | code.api.map | Coordenada horizontal da célula. |
| `int get_y() const` | `cell->get_y()` | code.api.map | Coordenada vertical da célula. |
| `bool equals(const Cell* other) const` | `cell->equals(other)` | code.api.map | Compara as coordenadas de duas células. |

## Product

[[Produtos]]

| Assinatura | Chamada | Acesso | Comportamento |
|---|---|---|---|
| `bool is_alcohol(Product product)` | `is_alcohol(product)` | AdultGoods | Cerveja, vinho, uísque e conhaque. Venda restrita das 22h até antes das 6h. |
| `bool is_adults_only(Product product)` | `is_adults_only(product)` | AdultGoods | Bebidas alcoólicas e cigarros. |
| `bool is_premium(Product product)` | `is_premium(product)` | IsPremium | Bife e trufa. |
| `bool is_vending(Product product)` | `is_vending(product)` | IsVending | Chocolate, pipoca e café. O cliente compra na máquina, fora do pedido do caixa. |
| `bool is_infinite(Product product)` | `is_infinite(product)` | IsInfinite | Café dispensa reposição. |
| `bool is_elite(Product product)` | `is_elite(product)` | IsElite | Caviar e lagosta. |
| `int get_price(Product product)` | `get_price(product)` | — | Preço-base antes do multiplicador de receita. Para reposição, use o preço de compra da loja. |
| `std::string get_name(Product product)` | `get_name(product)` | — | Nome no idioma do jogo. |
| `Entity get_rack(Product product)` | `get_rack(product)` | — | Tipo de expositor desse produto. |
| `Season get_season(Product product)` | `get_season(product)` | Seasons | Estação exigida ou `Season::None` para produtos disponíveis o ano todo. |
| `bool is_in_season(Product product)` | `is_in_season(product)` | Seasons | Indica se a entrega pode trazer o produto agora. Fora da estação, a loja paga $10 por unidade e o caminhão não traz o item. |

## Origem

CppGame.TypeOf, ReferenceCatalog.CppDeclaration, CppType, CppProductTypeText e CppLanguagePages.RobotList. Consulte [[Fontes do jogo|Referência do jogo]] para identificar os arquivos e [[API do Code Market]] para os critérios de interpretação.
