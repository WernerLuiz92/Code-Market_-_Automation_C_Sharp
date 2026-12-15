# Continuidade

## Estado em 15 de dezembro de 2026

- A gameplay C# fica em `Game/C#/main.cs`. Ela foi movida pelo usuário e mantida como está.
- A primeira versão da extensão fica em `Extension/`. O catálogo provisório de C# fornece hover e autocomplete para chamadas selecionadas. A barra lateral **Code Market** permite marcar `if`, `else` e `for` e atualiza os avisos do mundo ativo.
- O catálogo C# usa chamadas observadas no script. As assinaturas completas, a árvore exata e os pré-requisitos das habilidades ainda precisam ser conferidos na versão instalada do jogo.
- O desenvolvimento começou em JavaScript sem dependências externas. A seleção do catálogo admite outras linguagens, mas só C# tem dados e análise nesta etapa.
- A sintaxe dos arquivos JavaScript e a leitura dos arquivos de configuração foram verificadas. A execução no Extension Development Host ainda precisa ser conferida.

## Ao retomar em casa

1. Abra este vault no Obsidian e a raiz do projeto no VS Code. Veja [[Extensão do VS Code]] para abrir a extensão em desenvolvimento.
2. Na instalação do Code Market, procure a referência por linguagem e a árvore de habilidades. Em [[Referência do jogo]], registre a build, onde achou os dados e um exemplo dos campos disponíveis. Comece pela assinatura de `robot.TakeOrder()` e pelas cartas associadas a `if`, `else` e `for`.
3. Use a fonte encontrada para confirmar ou corrigir o catálogo C# e definir como preencher os catálogos das demais linguagens.

Os desbloqueios marcados na extensão ficam no armazenamento local do workspace do VS Code. Este vault registra as decisões e o estado do projeto para continuidade entre computadores.
