# API do Code Market

Referência para o IntelliSense da [[Primeira extensão|Extensão do VS Code]]. Levantamento de 15 e 16/12/2026 a partir das DLLs locais e de `Game/C#/main.cs`. Build instalada desconhecida. A versão de assembly `0.0.0.0` não identifica a build.

## Assinaturas por linguagem

[[API Java|Java]] · [[API CSharp detalhada|C#]] · [[API Cpp|C++]] · [[API Python|Python]] · [[API JavaScript|JavaScript]] · [[API PHP|PHP]] · [[API Rust|Rust]] · [[API Go|Go]]

Cada nota cobre 25 operações de Robot, 28 de Store, 7 de Order, 2 de Customer, 5 de Shelf, 3 de Cell e 11 de Product. São 81 operações comuns e 648 assinaturas reconstruídas. A cobertura se limita à API de gameplay desses sete tipos. Recursos da biblioteca padrão de cada linguagem seguem um catálogo próprio no jogo.

## Onde consultar

| Nota | Cobertura |
|---|---|
| [[Guia das linguagens\|Linguagens do jogo]] | 8 linguagens, DLLs e conversores |
| [[Constantes\|Constantes da API]] | 4 direções, 45 entidades, 29 produtos e 4 estações |
| [[Cartas da API\|Desbloqueios da API]] | Cartas por método e tipo, filtros de produto e exceções do modo Endless |
| [[Métodos do robô]] | 25 métodos de Robot para movimentação, carga e atendimento |
| [[Métodos da loja]] | 28 métodos de Store para mapa, caixa, tempo e entregas |
| [[Pedidos, clientes, expositores e células]] | 7 de Order, 2 de Customer, 5 de Shelf e 3 de Cell |
| [[Produtos]] | 11 métodos de Product e 29 produtos com preço-base, expositor e estação |
| [[Movimentos e mapa]] | Direções, coordenadas e pontos de interação |
| [[Árvore de habilidades\|Árvore de habilidades e progressão]] | Cartas, custos e possíveis pré-requisitos |
| [[Fontes do jogo\|Referência do jogo]] | Fontes e histórico da inspeção |

## Como interpretar os 81 métodos

A inspeção estática identificou nomes, retornos, grupos de parâmetros e descrições nos registros comuns. As descrições em português resumem as regras encontradas. Os exemplos não foram executados. A presença de um método no cadastro não garante acesso no mundo atual.

Para consultar a origem no Windows, abra `Game/Game Files/Managed/JavaMarket.dll` no [ILSpy](https://github.com/icsharpcode/ILSpy). Em `JavaMarket.Scripting`, procure as classes terminadas em `Commands` e o campo `Methods`. Para produtos, consulte `GameScripting.ProductMethods` e `JavaMarket.World.ProductCatalog`. Para a referência por linguagem, veja `JavaMarket.App.ReferenceCatalog`.

## Decisões propostas para o IntelliSense

1. Usar `ReferenceCatalog.MethodId` como chave de origem para os 70 métodos de objetos. Ele concatena o receptor, um ponto e o nome original. Para as 11 operações de produto, adotar `product.nome` como convenção da extensão. Preservar a lista de parâmetros na assinatura. `Store.getRemaining` trata da entrega e `Order.getRemaining` trata da sacola.
2. Propagar o retorno para completar chamadas encadeadas. Em `robot.GetShelf().IsEmpty()`, o receptor de `IsEmpty` é `Shelf`. Avisar que `GetShelf()` pode retornar `null`.
3. Separar retorno nulo, retorno falso e erro que interrompe o programa. Em `PutOnShelf`, expositor cheio e expositor incompatível têm consequências diferentes.
4. Oferecer constantes conforme o parâmetro. `Move` recebe `Direction`, `Pick` recebe `Product` e `IsFacing` recebe `Entity`.
5. Manter a evidência por linguagem e o requisito de habilidade em campos distintos. Só emitir aviso de bloqueio quando o requisito estiver confirmado.

## Ações e retornos

O campo `Kind` distingue ações e consultas. As dez ações são `robot.move`, `robot.turn`, `robot.pick`, `robot.putOnShelf`, `robot.takeOrder`, `robot.putInBag`, `store.callDelivery`, `store.sendTruckAway`, `order.remove` e `order.removeRemaining`. Há 60 consultas nos mesmos seis tipos. As 11 operações de `Product` têm cadastro separado.

Onze descrições admitem ausência de resultado. Em Robot são `look`, `getShelf`, `getCustomer` e `takeOrder`. Em Store são `getEntity`, `getCashierCell`, `getPackerCell`, `getRegisterSide`, `find` e `getWaitingCustomer`. Em Product é `getSeason`. A assinatura pode omitir essa condição, especialmente em Java e C#. Consulte a descrição antes de sugerir encadeamento direto.

## Próxima conferência

Na ajuda C#, confira primeiro `robot.TakeOrder()`, `Cell.Equals`, `Product.Icecream` e `Product.Eastercake`. Compare a assinatura, a descrição e o requisito com [[API CSharp detalhada|API CSharp]] e registre a build. [CODE-4](https://wgottschaltprojects.atlassian.net/browse/CODE-4)
