# Referência do jogo

## Fontes disponíveis

- O Code Market traz uma referência dentro do jogo, adaptada à linguagem. [Notas da atualização 1.1](https://steamdb.info/patchnotes/26815548/)
- O catálogo comunitário Java indica que foi extraído da build `26723545`, de 17 de novembro de 2026. Serve para estudar o formato dos dados. A build pública de 15 de dezembro é `27403567`. [Catálogo Java](https://github.com/AlexDGr8r/code-market-game-java#whats-in-the-api) · [Build de novembro](https://steamdb.info/patchnotes/26723545/) · [Build de dezembro](https://steamdb.info/patchnotes/27403567/)
- O jogo base oferece C#, Java, Python, JavaScript e C++. O DLC *More Languages* acrescenta PHP, Rust e Go. [Página do jogo](https://store.steampowered.com/app/5451260/Code_Market/?l=brazilian) · [Notas do DLC](https://steamdb.info/patchnotes/27403567/)
- A extensão comunitária CMIDE-VSCode consulta a referência e os desbloqueios para C# e Java por meio de uma integração com o jogo. [CMIDE-VSCode](https://github.com/CodeMarketModding/CMIDE-VSCode)

## Dados a confirmar

- Build instalada e origem da referência de cada linguagem. Registrar onde ficam os dados e quais campos representam assinatura, descrição, retorno e pré-requisito.
- `robot.TakeOrder()` é atribuído a `Order` no script C#, que também trata `null`. Confirmar a assinatura e as condições exatas em que retorna `null` na referência atual.
- Confirmar os nomes e os pré-requisitos das cartas, inclusive se `if` e `else` correspondem a desbloqueios distintos. O protótipo oferece caixas independentes até a conferência.

## Inspeção local

Pendente para a instalação no computador de casa.
