# Referência do jogo

Veja o [[Catálogo de melhorias]] para a inspeção de `UpgradeCatalog`, das funções de preço e da seleção dos ícones das três abas.

## Fontes disponíveis

- O Code Market traz uma referência dentro do jogo, adaptada à linguagem. [Notas da atualização 1.1](https://steamdb.info/patchnotes/26815548/)
- O catálogo comunitário Java indica que foi extraído da build `26723545`, de 17 de novembro de 2026. Serve para estudar o formato dos dados. A build pública de 15 de dezembro é `27403567`. [Catálogo Java](https://github.com/AlexDGr8r/code-market-game-java#whats-in-the-api) · [Build de novembro](https://steamdb.info/patchnotes/26723545/) · [Build de dezembro](https://steamdb.info/patchnotes/27403567/)
- O jogo base oferece C#, Java, Python, JavaScript e C++. O DLC *More Languages* acrescenta PHP, Rust e Go. [Página do jogo](https://store.steampowered.com/app/5451260/Code_Market/?l=brazilian) · [Notas do DLC](https://steamdb.info/patchnotes/27403567/)
- A extensão comunitária CMIDE-VSCode consulta a referência e os desbloqueios para C# e Java por meio de uma integração com o jogo. [CMIDE-VSCode](https://github.com/CodeMarketModding/CMIDE-VSCode)

## Dados a confirmar

- Build instalada e origem da referência de cada linguagem. Registrar onde ficam os dados e quais campos representam assinatura, descrição, retorno e pré-requisito.
- Comparar [[API CSharp detalhada|API CSharp]] com a página de ajuda e registrar eventuais diferenças de assinatura e disponibilidade.
- Comparar a [[Árvore de habilidades|Árvore de habilidades e progressão]] transcrita da captura com a tela em C#. A captura mostra `if (x)` sem um nó separado para `else`. Em um mundo C# novo no modo Clássico, confira os pré-requisitos de `if`, `else` e `for` e verifique se `if` também libera `else`. [CODE-5](https://wgottschaltprojects.atlassian.net/browse/CODE-5)

## Inspeção local

Inspeção estática em 15/12/2026, sem executar o jogo. Em `Game/Game Files/Managed/`, há `JavaMarket.dll` e oito DLLs específicas de linguagem, incluindo `JavaMarket.CSharp.dll`. A versão de assembly da DLL principal é `0.0.0.0`. A build instalada segue desconhecida.

Observado em `JavaMarket.dll`:

- `JavaMarket.Scripting.ApiMethod` expõe `Owner`, `Name`, `Returns`, `Parameters`, `Signature`, `Description` e `Kind`.
- `JavaMarket.App.ReferenceCatalog` contém métodos como `InCSharp`, `CSharpPage`, `Signature` e `CardNames`.
- `JavaMarket.App.ReferenceEntry` contém `Feature` opcional, `Opens` e `TextFor`. Os dois últimos recebem o progresso da referência. Ainda falta confirmar a relação com as cartas.
- O exemplo `Order order = robot.TakeOrder();` confirma a forma de chamada usada no script. O script também trata o retorno nulo.

Os cadastros foram localizados em `RobotCommands`, `StoreCommands`, `OrderCommands`, `CustomerCommands`, `ShelfCommands`, `CellCommands` e `GameScripting.ProductMethods`. Veja [[API do Code Market]]. O registro de `takeOrder` indica retorno `Order` sem parâmetros e prevê `null` fora da posição da tela do caixa ou sem cliente aguardando. Confira a assinatura e essas condições na referência C# do jogo. [CODE-4](https://wgottschaltprojects.atlassian.net/browse/CODE-4)

## Inspeção de 16/12/2026

Os arquivos estão em `Game/Game Files/`. A leitura estática usou os metadados e as instruções IL das DLLs gerenciadas, sem carregar o jogo. A identificação abaixo permite saber se outra instalação usa os mesmos arquivos.

| Evidência | Valor observado |
|---|---|
| `boot.config`, campo `build-guid` | `98c0737cc641494080a6c1ab22914060` |
| SHA-256 de `Managed/JavaMarket.dll` | `95321FC7D8A44CE26B6CAE39D7E75DF3670E442A222991F54B407EDA7B4F3BFC` |
| `globalgamemanagers`, versão da Unity | `6000.3.26f1` |
| `MainMenu.NewsVersion` e `MainMenu.NewsMark` | `1.6`, usado no aviso de novidades |
| Build Steam instalada | Pendente de confirmação |

### Como reconstruir a referência

1. Na DLL principal, os inicializadores de `RobotCommands`, `StoreCommands`, `OrderCommands`, `CustomerCommands`, `ShelfCommands` e `CellCommands` reúnem 70 registros. `GameScripting.ProductMethods` acrescenta 11 operações. Os parâmetros vêm dos grupos de `RobotParameter` de cada tipo.
2. `ReferenceCatalog.MethodPage` usa `ApiMethod.Signature` e `ExampleFor`. Os adaptadores de [[Guia das linguagens|Linguagens do jogo]] convertem o texto e os tipos. Páginas próprias complementam a assinatura, por exemplo a comparação de células e a diferença entre a carga e a lista persistente.
3. Os nomes foram derivados das rotinas de cada adaptador e dos auxiliares como `CppNames.Snake`, `PyNames.Snake`, `GoNames.Exported` e `RustApiNames.Method`. As oito DLLs de linguagem acompanham a principal. `Game/C#/main.cs`, `Game/Go/main.go` e `Game/PHP/main.php` dão exemplos de uso local.
4. `GameScripting.Enums` fornece os grupos de [[Constantes|Constantes da API]]. `UpgradeCatalog.CardFor`, `MethodOpen` e `ReferenceCatalog.ProductMethodOpen` explicam os [[Cartas da API|Desbloqueios da API]].

**Observado** — Os registros, os textos específicos de ajuda, os conversores e os identificadores de cartas estão nos arquivos locais. Os exemplos em scripts indicam uso.

**Derivado** — As assinaturas e chamadas no vault combinam esses registros com as regras de conversão. Em PHP e Python, por exemplo, a assinatura inclui informação de tipo útil para o editor. A coluna de chamada mostra o que inserir.

**A confirmar** — Conferir o texto final da ajuda, o comportamento durante a execução e a liberação por mundo. Registrar a linguagem, a build e o modo para cada divergência. [Pesquisa por linguagem](https://wgottschaltprojects.atlassian.net/browse/CODE-2)
