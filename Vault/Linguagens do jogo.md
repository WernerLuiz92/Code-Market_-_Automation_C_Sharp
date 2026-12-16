# Linguagens do jogo

[[API do Code Market]] · [[Referência do jogo]]

As oito opções aparecem em `JavaMarket.Scripting.CodeLanguage`. Cada código corresponde a uma DLL local no padrão `JavaMarket.<código>.dll`. A divisão entre jogo base e DLC segue as fontes da [[Referência do jogo]].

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

## Nomes no editor

Os textos da DLL incluem `robot.takeOrder()`, `robot.TakeOrder()`, `robot.take_order()` e `$robot->takeOrder()`. Uma mesma grafia pode ocorrer em mais de uma linguagem. Guarde o nome de cadastro separado do texto que o editor insere.

Em C#, `CsGame.CreateHost` menciona os globais `robot` e `store` e os tipos `Robot`, `Store`, `Order`, `Customer`, `Shelf`, `Cell` e `Product`. O script confirma `Order order = robot.TakeOrder();`. As assinaturas das outras linguagens ainda precisam ser comparadas com a referência de cada uma.
