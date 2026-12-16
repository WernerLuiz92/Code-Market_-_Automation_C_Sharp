# Melhorias da aba Código

[[Catálogo de melhorias]] · [[Melhorias - Código.canvas|Abrir Canvas]]

**45 entradas.** Descrições resumidas em português. Os títulos são os do cadastro em inglês ou nomes de consulta em português. Preços-base em dólares do jogo, antes do divisor do mundo e de descontos. **Conferência no jogo pendente para todas as fichas.**

| Melhoria | Preço-base inicial | Pré-requisito | Nível do jogador |
|---|---:|---|---:|
| [[#code.while\|while]] | $0 (já liberada) | — | — |
| [[#code.print\|print()]] | $30 | `code.while` | — |
| [[#code.variables\|a < b]] | $100 | `code.print` | — |
| [[#code.methods\|void f()]] | $200 | `code.print` | — |
| [[#code.classes\|class]] | $300 | `code.methods` | — |
| [[#code.extends\|extends]] | $450 | `code.classes` | — |
| [[#code.import\|import]] | $675 | `code.extends` | — |
| [[#code.if\|if (x)]] | $50 | `code.print` | — |
| [[#code.arithmetic\|a + b]] | $100 | `code.variables` | — |
| [[#code.arithmetic.subtract\|a - b]] | $100 | `code.arithmetic` | — |
| [[#code.arithmetic.multiply\|a * b]] | $100 | `code.arithmetic.subtract` | — |
| [[#code.arithmetic.divide\|a / b]] | $100 | `code.arithmetic.multiply` | — |
| [[#code.arithmetic.remainder\|a % b]] | $100 | `code.arithmetic.divide` | — |
| [[#code.lists\|ArrayList]] | $300 | `code.variables` | — |
| [[#code.arrays\|int[] a]] | $450 | `code.lists` | — |
| [[#code.maps\|HashMap]] | $675 | `code.arrays` | — |
| [[#code.increments\|i++]] | $150 | `code.variables` | — |
| [[#code.logic.not\|!a]] | $100 | `code.if` | — |
| [[#code.logic\|a && b]] | $100 | `code.logic.not` | — |
| [[#code.logic.or\|Disjunção lógica]] | $100 | `code.logic` | — |
| [[#code.switch\|switch]] | $300 | `code.if` | — |
| [[#code.try\|try/catch]] | $300 | `code.if` | — |
| [[#code.ternary\|? :]] | $450 | `code.switch` | — |
| [[#code.for\|for (;;)]] | $225 | `code.increments` | — |
| [[#code.random\|Random]] | $300 | `code.if` | — |
| [[#code.cpu\|Processor ×2]] | $300 | `code.if` | — |
| [[#code.api.register\|Register]] | $200 | `code.print` | — |
| [[#code.api.clock\|Clock]] | $300 | `code.api.register` | — |
| [[#code.api.season\|Season]] | $450 | `code.api.clock` | — |
| [[#code.api.truck\|Truck]] | $200 | `code.print` | — |
| [[#code.api.shelves\|Shelves]] | $300 | `code.api.truck` | — |
| [[#code.api.position\|Position]] | $200 | `code.print` | — |
| [[#code.api.sight\|Sight]] | $300 | `code.api.position` | — |
| [[#code.api.map\|Map]] | $450 | `code.api.sight` | — |
| [[#code.api.search\|Search]] | $10.000 | `code.api.map` | — |
| [[#code.fastforward\|Speed ×2]] | $30 | `code.print` | — |
| [[#code.fastforward3\|Speed ×3]] | $5.000 | `code.fastforward` | — |
| [[#code.fastforward4\|Speed ×4]] | $10.000 | `code.fastforward3` | — |
| [[#code.typehints\|Type hints]] | $150 | `code.print` | — |
| [[#code.classhints\|Class hints]] | $500 | `code.typehints` | — |
| [[#code.logger\|Logger]] | $200 | `code.print` | — |
| [[#code.brackets\|Rainbow brackets]] | $300 | `code.logger` | — |
| [[#code.format\|Auto-indent]] | $450 | `code.brackets` | — |
| [[#code.linenumbers\|Line numbers]] | $250 | `code.format` | — |
| [[#code.leaderboard\|Leaderboard]] | $5.000 | `code.print` | — |

## code.while

**while**

- **Descrição e efeito.** Libera o laço while para repetir instruções enquanto a condição for verdadeira.
- **Pré-requisito.** Sem carta anterior no cadastro.
- **Preço-base por compra.** $0. Já começa liberada segundo o registro.
- **Abre caminho para.** [[Melhorias - Código#code.print|print()]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.print

**print()**

- **Descrição e efeito.** Libera a escrita de mensagens na saída do editor.
- **Pré-requisito.** [[Melhorias - Código#code.while|while]] (`code.while`).
- **Preço-base por compra.** $30.
- **Abre caminho para.** [[Melhorias - Código#code.variables|a < b]], [[Melhorias - Código#code.methods|void f()]], [[Melhorias - Código#code.if|if (x)]], [[Melhorias - Código#code.api.register|Register]], [[Melhorias - Código#code.api.truck|Truck]], [[Melhorias - Código#code.api.position|Position]], [[Melhorias - Código#code.fastforward|Speed ×2]], [[Melhorias - Código#code.typehints|Type hints]], [[Melhorias - Código#code.logger|Logger]], [[Melhorias - Código#code.leaderboard|Leaderboard]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.variables

**a < b**

- **Descrição e efeito.** Libera variáveis e comparações de valores, como a < b.
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** [[Melhorias - Código#code.arithmetic|a + b]], [[Melhorias - Código#code.lists|ArrayList]], [[Melhorias - Código#code.increments|i++]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.methods

**void f()**

- **Descrição e efeito.** Libera funções ou métodos próprios para reaproveitar código.
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $200.
- **Abre caminho para.** [[Melhorias - Código#code.classes|class]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.classes

**class**

- **Descrição e efeito.** Libera classes próprias nos scripts.
- **Pré-requisito.** [[Melhorias - Código#code.methods|void f()]] (`code.methods`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** [[Melhorias - Código#code.extends|extends]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.extends

**extends**

- **Descrição e efeito.** Libera herança de classes na linguagem que oferece o recurso.
- **Pré-requisito.** [[Melhorias - Código#code.classes|class]] (`code.classes`).
- **Preço-base por compra.** $450.
- **Abre caminho para.** [[Melhorias - Código#code.import|import]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.import

**import**

- **Descrição e efeito.** Libera importações. A forma e os módulos disponíveis variam por linguagem.
- **Pré-requisito.** [[Melhorias - Código#code.extends|extends]] (`code.extends`).
- **Preço-base por compra.** $675.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.if

**if (x)**

- **Descrição e efeito.** Libera a execução condicional com if. A descrição agrupa if e else.
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $50.
- **Abre caminho para.** [[Melhorias - Código#code.logic.not|!a]], [[Melhorias - Código#code.switch|switch]], [[Melhorias - Código#code.try|try/catch]], [[Melhorias - Código#code.random|Random]], [[Melhorias - Código#code.cpu|Processor ×2]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.arithmetic

**a + b**

- **Descrição e efeito.** Libera adição.
- **Pré-requisito.** [[Melhorias - Código#code.variables|a < b]] (`code.variables`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** [[Melhorias - Código#code.arithmetic.subtract|a - b]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.arithmetic.subtract

**a - b**

- **Descrição e efeito.** Libera subtração.
- **Pré-requisito.** [[Melhorias - Código#code.arithmetic|a + b]] (`code.arithmetic`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** [[Melhorias - Código#code.arithmetic.multiply|a * b]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.arithmetic.multiply

**a * b**

- **Descrição e efeito.** Libera multiplicação.
- **Pré-requisito.** [[Melhorias - Código#code.arithmetic.subtract|a - b]] (`code.arithmetic.subtract`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** [[Melhorias - Código#code.arithmetic.divide|a / b]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.arithmetic.divide

**a / b**

- **Descrição e efeito.** Libera divisão.
- **Pré-requisito.** [[Melhorias - Código#code.arithmetic.multiply|a * b]] (`code.arithmetic.multiply`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** [[Melhorias - Código#code.arithmetic.remainder|a % b]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.arithmetic.remainder

**a % b**

- **Descrição e efeito.** Libera o operador de resto.
- **Pré-requisito.** [[Melhorias - Código#code.arithmetic.divide|a / b]] (`code.arithmetic.divide`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.lists

**ArrayList**

- **Descrição e efeito.** Libera listas de tamanho variável.
- **Pré-requisito.** [[Melhorias - Código#code.variables|a < b]] (`code.variables`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** [[Melhorias - Código#code.arrays|int[] a]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.arrays

**int[] a**

- **Descrição e efeito.** Libera arrays.
- **Pré-requisito.** [[Melhorias - Código#code.lists|ArrayList]] (`code.lists`).
- **Preço-base por compra.** $450.
- **Abre caminho para.** [[Melhorias - Código#code.maps|HashMap]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.maps

**HashMap**

- **Descrição e efeito.** Libera mapas de chave e valor.
- **Pré-requisito.** [[Melhorias - Código#code.arrays|int[] a]] (`code.arrays`).
- **Preço-base por compra.** $675.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.increments

**i++**

- **Descrição e efeito.** Libera incremento e decremento.
- **Pré-requisito.** [[Melhorias - Código#code.variables|a < b]] (`code.variables`).
- **Preço-base por compra.** $150.
- **Abre caminho para.** [[Melhorias - Código#code.for|for (;;)]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.logic.not

**!a**

- **Descrição e efeito.** Libera negação lógica.
- **Pré-requisito.** [[Melhorias - Código#code.if|if (x)]] (`code.if`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** [[Melhorias - Código#code.logic|a && b]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.logic

**a && b**

- **Descrição e efeito.** Libera a conjunção lógica.
- **Pré-requisito.** [[Melhorias - Código#code.logic.not|!a]] (`code.logic.not`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** [[Melhorias - Código#code.logic.or|Disjunção lógica]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.logic.or

**a || b**

- **Descrição e efeito.** Libera a disjunção lógica.
- **Pré-requisito.** [[Melhorias - Código#code.logic|a && b]] (`code.logic`).
- **Preço-base por compra.** $100.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.switch

**switch**

- **Descrição e efeito.** Libera seleção entre casos, conforme a linguagem.
- **Pré-requisito.** [[Melhorias - Código#code.if|if (x)]] (`code.if`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** [[Melhorias - Código#code.ternary|? :]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.try

**try/catch**

- **Descrição e efeito.** Libera tratamento de exceções, com sintaxe dependente da linguagem.
- **Pré-requisito.** [[Melhorias - Código#code.if|if (x)]] (`code.if`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.ternary

**? :**

- **Descrição e efeito.** Libera a expressão que escolhe entre dois valores a partir de uma condição.
- **Pré-requisito.** [[Melhorias - Código#code.switch|switch]] (`code.switch`).
- **Preço-base por compra.** $450.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.for

**for (;;)**

- **Descrição e efeito.** Libera laços for para repetição ou iteração sobre coleções.
- **Pré-requisito.** [[Melhorias - Código#code.increments|i++]] (`code.increments`).
- **Preço-base por compra.** $225.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.random

**Random**

- **Descrição e efeito.** Libera geração de números aleatórios.
- **Pré-requisito.** [[Melhorias - Código#code.if|if (x)]] (`code.if`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.cpu

**Processor ×2**

- **Descrição e efeito.** Dobra o limite de instruções por segundo a cada nível.
- **Pré-requisito.** [[Melhorias - Código#code.if|if (x)]] (`code.if`).
- **Preço-base por compra.** $300 → $600 → $1.200.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.api.register

**Register**

- **Descrição e efeito.** Abre consultas sobre posição e cliente no caixa. Em Endless também abre a consulta de saldo. Libera robot.isAtRegister, robot.isAtBag, robot.getCustomer, customer.isAdult, store.getMoney (em Endless)
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $200.
- **Abre caminho para.** [[Melhorias - Código#code.api.clock|Clock]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.api.clock

**Clock**

- **Descrição e efeito.** Abre consultas de hora, minuto e dia. Libera store.getHour, store.getMinute, store.getDay
- **Pré-requisito.** [[Melhorias - Código#code.api.register|Register]] (`code.api.register`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** [[Melhorias - Código#code.api.season|Season]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.api.season

**Season**

- **Descrição e efeito.** Abre a consulta da estação do mundo. Libera store.getSeason
- **Pré-requisito.** [[Melhorias - Código#code.api.clock|Clock]] (`code.api.clock`).
- **Preço-base por compra.** $450.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.api.truck

**Truck**

- **Descrição e efeito.** Abre consultas sobre carga, posição e capacidade do caminhão, garagem, saldo e preço de compra. Libera robot.isAtTruck, robot.getDelivery, store.isTruckHere, store.isTruckAway, store.getGarageX, store.getGarageY, store.getGarageSide, store.getTruckCapacity, store.getMoney, store.getBuyPrice
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $200.
- **Abre caminho para.** [[Melhorias - Código#code.api.shelves|Shelves]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido. Oculta em Endless pelo catálogo.

## code.api.shelves

**Shelves**

- **Descrição e efeito.** Abre acesso ao objeto do expositor e consultas de produto, quantidade e capacidade. Libera robot.getShelf, shelf.getProduct, shelf.getCount, shelf.getCapacity, shelf.isFull, shelf.isEmpty
- **Pré-requisito.** [[Melhorias - Código#code.api.truck|Truck]] (`code.api.truck`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido. Oculta em Endless pelo catálogo.

## code.api.position

**Position**

- **Descrição e efeito.** Abre consultas de coordenadas, direção e número do robô. Libera robot.getX, robot.getY, robot.getFacing, robot.getNumber
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $200.
- **Abre caminho para.** [[Melhorias - Código#code.api.sight|Sight]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.api.sight

**Sight**

- **Descrição e efeito.** Abre consultas sobre movimento possível, entidade vizinha e posição de coleta. Libera robot.canMove, robot.look, robot.isFacing, robot.isAtPickup
- **Pré-requisito.** [[Melhorias - Código#code.api.position|Position]] (`code.api.position`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** [[Melhorias - Código#code.api.map|Map]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.api.map

**Map**

- **Descrição e efeito.** Abre consultas do tamanho da loja, entidades em coordenadas e posições para caixa e sacola. Libera store.getWidth, store.getHeight, store.getEntity, store.getCashierCell, store.getPackerCell, store.getRegisterSide, store.getRegisterNumber, cell.getX, cell.getY, cell.equals
- **Pré-requisito.** [[Melhorias - Código#code.api.sight|Sight]] (`code.api.sight`).
- **Preço-base por compra.** $450.
- **Abre caminho para.** [[Melhorias - Código#code.api.search|Search]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.api.search

**Search**

- **Descrição e efeito.** Abre buscas no mapa e consulta remota de estoque. Libera store.find, store.findAll, store.isFree, store.getPickupDirections, store.getStock
- **Pré-requisito.** [[Melhorias - Código#code.api.map|Map]] (`code.api.map`).
- **Preço-base por compra.** $10.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.fastforward

**Speed ×2**

- **Descrição e efeito.** Adiciona um botão para acelerar a simulação a duas vezes a velocidade normal.
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $30.
- **Abre caminho para.** [[Melhorias - Código#code.fastforward3|Speed ×3]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.fastforward3

**Speed ×3**

- **Descrição e efeito.** Adiciona o botão de velocidade ×3.
- **Pré-requisito.** [[Melhorias - Código#code.fastforward|Speed ×2]] (`code.fastforward`).
- **Preço-base por compra.** $5.000.
- **Abre caminho para.** [[Melhorias - Código#code.fastforward4|Speed ×4]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.fastforward4

**Speed ×4**

- **Descrição e efeito.** Adiciona o botão de velocidade ×4.
- **Pré-requisito.** [[Melhorias - Código#code.fastforward3|Speed ×3]] (`code.fastforward3`).
- **Preço-base por compra.** $10.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.typehints

**Type hints**

- **Descrição e efeito.** Mostra tipos e detalhes dos métodos ao passar o ponteiro sobre símbolos.
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $150.
- **Abre caminho para.** [[Melhorias - Código#code.classhints|Class hints]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.classhints

**Class hints**

- **Descrição e efeito.** Oferece sugestões de membros de classes próprias no editor.
- **Pré-requisito.** [[Melhorias - Código#code.typehints|Type hints]] (`code.typehints`).
- **Preço-base por compra.** $500.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.logger

**Logger**

- **Descrição e efeito.** Exibe erros e causas de operações recusadas no log e permite escrever nele.
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $200.
- **Abre caminho para.** [[Melhorias - Código#code.brackets|Rainbow brackets]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.brackets

**Rainbow brackets**

- **Descrição e efeito.** Colore pares de delimitadores conforme a profundidade e destaca pares incorretos.
- **Pré-requisito.** [[Melhorias - Código#code.logger|Logger]] (`code.logger`).
- **Preço-base por compra.** $300.
- **Abre caminho para.** [[Melhorias - Código#code.format|Auto-indent]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.format

**Auto-indent**

- **Descrição e efeito.** Aciona o alinhamento automático de recuo no editor.
- **Pré-requisito.** [[Melhorias - Código#code.brackets|Rainbow brackets]] (`code.brackets`).
- **Preço-base por compra.** $450.
- **Abre caminho para.** [[Melhorias - Código#code.linenumbers|Line numbers]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.linenumbers

**Line numbers**

- **Descrição e efeito.** Mostra os números das linhas no editor.
- **Pré-requisito.** [[Melhorias - Código#code.format|Auto-indent]] (`code.format`).
- **Preço-base por compra.** $250.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## code.leaderboard

**Leaderboard**

- **Descrição e efeito.** Abre o placar da Steam com resultados de lucro.
- **Pré-requisito.** [[Melhorias - Código#code.print|print()]] (`code.print`).
- **Preço-base por compra.** $5.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.
