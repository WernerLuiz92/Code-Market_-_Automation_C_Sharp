# Movimentos e mapa

[[API do Code Market]] · [[Métodos do robô]] · [[Métodos da loja]]

## Um passo de cada vez

Em 17/12/2026, ajustamos `Navigation.GoTo` para tentar X, depois Y e repetir X apenas se a primeira tentativa falhou e Y chegou ao destino. O script detecta bloqueio quando a coordenada permanece igual após um passo. Falta validar no jogo. Versão da sessão não informada.

`GameScripting.ToVector` associa UP, DOWN, LEFT e RIGHT aos vetores de direção da Unity. No script C# aparecem `Direction.Up`, `Direction.Down`, `Direction.Left` e `Direction.Right`. Os exemplos locais da DLL também mostram `Move`, `CanMove`, `Turn`, `GetX`, `GetY` e `IsFacing`.

```csharp
if (robot.CanMove(Direction.Up)) {
    robot.Move(Direction.Up);
}
robot.Turn(Direction.Right);
```

O exemplo tenta um passo e termina olhando à direita. Para saber se o passo ocorreu, use o retorno de `Move`. A consulta anterior não garante que a célula continuará livre. `Look` consulta a vizinha na direção informada. `IsFacing` verifica a entidade à frente.

## Escolha da posição

| Destino | Onde ficar | Para onde olhar |
|---|---|---|
| Tela do caixa | `store.GetCashierCell(x, y)` | `store.GetRegisterSide(x, y)` |
| Sacola | `store.GetPackerCell(x, y)` | Mesma direção da tela |
| Garagem | `store.GetGarageX()` e `store.GetGarageY()` | `store.GetGarageSide()` |
| Mesa | Célula vizinha acessível | Em direção à mesa |
| Prateleira ou geladeira | Na frente do móvel | Em direção ao móvel |

As chamadas da tabela são adaptações para C#. Para o caixa, passe as coordenadas do móvel, não as do robô. Para coleta, `store.GetPickupDirections(x, y, product)` recebe a posição candidata do robô e pode devolver uma lista vazia. Confirme a posição com `robot.IsAtPickup()`.

## Mapa

- Os limites são `0 ≤ x < largura` e `0 ≤ y < profundidade`. A origem visual e o sentido de crescimento de y ainda precisam ser conferidos na tela.
- A busca por entidade percorre y em ordem crescente e cada linha da esquerda para a direita. Um móvel pode ocupar duas células. A tela é `REGISTER` e a sacola é `BAG` no cadastro comum.
- Além dos expositores em [[Produtos]], `StoreObjectType` contém `Register`, `Plant`, `Boxes`, `Flower`, `SignBoard`, `PalmTree`, `FanPalm`, `Monstera`, `Dracaena`, `ChristmasTree`, `Aquarium`, `WaterCooler`, `Balloons`, `FortuneWheel` e `Daisies`. A disponibilidade de cada constante em C# precisa de confirmação.
- Em `Game/C#/main.cs`, o robô atende em (5, 2) olhando para baixo, embala em (6, 2) olhando para baixo e acessa a garagem em (7, 3) olhando para a direita. Essas posições pertencem àquela partida. `Spot` e `GoTo` são auxiliares da gameplay e não constam de `RobotCommands`.
