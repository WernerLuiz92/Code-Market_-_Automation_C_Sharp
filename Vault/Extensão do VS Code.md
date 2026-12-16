# Extensão do VS Code

[Primeiro exercício no Jira](https://wgottschaltprojects.atlassian.net/browse/CODE-3) · [Épico da extensão](https://wgottschaltprojects.atlassian.net/browse/CODE-1) · [[Continuidade]]

## Primeiro resultado

Na segunda janela do VS Code, abra a Paleta de Comandos, execute **Code Market: Olá** e veja a mensagem **Code Market ativo!**. Vamos montar a estrutura à mão em JavaScript com CommonJS. A primeira entrega cabe em três arquivos. O jogo pode ficar fechado.

## 1. Preparar a pasta

1. Na raiz do repositório, crie `Extension/` se estiver ausente. O Git não preserva pastas vazias.
2. No VS Code para desktop, use **Arquivo → Abrir Pasta** e escolha a própria `Extension/`. Ela será a raiz da janela de desenvolvimento.
3. Em **Ajuda → Sobre**, confira a versão do VS Code. O roteiro usa uma versão a partir de 1.74.
4. Comece só pelo `package.json`. Ao terminar a próxima etapa, peça uma revisão do manifesto.

## 2. Declarar o comando em package.json

1. Crie um objeto JSON na raiz do arquivo. Use aspas duplas nas chaves e nos textos.
2. Identifique a extensão com `name` igual a `code-market`, `displayName` igual a `Code Market`, `publisher` igual a `local` e `version` igual a `0.0.1`. São valores sugeridos para o exercício local.
3. Crie o objeto `engines` e coloque `vscode` com o intervalo `^1.74.0`. Essa é a versão mínima escolhida para ativação automática por comando declarado.
4. Defina `main` como `./extension.js`. O caminho é relativo ao manifesto.
5. Dentro de `contributes`, crie a lista `commands`. Adicione um objeto com `command` igual a `codeMarket.hello` e `title` igual a `Code Market: Olá`.
6. Salve e confira o painel **Problemas**. Explique qual campo o usuário vê e qual identificador o código usa para encontrar a ação.

## 3. Associar a ação em extension.js

1. Crie `extension.js` ao lado do manifesto. Carregue o módulo `vscode` com `require`. O ambiente de extensões fornece esse módulo.
2. Crie a função `activate(context)` e exporte-a pelo `module.exports` do CommonJS. O VS Code chama essa função quando ativa a extensão.
3. Dentro de `activate`, use `vscode.commands.registerCommand`. Passe o ID exato `codeMarket.hello` e uma função que será chamada a cada execução.
4. Dentro dessa função, chame `vscode.window.showInformationMessage` com a mensagem **Code Market ativo!**.
5. Guarde o registro devolvido por `registerCommand` e adicione-o a `context.subscriptions` usando `push`. Isso permite ao VS Code liberar o registro ao descarregar a extensão.
6. Antes de seguir, compare o ID com o manifesto, inclusive as maiúsculas. Pense no ID como uma rota e na função registrada como o handler.

## 4. Preparar a depuração

1. Dentro de `Extension/`, crie `.vscode/launch.json`. O caminho completo no repositório é `Extension/.vscode/launch.json`.
2. No objeto principal, defina `version` como `0.2.0` e crie a lista `configurations`.
3. Adicione uma configuração com `name` igual a `Executar Code Market`, `type` igual a `extensionHost` e `request` igual a `launch`.
4. Em `args`, coloque uma lista com um único texto, `--extensionDevelopmentPath=${workspaceFolder}`. A variável aponta para a pasta aberta na etapa 1, onde está o manifesto.
5. Salve os três arquivos. Em **Executar e Depurar**, selecione **Executar Code Market**.

## 5. Ver o primeiro resultado

1. Pressione **F5** para iniciar a depuração. A janela original contém o código e a segunda é o **Extension Development Host**.
2. Na segunda janela, pressione **Ctrl+Shift+P**, procure **Code Market: Olá** e execute o comando.
3. Confira se apareceu **Code Market ativo!**. Repita o comando e observe quando a mensagem é exibida.
4. Para entender o ciclo de vida, coloque um ponto de interrupção em `activate` e outro na função do comando. Reinicie a depuração e execute o comando duas vezes. Observe qual ponto é atingido em cada execução.

## Se travar

- **A segunda janela não abriu.** Confira a configuração selecionada e a pasta que contém `.vscode/launch.json`.
- **O comando não aparece.** Confira a janela ativa, `contributes.commands` e a pasta indicada por `extensionDevelopmentPath`. Reinicie a depuração após editar o manifesto.
- **O comando aparece e falha.** Veja o primeiro erro no Console de Depuração da janela original. Confira `main`, a exportação de `activate` e a correspondência dos IDs.

## Concluído quando

O comando aparece na Paleta, exibe a mensagem ao ser executado e você consegue explicar o papel de cada arquivo. Registre em `Vault/Continuidade.md` a versão do VS Code, o comando, o resultado observado e a próxima ação. Se interromper antes, anote a última etapa concluída e o erro ou dúvida.

## Como trabalhar com o Codex

Faça uma etapa por vez. Peça primeiro uma pista ou revisão do arquivo que escreveu. Se precisar, peça um exemplo curto. Ao retomar em outro PC, peça ao Codex para ler `Vault/Início.md` e `Vault/Continuidade.md` e continuar do último ponto registrado.

[Primeira extensão](https://code.visualstudio.com/api/get-started/your-first-extension) · [Ativação e registro de comandos](https://code.visualstudio.com/api/get-started/extension-anatomy) · [Manifesto](https://code.visualstudio.com/api/references/extension-manifest)

## Roteiro de construção

1. [CODE-3](https://wgottschaltprojects.atlassian.net/browse/CODE-3) — Criar a estrutura mínima e executar um comando que mostra uma mensagem.
2. [CODE-14](https://wgottschaltprojects.atlassian.net/browse/CODE-14) — Com a referência C# conferida no CODE-4, mostrar a assinatura, o retorno e a condição de ausência ao passar o mouse sobre `robot.TakeOrder()`.
3. [CODE-15](https://wgottschaltprojects.atlassian.net/browse/CODE-15) — Reaproveitar o catálogo para sugerir um método após `robot.` e outro após uma variável do tipo `Order`. Conferir se cada receptor recebe as sugestões certas.
4. [CODE-16](https://wgottschaltprojects.atlassian.net/browse/CODE-16) — Abrir um segundo tipo de arquivo e conferir como a grafia muda ao trocar de linguagem.
5. [CODE-17](https://wgottschaltprojects.atlassian.net/browse/CODE-17) — Com as cartas verificadas no CODE-5, marcar uma habilidade, mudar de mundo e voltar para conferir a persistência.
6. [CODE-18](https://wgottschaltprojects.atlassian.net/browse/CODE-18) — Exibir um aviso para uma habilidade bloqueada e observar o aviso desaparecer ao marcá-la como liberada.
