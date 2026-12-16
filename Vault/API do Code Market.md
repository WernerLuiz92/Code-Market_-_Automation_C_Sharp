# API do Code Market

Referência para o IntelliSense da [[Extensão do VS Code]]. Levantamento de 15/12/2026 a partir das DLLs locais e de `Game/C#/main.cs`. Build instalada desconhecida. A versão de assembly `0.0.0.0` não identifica a build.

## Onde consultar

| Nota | Cobertura |
|---|---|
| [[Linguagens do jogo]] | 8 linguagens, DLLs e conversores |
| [[Métodos do robô]] | 25 métodos de Robot para movimentação, carga e atendimento |
| [[Métodos da loja]] | 28 métodos de Store para mapa, caixa, tempo e entregas |
| [[Pedidos, clientes, expositores e células]] | 7 de Order, 2 de Customer, 5 de Shelf e 3 de Cell |
| [[Produtos]] | 11 métodos de Product e 29 produtos com preço-base, expositor e estação |
| [[Movimentos e mapa]] | Direções, coordenadas e pontos de interação |
| [[Árvore de habilidades e progressão]] | Cartas, custos e possíveis pré-requisitos |
| [[Referência do jogo]] | Fontes e histórico da inspeção |

## Como interpretar os 81 métodos

A inspeção estática identificou nomes, retornos, grupos de parâmetros e descrições nos registros comuns. As descrições em português resumem as regras encontradas. Os exemplos não foram executados. A presença de um método no cadastro não garante acesso no mundo atual.

Para consultar a origem no Windows, abra `Game/Game Files/Managed/JavaMarket.dll` no [ILSpy](https://github.com/icsharpcode/ILSpy). Em `JavaMarket.Scripting`, procure as classes terminadas em `Commands` e o campo `Methods`. Para produtos, consulte `GameScripting.ProductMethods` e `JavaMarket.World.ProductCatalog`. Para a referência por linguagem, veja `JavaMarket.App.ReferenceCatalog`.

## Decisões propostas para o IntelliSense

1. Identificar cada chamada pelo tipo, nome e parâmetros. `Store.getRemaining` trata da entrega e `Order.getRemaining` trata da sacola.
2. Propagar o retorno para completar chamadas encadeadas. Em `robot.GetShelf().IsEmpty()`, o receptor de `IsEmpty` é `Shelf`. Avisar que `GetShelf()` pode retornar `null`.
3. Separar retorno nulo, retorno falso e erro que interrompe o programa. Em `PutOnShelf`, expositor cheio e expositor incompatível têm consequências diferentes.
4. Oferecer constantes conforme o parâmetro. `Move` recebe `Direction`, `Pick` recebe `Product` e `IsFacing` recebe `Entity`.
5. Manter a evidência por linguagem e o requisito de habilidade em campos distintos. Só emitir aviso de bloqueio quando o requisito estiver confirmado.

## Próxima conferência

O catálogo inicial em `Extension/src/catalogs/csharp.js` tem nove métodos. Priorizar a comparação da referência C# com as chamadas já presentes no script, como `GetShelf`, `IsEmpty`, `GetList`, `PutInBag`, `PutOnShelf`, `Remove` e `store.GetRemaining`. Conferir também nomes de parâmetros, constantes compostas e a disponibilidade de `Cell.Equals`.
