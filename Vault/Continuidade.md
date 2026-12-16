# Continuidade

## Ponto de retomada

Em 16/12/2026, removemos o protótipo e sua configuração de depuração. O próximo passo é criar o manifesto `Extension/package.json` e declarar o primeiro comando. Os scripts de gameplay ficam em `Game/`, incluindo `Game/C#/main.cs`.

## CODE Sprint 1

O objetivo é executar uma extensão mínima criada do zero e registrar evidências da API e dos primeiros desbloqueios em C#.

1. **Crie e execute seu primeiro comando no VS Code.** Comece com a pasta `Extension/` vazia. Veja [[Extensão do VS Code]]. [CODE-3](https://wgottschaltprojects.atlassian.net/browse/CODE-3)
2. **Em casa, localize a referência C# do jogo.** Registre a build e confira `robot.TakeOrder()` em [[Referência do jogo]]. [CODE-4](https://wgottschaltprojects.atlassian.net/browse/CODE-4)
3. **Ainda em casa, confira as primeiras habilidades.** Use um mundo C# novo no modo Clássico para verificar `if`, `else` e `for`. [CODE-5](https://wgottschaltprojects.atlassian.net/browse/CODE-5)

## Pesquisa da API

A inspeção estática de 15/12/2026 identificou 81 métodos em sete tipos, 29 produtos e oito linguagens. A build instalada ainda é desconhecida. Compare as conversões propostas em [[API do Code Market]] com a referência C# do jogo. O registro de `takeOrder` prevê `null` fora da posição da tela do caixa ou sem cliente aguardando. Veja [[Métodos do robô]].

A captura em [[Árvore de habilidades e progressão]] não mostra a linguagem nem a build. Verifique se desbloquear `if` também libera `else`, que não aparece como nó separado.

O Jira tem um cartão de pesquisa por linguagem. Cada cartão cobre a API e os desbloqueios, com a build e a fonte registradas no vault. [Épico de pesquisa](https://wgottschaltprojects.atlassian.net/browse/CODE-2)

Ao parar no meio de uma tarefa, registre no cartão a próxima ação concreta. Exemplo de retomada para a pesquisa: abrir a tela de referência do mundo C# e procurar `TakeOrder`.
