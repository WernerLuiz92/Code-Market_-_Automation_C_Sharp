# Continuidade

## Ponto de retomada

Gameplay em 17/12/2026 · Ajustado `Game/C#/robot/navigation.cs` para repetir X após alcançar Y em caso de bloqueio horizontal. Falta conferir no jogo um caminho com a linha de destino livre e outro com ela bloqueada. Ver [[Movimentos e mapa]].

Em 16/12/2026, removemos o protótipo e a configuração de depuração. O exercício ainda está por começar. Os scripts de gameplay ficam em `Game/`, incluindo `Game/C#/main.cs`.

**Ao abrir em casa**, leia [[Início]] e esta nota. Abra [[Primeira extensão|Extensão do VS Code]] na etapa 1 do [CODE-3](https://wgottschaltprojects.atlassian.net/browse/CODE-3). Crie `Extension/` na raiz se estiver ausente e abra essa pasta no VS Code. O Git não versiona pastas vazias.

O primeiro arquivo será `Extension/package.json`. O roteiro propõe JavaScript com CommonJS e um comando chamado `codeMarket.hello`. A primeira entrega termina quando **Code Market: Olá** exibir **Code Market ativo!** na janela de desenvolvimento. O usuário escreve o código e pede orientação ou revisão por etapa. O roteiro completo também está no [épico da extensão](https://wgottschaltprojects.atlassian.net/browse/CODE-1).

**Para retomar em outro chat**, peça ao Codex para ler `Vault/Início.md` e `Vault/Continuidade.md` e orientar a próxima etapa do CODE-3. Ao encerrar cada sessão, registre aqui a última etapa concluída, os arquivos envolvidos, o resultado observado, as dúvidas em aberto e a próxima ação com o link do cartão.

## CODE Sprint 1

O objetivo é executar uma extensão mínima criada do zero e registrar evidências da API e dos primeiros desbloqueios em C#.

1. **Crie e execute seu primeiro comando no VS Code.** Comece com a pasta `Extension/` vazia. Veja [[Primeira extensão|Extensão do VS Code]]. [CODE-3](https://wgottschaltprojects.atlassian.net/browse/CODE-3)
2. **Em casa, localize a referência C# do jogo.** Registre a build e confira `robot.TakeOrder()` em [[Fontes do jogo|Referência do jogo]]. [CODE-4](https://wgottschaltprojects.atlassian.net/browse/CODE-4)
3. **Ainda em casa, confira as primeiras habilidades.** Use um mundo C# novo no modo Clássico para verificar `if`, `else` e `for`. [CODE-5](https://wgottschaltprojects.atlassian.net/browse/CODE-5)

## Pesquisa da API

Em 16/12/2026, a inspeção estática mapeou 81 operações de sete tipos nas oito linguagens. [[Guia das linguagens|Linguagens do jogo]] dá acesso às 648 assinaturas reconstruídas. [[Constantes|Constantes da API]] reúne 82 valores, incluindo 29 produtos. [[Cartas da API|Desbloqueios da API]] registra as cartas por método, os padrões por tipo e as exceções do modo Endless. [[Fontes do jogo|Referência do jogo]] identifica os arquivos analisados. O marcador de novidades indica 1.6 e a build instalada continua pendente.

Na próxima conferência, abra a ajuda C# e compare [[API CSharp detalhada|API CSharp]] com a página do robô. O registro de `takeOrder` prevê `null` fora da posição da tela do caixa ou sem cliente aguardando. Veja [[Métodos do robô]].

A captura em [[Árvore de habilidades|Árvore de habilidades e progressão]] não mostra a linguagem nem a build. O texto de `code.if` menciona `if / else`. Confirme no modo Clássico se a compra libera ambos em C#.

O Jira tem um cartão de pesquisa por linguagem. Cada cartão cobre a API e os desbloqueios, com a build e a fonte registradas no vault. [Épico de pesquisa](https://wgottschaltprojects.atlassian.net/browse/CODE-2)

Ao parar no meio de uma tarefa, registre no cartão a próxima ação concreta. Exemplo de retomada para a pesquisa: abrir a tela de referência do mundo C# e procurar `TakeOrder`.

## Ambiente de estudo · 16/12/2026

Depois de atualizar o repositório em outro computador, abra a pasta `Vault/` como cofre no Obsidian. Se o modo restrito estiver ativo, revise os plugins e habilite os plugins da comunidade para carregar a configuração. O repositório inclui o tema, os cinco plugins, os atalhos e os três espaços de trabalho salvos. Cada computador mantém suas próprias abas abertas.

Abra [[Início]] para acessar o painel, os seis mapas de [[Mapa da API.canvas|Canvas]] e a [[Validação por linguagem.base|base de pesquisa]]. Para navegar pelas seções de uma nota, abra o **Sumário** na barra direita. Os marcadores ficam à esquerda. Use a Paleta de Comandos para carregar os espaços **Desenvolvimento**, **Pesquisa** e **Gameplay**.

O cofre usa Minimal com a paleta Nord, Minimal Theme Settings, Style Settings, Homepage, Quick Switcher++ e Advanced Tables. As notas de exercício ficam em [[Primeira extensão]], as evidências em [[Fontes do jogo]] e os modelos em [[Caderno de estudos]]. Os atalhos na raiz preservam os links antigos do Jira. A próxima atividade continua sendo a etapa 1 do CODE-3.

O [[Catálogo de melhorias]] reúne os 139 registros de `UpgradeCatalog` e abre os três Canvas. Para retomar a validação, anote o modo e a build e compare duas compras com a ficha correspondente, incluindo o preço exibido e o requisito. Comece por `code.if` em Clássico e confirme se libera `else` em C#. [CODE-5](https://wgottschaltprojects.atlassian.net/browse/CODE-5)

## Depois da extensão

Após concluir o épico da extensão, avaliar a viabilidade de uma wiki de fãs do Code Market com anúncios. O cartão reúne os pontos a investigar antes de decidir se vale seguir com a ideia. [CODE-19](https://wgottschaltprojects.atlassian.net/browse/CODE-19)
