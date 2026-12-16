# Continuidade

## Estado em 15 de dezembro de 2026

- A gameplay C# fica em `Game/C#/main.cs`. Ela foi movida pelo usuário e mantida como está.
- A primeira versão da extensão fica em `Extension/`. O catálogo provisório de C# fornece hover e autocomplete para chamadas selecionadas. A barra lateral **Code Market** permite marcar `if`, `else` e `for` e atualiza os avisos do mundo ativo.
- O catálogo C# usa chamadas observadas no script. As assinaturas completas ainda precisam de confirmação.
- [[Árvore de habilidades e progressão]] registra os preços e as ligações da captura. A linguagem e a build não aparecem na tela. Conferir a árvore em C# e verificar se `if` libera `else`, que não aparece como nó separado.
- O desenvolvimento começou em JavaScript sem dependências externas. A seleção do catálogo admite outras linguagens, mas só C# tem dados e análise nesta etapa.
- A sintaxe dos arquivos JavaScript e a leitura dos arquivos de configuração foram verificadas. A execução no Extension Development Host ainda precisa ser conferida.

## Ao retomar em casa

1. Abra este vault no Obsidian e a raiz do projeto no VS Code. Veja [[Extensão do VS Code]] para abrir a extensão em desenvolvimento.
2. Consulte [[API do Code Market]]. A inspeção estática localizou 81 métodos em sete tipos, 29 produtos e oito linguagens. As condições de retorno nulo de `TakeOrder` estão em [[Métodos do robô]]. Identifique a build, compare as conversões C# com a referência do jogo e confirme as cartas de `if`, `else` e `for`.
3. Use a fonte encontrada para confirmar ou corrigir o catálogo C# e definir como preencher os catálogos das demais linguagens.

Os desbloqueios marcados na extensão ficam no armazenamento local do workspace do VS Code. Este vault registra as decisões e o estado do projeto para continuidade entre computadores.
