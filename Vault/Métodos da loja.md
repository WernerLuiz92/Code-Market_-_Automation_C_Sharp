# Métodos da loja

[[API do Code Market]] · [[Movimentos e mapa]] · [[Produtos]]

Os registros vêm de `JavaMarket.Scripting` em `JavaMarket.dll`. A coluna C# adapta os tipos e a grafia. **Uso** indica uma chamada encontrada em `Game/C#/main.cs`. **Proposta** indica uma conversão ainda a conferir no jogo. Os retornos e comportamentos vêm do cadastro comum.

## Store

Fonte local em `StoreCommands`. Use `store` como objeto global.

| Cadastro | Assinatura C# | Evidência C# | Comportamento |
|---|---|---|---|
| `getWidth` | `int GetWidth()` | Proposta | Largura em células. |
| `getHeight` | `int GetHeight()` | Proposta | Profundidade em células. |
| `isFree` | `bool IsFree(int x, int y)` | Proposta | Indica se a célula existe e está livre. |
| `getEntity` | `Entity GetEntity(int x, int y)` | Proposta | Entidade na célula ou null se vazia ou fora do mapa. |
| `getCashierCell` | `Cell GetCashierCell(int x, int y)` | Proposta | Posição atrás da tela. Retorna null se não for caixa ou a posição estiver obstruída. |
| `getPackerCell` | `Cell GetPackerCell(int x, int y)` | Proposta | Posição atrás da sacola. Retorna null se não for caixa ou a posição estiver obstruída. |
| `getRegisterSide` | `Direction GetRegisterSide(int x, int y)` | Proposta | Direção para atender e embalar. Retorna null se não for caixa. |
| `getRegisterNumber` | `int GetRegisterNumber(int x, int y)` | Proposta | Número de 1 a 5, mantido ao mover o caixa. Zero se não for caixa. |
| `getStock` | `int GetStock(int x, int y)` | Proposta | Estoque remoto. Zero sem mercadoria ou fora do mapa. A descrição de Shelf menciona a habilidade Busca. |
| `find` | `Cell Find(Entity entity)` | Proposta | Primeira ocorrência em ordem crescente de y, da esquerda para a direita. Retorna null se ausente. |
| `findAll` | `List<Cell> FindAll(Entity entity)` | Proposta | Todas as células na mesma ordem, inclusive as duas de um expositor duplo. Tela e sacola são entidades distintas. |
| `getPickupDirections` | `List<Direction> GetPickupDirections(int x, int y, Product product)` | Proposta | Direções para pegar o produto a partir dessa posição. Lista vazia se não houver acesso. |
| `getHour` | `int GetHour()` | Uso | Hora de 0 a 23. Um dia dura 10 minutos reais. |
| `getMinute` | `int GetMinute()` | Proposta | Minuto de 0 a 59. |
| `getDay` | `int GetDay()` | Proposta | Dia da partida, a partir de 1. |
| `getSeason` | `Season GetSeason()` | Proposta | Estação atual. Cada estação dura 10 dias. |
| `getWaitingCustomer` | `Customer GetWaitingCustomer()` | Proposta | Cliente com menos tempo restante entre os pedidos ainda não aceitos. Retorna null se ninguém aguarda. |
| `getMoney` | `int GetMoney()` | Proposta | Saldo da loja. |
| `getBuyPrice` | `int GetBuyPrice(Product product)` | Proposta | Custo unitário de reposição. Parte da metade do preço e pode cair com desconto. |
| `getTruckCapacity` | `int GetTruckCapacity()` | Proposta | Máximo de unidades por entrega. |
| `callDelivery` | `bool CallDelivery(List<Product> goods)` | Uso | Solicita uma unidade por entrada e debita imediatamente. Retorna false com caminhão ocupado, lista vazia ou saldo insuficiente. Exceder a capacidade causa erro. |
| `getRemaining` | `int GetRemaining(Product product)` | Uso | Unidades ainda não descarregadas desse produto, inclusive em trânsito. Zero sem entrega pendente. |
| `isTruckHere` | `bool IsTruckHere()` | Proposta | Indica chegada à garagem. A porta pode ainda estar abrindo. |
| `isTruckAway` | `bool IsTruckAway()` | Proposta | Indica se o caminhão está disponível para outra entrega. |
| `getGarageX` | `int GetGarageX()` | Proposta | Coluna de acesso ao portão. Considera obstruções. |
| `getGarageY` | `int GetGarageY()` | Proposta | Linha da mesma posição de acesso. |
| `getGarageSide` | `Direction GetGarageSide()` | Proposta | Direção para olhar para o portão. |
| `sendTruckAway` | `bool SendTruckAway()` | Proposta | Dispensa o caminhão e reembolsa a carga restante. Retorna false se ele não estiver na garagem. |

## Entrega

Consulte a capacidade e o saldo antes de chamar o caminhão. Itens fora da estação não chegam e custam $10 de multa por unidade. Quando o caminhão chegar, confira `robot.IsAtTruck()` antes de pegar a carga.

`store.GetRemaining(product)` conta o que falta descarregar. `order.GetRemaining(product)` conta o que falta embalar. O IntelliSense precisa considerar o tipo à esquerda do ponto.
