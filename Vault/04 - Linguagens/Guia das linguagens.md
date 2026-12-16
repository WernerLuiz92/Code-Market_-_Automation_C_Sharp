# Linguagens do jogo

[[API do Code Market]] · [[Fontes do jogo|Referência do jogo]]

[[API Java|Java]] · [[API CSharp detalhada|C#]] · [[API Cpp|C++]] · [[API Python|Python]] · [[API JavaScript|JavaScript]] · [[API PHP|PHP]] · [[API Rust|Rust]] · [[API Go|Go]]

As oito opções aparecem em `JavaMarket.Scripting.CodeLanguage`. Cada código corresponde a uma DLL local no padrão `JavaMarket.<código>.dll`. A divisão entre jogo base e DLC segue as fontes da [[Fontes do jogo|Referência do jogo]].

| Linguagem | Acesso | Código | Adaptador em Scripting | Conversão em ReferenceCatalog |
|---|---|---|---|---|
| Java | Base | Java | GameScripting.CreateHost | Cadastro comum |
| C# | Base | CSharp | CsGame | InCSharp |
| C++ | Base | Cpp | CppGame | InCpp |
| Python | Base | Python | PythonGame | InPython |
| JavaScript | Base | JavaScript | JavaScriptGame | InJavaScript |
| PHP | More Languages | Php | PhpGame | InPhp |
| Rust | More Languages | Rust | RustGame | InRust |
| Go | More Languages | Go | GoGame | InGo |

## Da página de ajuda à chamada

Cada nota reúne 81 operações com parâmetros, retorno, exemplo de chamada e requisito. As chamadas usam nomes de variáveis ilustrativos. O tipo do receptor identifica o método mesmo quando a variável muda de nome. Em PHP o prefixo `$` faz parte da expressão. Em C++ as funções de produto recebem o produto como argumento.

| Referência | Aceitar pedido | Consultar estoque | Preço de um produto |
|---|---|---|---|
| [[API Java]] | `robot.takeOrder()` | `store.getStock(x, y)` | `product.getPrice()` |
| [[API CSharp detalhada\|API CSharp]] | `robot.TakeOrder()` | `store.GetStock(x, y)` | `product.GetPrice()` |
| [[API Cpp]] | `robot.take_order()` | `store.get_stock(x, y)` | `get_price(product)` |
| [[API Python]] | `robot.take_order()` | `store.get_stock(x, y)` | `product.get_price()` |
| [[API JavaScript]] | `robot.takeOrder()` | `store.getStock(x, y)` | `product.getPrice()` |
| [[API PHP]] | `$robot->takeOrder()` | `$store->getStock($x, $y)` | `$product->getPrice()` |
| [[API Rust]] | `robot.take_order()` | `store.get_stock(x, y)` | `product.get_price()` |
| [[API Go]] | `robot.TakeOrder()` | `store.GetStock(x, y)` | `product.GetPrice()` |

## Particularidades que afetam o IntelliSense

- **Receptores.** `robot` e `store` são globais. O robô pode fornecer `Order`, `Customer` e `Shelf`. A loja pode fornecer `Cell` ou uma coleção de células. `Shelf.getProduct` leva a `Product`. Complete cada etapa usando o retorno do método anterior e o tratamento de ausência da linguagem.
- **Coleções.** `robot.getList` é a lista persistente do robô. `robot.getCarried` é uma cópia da carga. Em Go a primeira usa `*ProductList` e a segunda `[]Product`. Em Rust são `ProductList` e `Vec<Product>`. Em PHP são `ProductList` e `array`. Em C++ o retorno por referência distingue a lista persistente.
- **Igualdade.** As páginas de `cell.equals` indicam `Equals` em C#, `equals` em Java, `==` em Python, Go e Rust, e `===` em JavaScript e PHP. Em C++ a declaração gerada recebe `const Cell*`. A equivalência de ponteiros precisa ser conferida no jogo.
- **Argumentos.** A assinatura de `store.callDelivery` muda de coleção para parâmetro variádico em Go. Em Rust aceita uma fatia emprestada e em PHP aceita `ProductList` ou `array`. Em C++ a assinatura recebe uma referência constante.
- **Progresso.** Use a chave comum antes de traduzir a chamada. Por exemplo, `robot.getShelf`, `robot.GetShelf` e `robot.get_shelf` apontam para `code.api.shelves`. Veja [[Cartas da API|Desbloqueios da API]] e [[Constantes|Constantes da API]].

## Origem das diferenças

`ReferenceCatalog.MethodPage` monta a entrada comum. Os conversores `In…` mudam o título, o subtítulo e o exemplo. Uma página própria da linguagem pode substituir o texto comum. Exemplos locais estão em `CSharpLanguagePages.AddGame`, `CppLanguagePages.RobotList` e `RustLanguagePages.AddGame`. Os adaptadores `CreateHost` e `TypeOf` registram os símbolos. As tabelas reproduzem as regras encontradas e ainda precisam de conferência visual. Veja [[Fontes do jogo|Referência do jogo]].
