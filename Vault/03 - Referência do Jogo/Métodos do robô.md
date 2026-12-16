# Métodos do robô

[[API do Code Market]] · [[Movimentos e mapa]] · [[Produtos]]

Os registros vêm de `JavaMarket.Scripting` em `JavaMarket.dll`. A coluna C# adapta os tipos e a grafia. **Uso** indica uma chamada encontrada em `Game/C#/main.cs`. **Derivada** indica a grafia reconstruída a partir do adaptador. Veja [[API CSharp detalhada|API CSharp]] e [[Cartas da API|Desbloqueios da API]]. Os retornos e comportamentos vêm do cadastro comum.

## Robot

Fonte local em `RobotCommands`. Use `robot` como objeto global.

| Cadastro       | Assinatura C#                       | Evidência C# | Comportamento                                                                                                                                               |
| -------------- | ----------------------------------- | ------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `move`         | `bool Move(Direction direction)`    | Derivada     | Tenta avançar uma célula. Retorna false com o caminho bloqueado.                                                                                            |
| `turn`         | `void Turn(Direction direction)`    | Derivada     | Vira na direção indicada sem mudar de célula.                                                                                                               |
| `getX`         | `int GetX()`                        | Derivada     | Coluna atual.                                                                                                                                               |
| `getY`         | `int GetY()`                        | Derivada     | Linha atual.                                                                                                                                                |
| `getFacing`    | `Direction GetFacing()`             | Derivada     | Direção para a qual o robô olha.                                                                                                                            |
| `getNumber`    | `int GetNumber()`                   | Derivada     | Identificador do robô que executa o script, começando em 1.                                                                                                 |
| `canMove`      | `bool CanMove(Direction direction)` | Derivada     | Verifica se existe uma célula livre nessa direção, sem cliente ou outro robô.                                                                               |
| `look`         | `Entity? Look(Direction direction)` | Derivada     | Consulta a célula vizinha nessa direção. Retorna null se não houver entidade.                                                                               |
| `isFacing`     | `bool IsFacing(Entity entity)`      | Derivada     | Verifica se a entidade está imediatamente à frente.                                                                                                         |
| `pick`         | `bool Pick(Product product)`        | Uso          | Pega uma unidade no expositor ou caminhão. Retorna false se faltar o produto ou espaço nas mãos.                                                            |
| `getLoad`      | `int GetLoad()`                     | Uso          | Número de unidades nas mãos.                                                                                                                                |
| `getCapacity`  | `int GetCapacity()`                 | Uso          | Limite de carga, ampliável por melhorias.                                                                                                                   |
| `has`          | `bool Has(Product product)`         | Derivada     | Verifica se carrega pelo menos uma unidade.                                                                                                                 |
| `getCarried`   | `List<Product> GetCarried()`        | Derivada     | Cópia da carga na ordem de coleta, com repetições. Vem vazia se o robô estiver de mãos vazias. Alterar a lista não muda a carga.                            |
| `getList`      | `List<Product> GetList()`           | Uso          | Lista editável do robô, persistente entre execuções e salva com a partida.                                                                                  |
| `isAtPickup`   | `bool IsAtPickup()`                 | Derivada     | Verifica se o robô está virado para o expositor em uma posição de coleta. Mesas permitem qualquer lado adjacente. Prateleiras e geladeiras exigem a frente. |
| `getShelf`     | `Shelf GetShelf()`                  | Uso          | Expositor à frente ou null quando não há um.                                                                                                                |
| `putOnShelf`   | `bool PutOnShelf(Product product)`  | Uso          | Repõe uma unidade. Retorna false sem o produto em mãos ou com expositor cheio. Sem expositor ou com tipo incompatível, o programa para com erro.            |
| `isAtTruck`    | `bool IsAtTruck()`                  | Derivada     | Confirma posição diante do portão e caminhão aberto para coleta.                                                                                            |
| `getDelivery`  | `List<Product> GetDelivery()`       | Derivada     | Uma entrada por unidade restante no caminhão. Lista vazia fora da posição de coleta.                                                                        |
| `isAtRegister` | `bool IsAtRegister()`               | Derivada     | Verifica posição e orientação diante da tela do caixa.                                                                                                      |
| `getCustomer`  | `Customer GetCustomer()`            | Uso          | Cliente aguardando ou null fora da tela do caixa ou sem cliente.                                                                                            |
| `takeOrder`    | `Order TakeOrder()`                 | Uso          | Aceita o pedido. Retorna null se o robô não está junto à tela do caixa ou ninguém aguarda.                                                                  |
| `isAtBag`      | `bool IsAtBag()`                    | Derivada     | Verifica posição e orientação diante da sacola.                                                                                                             |
| `putInBag`     | `bool PutInBag(Product product)`    | Uso          | Embala uma unidade. Retorna false fora da posição, sem o item em mãos ou se o pedido não precisa dele.                                                      |

## Atendimento em C#

```csharp
Order order = robot.TakeOrder();
if (order != null) {
    Customer customer = robot.GetCustomer();
    if (customer != null && !customer.IsAdult()) {
        order.Remove(Product.Beer);
        order.Remove(Product.Cigarettes);
    }
}
```

Exemplo parcial. Para abranger todos os itens restritos, consulte [[Produtos]]. Antes de embalar, vá da tela à posição da sacola.
