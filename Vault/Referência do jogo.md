# Referência do jogo

## Fontes disponíveis

- O Code Market traz uma referência dentro do jogo, adaptada à linguagem. [Notas da atualização 1.1](https://steamdb.info/patchnotes/26815548/)
- O catálogo comunitário Java indica que foi extraído da build `26723545`, de 17 de novembro de 2026. Serve para estudar o formato dos dados. A build pública de 15 de dezembro é `27403567`. [Catálogo Java](https://github.com/AlexDGr8r/code-market-game-java#whats-in-the-api) · [Build de novembro](https://steamdb.info/patchnotes/26723545/) · [Build de dezembro](https://steamdb.info/patchnotes/27403567/)
- O jogo base oferece C#, Java, Python, JavaScript e C++. O DLC *More Languages* acrescenta PHP, Rust e Go. [Página do jogo](https://store.steampowered.com/app/5451260/Code_Market/?l=brazilian) · [Notas do DLC](https://steamdb.info/patchnotes/27403567/)
- A extensão comunitária CMIDE-VSCode consulta a referência e os desbloqueios para C# e Java por meio de uma integração com o jogo. [CMIDE-VSCode](https://github.com/CodeMarketModding/CMIDE-VSCode)

## Dados a confirmar

- Build instalada e origem da referência de cada linguagem. Registrar onde ficam os dados e quais campos representam assinatura, descrição, retorno e pré-requisito.
- Conferir no jogo as adaptações C# marcadas como propostas na [[API do Code Market]].
- Comparar a [[Árvore de habilidades e progressão]] transcrita da captura com a tela em C#. A captura mostra `if (x)` sem um nó separado para `else`. Em um mundo C# novo no modo Clássico, confira os pré-requisitos de `if`, `else` e `for` e verifique se `if` também libera `else`. [CODE-5](https://wgottschaltprojects.atlassian.net/browse/CODE-5)

## Inspeção local

Inspeção estática em 15/12/2026, sem executar o jogo. Em `Game/Game Files/Managed/`, há `JavaMarket.dll` e oito DLLs específicas de linguagem, incluindo `JavaMarket.CSharp.dll`. A versão de assembly da DLL principal é `0.0.0.0`. A build instalada segue desconhecida.

Observado em `JavaMarket.dll`:

- `JavaMarket.Scripting.ApiMethod` expõe `Owner`, `Name`, `Returns`, `Parameters`, `Signature`, `Description` e `Kind`.
- `JavaMarket.App.ReferenceCatalog` contém métodos como `InCSharp`, `CSharpPage`, `Signature` e `CardNames`.
- `JavaMarket.App.ReferenceEntry` contém `Feature` opcional, `Opens` e `TextFor`. Os dois últimos recebem o progresso da referência. Ainda falta confirmar a relação com as cartas.
- O exemplo `Order order = robot.TakeOrder();` confirma a forma de chamada usada no script. O script também trata o retorno nulo.

Os cadastros foram localizados em `RobotCommands`, `StoreCommands`, `OrderCommands`, `CustomerCommands`, `ShelfCommands`, `CellCommands` e `GameScripting.ProductMethods`. Veja [[API do Code Market]]. O registro de `takeOrder` indica retorno `Order` sem parâmetros e prevê `null` fora da posição da tela do caixa ou sem cliente aguardando. Confira a assinatura e essas condições na referência C# do jogo. [CODE-4](https://wgottschaltprojects.atlassian.net/browse/CODE-4)
