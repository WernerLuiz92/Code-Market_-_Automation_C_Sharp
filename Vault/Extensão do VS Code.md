# Extensão do VS Code

## Como abrir em desenvolvimento

1. Abra a raiz do repositório no VS Code 1.90 ou mais recente.
2. Na aba **Executar e Depurar**, selecione **Code Market: Extension Development Host** e pressione `F5`. Isso abre uma segunda janela com a extensão carregada. O protótipo roda diretamente em JavaScript.
3. Na segunda janela, abra `Game/C#/main.cs` e passe o mouse sobre `TakeOrder`. Para inspecionar o autocomplete, posicione o cursor após o ponto em `robot.TakeOrder()` e pressione `Ctrl+Espaço`.
4. Abra **Code Market** na barra de atividades. Em **Habilidades**, marque `if`, `else` ou `for`. Os avisos correspondentes no editor são recalculados na hora.

## Estrutura

- `Extension/package.json` declara a extensão e a aba lateral.
- `Extension/src/extension.js` conecta hover, sugestões, diagnósticos e a árvore de habilidades ao VS Code.
- `Extension/src/catalogs/csharp.js` descreve o conjunto inicial de símbolos, assinaturas e habilidades. `Extension/src/csharp.js` reconhece usos simples desses símbolos e construções no script.
- `Game/<linguagem>/<arquivo>` usa o mundo padrão da linguagem. Para estados separados, organize em `Game/<linguagem>/<mundo>/<arquivo>`. O primeiro diretório após a pasta da linguagem identifica o mundo. O painel segue o arquivo ativo e salva os desbloqueios localmente.

O reconhecimento de tipos cobre `robot`, `store`, declarações explícitas dos tipos do catálogo e casos simples como `var order = robot.TakeOrder()`. A análise é parcial e cobre o conjunto inicial de símbolos. O VS Code e outras extensões podem oferecer sugestões próprias.

[Guia oficial de extensões do VS Code](https://code.visualstudio.com/api/get-started/your-first-extension)
