# Melhorias da aba Loja

[[Catálogo de melhorias]] · [[Melhorias - Loja.canvas|Abrir Canvas]]

**26 entradas.** Descrições resumidas em português. Os títulos são os do cadastro em inglês ou nomes de consulta em português. Preços-base em dólares do jogo, antes do divisor do mundo e de descontos. **Conferência no jogo pendente para todas as fichas.**

| Melhoria | Preço-base inicial | Pré-requisito | Nível do jogador |
|---|---:|---|---:|
| [[#decor.wheel.spins\|Extra spin]] | $1.000 | `store.success.max` | — |
| [[#store.expansion\|Store width]] | $150 | — | — |
| [[#store.expansion.depth\|Store depth]] | $125 | `store.expansion` | — |
| [[#store.robot\|Extra robot]] | $3.000 | `store.robot.speed` | — |
| [[#robot.capacity\|Carrying capacity]] | $100 | — | — |
| [[#store.tables\|Tables +1]] | $150 | `robot.capacity` | — |
| [[#store.truck\|Truck +1]] | $100 | `store.tables` | — |
| [[#store.truck.speed\|Express delivery]] | $300 | `store.truck` | — |
| [[#store.robot.speed\|Fast wheels]] | $400 | `store.expansion` | — |
| [[#store.customers\|Customer flow]] | $100 | — | — |
| [[#store.queue\|Queue]] | $100 | `store.customers` | — |
| [[#store.earnings\|Revenue]] | $150 | `store.queue` | — |
| [[#store.discount\|Buy-in discount]] | $200 | `store.queue` | — |
| [[#store.success.max\|Success cap]] | $200 | `store.discount` | — |
| [[#store.success.penalties\|Lighter penalties]] | $500 | `store.discount.card` | — |
| [[#store.success.gain\|Success boost]] | $500 | `store.success.penalties` | — |
| [[#store.xp\|More experience]] | $200 | `store.patience` | — |
| [[#store.orders\|Bigger orders]] | $300 | `store.customers` | — |
| [[#store.vending\|Vending sales]] | $250 | `store.orders` | 5 |
| [[#racks.premium\|Premium demand]] | $400 | `store.xp` | 6 |
| [[#racks.elite\|Elite demand]] | $800 | `racks.premium` | 8 |
| [[#store.registers\|Registers]] | $3.000 | `store.earnings` | — |
| [[#store.door\|Doors]] | $15.000 | `store.registers` | — |
| [[#store.tips\|Tips]] | $250 | `store.earnings` | — |
| [[#store.discount.card\|Discount card]] | $500 | `store.tips` | — |
| [[#store.patience\|Patience]] | $300 | `store.tips` | — |

## decor.wheel.spins

**Extra spin**

- **Descrição e efeito.** Mais giros na roda por ciclo.
- **Pré-requisito.** [[Melhorias - Loja#store.success.max|Success cap]] (`store.success.max`).
- **Preço-base por compra.** $1.000 → $2.000 → $4.000 → $8.000 → $16.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.expansion

**Store width**

- **Descrição e efeito.** Aumenta a largura da loja em células, expandindo para a direita.
- **Pré-requisito.** Sem carta anterior no cadastro.
- **Preço-base por compra.** $150 → $300 → $600 → $1.200 → $2.400 → $3.120 → $4.060 → $5.270 → $6.850 → $8.910 → $11.580 → $15.060 → $19.580 → $25.450 → $33.090 → $43.010 → $55.920 → $72.690 → $94.500 → $122.850 → $159.700 → $207.610 → $269.890 → $350.860 → $456.120.
- **Abre caminho para.** [[Melhorias - Loja#store.expansion.depth|Store depth]], [[Melhorias - Loja#store.robot.speed|Fast wheels]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.expansion.depth

**Store depth**

- **Descrição e efeito.** Aumenta a profundidade da loja em células, expandindo para o fundo.
- **Pré-requisito.** [[Melhorias - Loja#store.expansion|Store width]] (`store.expansion`).
- **Preço-base por compra.** $125 → $250 → $500 → $1.000 → $2.000 → $2.600 → $3.380 → $4.390 → $5.710 → $7.430 → $9.650 → $12.550 → $16.310 → $21.210 → $27.570.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.robot

**Extra robot**

- **Descrição e efeito.** Adiciona um robô programável. O arquivo a executar é escolhido no painel do projeto.
- **Pré-requisito.** [[Melhorias - Loja#store.robot.speed|Fast wheels]] (`store.robot.speed`).
- **Preço-base por compra.** $3.000 → $9.000 → $27.000 → $81.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## robot.capacity

**Carrying capacity**

- **Descrição e efeito.** Aumenta a quantidade de produtos que o robô consegue carregar.
- **Pré-requisito.** Sem carta anterior no cadastro.
- **Preço-base por compra.** $100 → $200 → $400 → $800 → $1.600 → $1.920 → $2.300 → $2.760 → $3.320 → $3.980 → $4.780 → $5.730 → $6.880 → $8.260 → $9.910 → $9.910 → $9.910 → $9.910 → $9.910 → $9.910.
- **Abre caminho para.** [[Melhorias - Loja#store.tables|Tables +1]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.tables

**Tables +1**

- **Descrição e efeito.** Acrescenta uma unidade de capacidade às mesas de frutas e verduras.
- **Pré-requisito.** [[Melhorias - Loja#robot.capacity|Carrying capacity]] (`robot.capacity`).
- **Preço-base por compra.** $150 → $300 → $600 → $1.200 → $2.400.
- **Abre caminho para.** [[Melhorias - Loja#store.truck|Truck +1]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido. Oculta em Endless pelo catálogo.

## store.truck

**Truck +1**

- **Descrição e efeito.** Aumenta a capacidade do caminhão por entrega.
- **Pré-requisito.** [[Melhorias - Loja#store.tables|Tables +1]] (`store.tables`).
- **Preço-base por compra.** $100 → $200 → $400 → $800 → $1.600 → $1.790 → $2.010 → $2.250 → $2.520 → $2.830 → $3.170 → $3.550 → $3.980 → $4.460 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000 → $5.000.
- **Abre caminho para.** [[Melhorias - Loja#store.truck.speed|Express delivery]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido. Oculta em Endless pelo catálogo.

## store.truck.speed

**Express delivery**

- **Descrição e efeito.** Reduz a duração da chegada, da manobra e da saída do caminhão.
- **Pré-requisito.** [[Melhorias - Loja#store.truck|Truck +1]] (`store.truck`).
- **Preço-base por compra.** $300 → $600 → $1.200 → $2.400 → $4.800.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido. Oculta em Endless pelo catálogo.

## store.robot.speed

**Fast wheels**

- **Descrição e efeito.** Reduz o tempo que os robôs levam para andar e virar.
- **Pré-requisito.** [[Melhorias - Loja#store.expansion|Store width]] (`store.expansion`).
- **Preço-base por compra.** $400 → $800 → $1.600 → $3.200 → $6.400 → $12.800 → $25.600 → $51.200 → $102.400 → $204.800.
- **Abre caminho para.** [[Melhorias - Loja#store.robot|Extra robot]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.customers

**Customer flow**

- **Descrição e efeito.** Reduz o intervalo médio entre chegadas de clientes.
- **Pré-requisito.** Sem carta anterior no cadastro.
- **Preço-base por compra.** $100 → $200 → $400 → $800 → $1.600 → $2.400 → $3.600 → $5.400 → $8.100 → $12.150 → $18.220 → $27.340 → $41.010 → $61.510 → $92.260 → $138.400 → $207.590 → $311.390 → $467.090 → $700.630.
- **Abre caminho para.** [[Melhorias - Loja#store.queue|Queue]], [[Melhorias - Loja#store.orders|Bigger orders]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.queue

**Queue**

- **Descrição e efeito.** Aumenta o número de clientes na fila de cada caixa.
- **Pré-requisito.** [[Melhorias - Loja#store.customers|Customer flow]] (`store.customers`).
- **Preço-base por compra.** $100 → $200 → $400 → $800 → $1.600 → $3.200 → $6.400 → $12.800 → $25.600 → $51.200.
- **Abre caminho para.** [[Melhorias - Loja#store.earnings|Revenue]], [[Melhorias - Loja#store.discount|Buy-in discount]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.earnings

**Revenue**

- **Descrição e efeito.** Aumenta o multiplicador do preço de venda.
- **Pré-requisito.** [[Melhorias - Loja#store.queue|Queue]] (`store.queue`).
- **Preço-base por compra.** $150 → $300 → $600 → $1.200 → $2.400 → $3.600 → $5.400 → $8.100 → $12.150 → $18.220 → $27.340 → $41.010 → $61.510 → $92.260 → $138.400 → $207.590 → $311.390 → $467.090 → $700.630 → $1.050.950.
- **Abre caminho para.** [[Melhorias - Loja#store.registers|Registers]], [[Melhorias - Loja#store.tips|Tips]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.discount

**Buy-in discount**

- **Descrição e efeito.** Reduz o custo de reposição dos produtos.
- **Pré-requisito.** [[Melhorias - Loja#store.queue|Queue]] (`store.queue`).
- **Preço-base por compra.** $200 → $600 → $1.800 → $5.400 → $16.200.
- **Abre caminho para.** [[Melhorias - Loja#store.success.max|Success cap]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido. Oculta em Endless pelo catálogo.

## store.success.max

**Success cap**

- **Descrição e efeito.** Eleva o teto da taxa de sucesso da loja.
- **Pré-requisito.** [[Melhorias - Loja#store.discount|Buy-in discount]] (`store.discount`).
- **Preço-base por compra.** $200 → $400 → $800 → $1.600 → $3.200 → $6.400 → $12.800 → $25.600 → $51.200 → $102.400.
- **Abre caminho para.** [[Melhorias - Loja#decor.wheel.spins|Extra spin]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.success.penalties

**Lighter penalties**

- **Descrição e efeito.** Reduz a perda de sucesso associada a penalidades.
- **Pré-requisito.** [[Melhorias - Loja#store.discount.card|Discount card]] (`store.discount.card`).
- **Preço-base por compra.** $500 → $1.000 → $2.000 → $4.000 → $8.000.
- **Abre caminho para.** [[Melhorias - Loja#store.success.gain|Success boost]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.success.gain

**Success boost**

- **Descrição e efeito.** Aumenta o ganho de sucesso.
- **Pré-requisito.** [[Melhorias - Loja#store.success.penalties|Lighter penalties]] (`store.success.penalties`).
- **Preço-base por compra.** $500 → $1.000 → $2.000 → $4.000 → $8.000 → $16.000 → $32.000 → $64.000 → $128.000 → $256.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.xp

**More experience**

- **Descrição e efeito.** Aumenta o ganho de experiência.
- **Pré-requisito.** [[Melhorias - Loja#store.patience|Patience]] (`store.patience`).
- **Preço-base por compra.** $200 → $400 → $800 → $1.600 → $3.200 → $6.400 → $12.800 → $25.600 → $51.200 → $102.400.
- **Abre caminho para.** [[Melhorias - Loja#racks.premium|Premium demand]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.orders

**Bigger orders**

- **Descrição e efeito.** Aumenta a quantidade média de itens por pedido.
- **Pré-requisito.** [[Melhorias - Loja#store.customers|Customer flow]] (`store.customers`).
- **Preço-base por compra.** $300 → $600 → $1.200 → $2.400 → $4.800 → $9.600 → $19.200 → $38.400 → $76.800 → $153.600.
- **Abre caminho para.** [[Melhorias - Loja#store.vending|Vending sales]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.vending

**Vending sales**

- **Descrição e efeito.** Aumenta as compras em máquinas de venda.
- **Pré-requisito.** [[Melhorias - Loja#store.orders|Bigger orders]] (`store.orders`). Nível 5 do jogador.
- **Preço-base por compra.** $250 → $500 → $1.000 → $2.000 → $4.000 → $8.000 → $16.000 → $32.000 → $64.000 → $128.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## racks.premium

**Premium demand**

- **Descrição e efeito.** Aumenta a chance de clientes comprarem produtos premium.
- **Pré-requisito.** [[Melhorias - Loja#store.xp|More experience]] (`store.xp`). Nível 6 do jogador.
- **Preço-base por compra.** $400 → $800 → $1.600 → $3.200 → $6.400 → $12.800 → $25.600 → $51.200.
- **Abre caminho para.** [[Melhorias - Loja#racks.elite|Elite demand]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## racks.elite

**Elite demand**

- **Descrição e efeito.** Aumenta a chance de clientes comprarem produtos de elite.
- **Pré-requisito.** [[Melhorias - Loja#racks.premium|Premium demand]] (`racks.premium`). Nível 8 do jogador.
- **Preço-base por compra.** $800 → $1.600 → $3.200 → $6.400 → $12.800 → $25.600 → $51.200 → $102.400.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.registers

**Registers**

- **Descrição e efeito.** Aumenta o limite de caixas que podem ser instalados.
- **Pré-requisito.** [[Melhorias - Loja#store.earnings|Revenue]] (`store.earnings`).
- **Preço-base por compra.** $3.000 → $9.000 → $27.000 → $81.000.
- **Abre caminho para.** [[Melhorias - Loja#store.door|Doors]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.door

**Doors**

- **Descrição e efeito.** Aumenta o limite de portas.
- **Pré-requisito.** [[Melhorias - Loja#store.registers|Registers]] (`store.registers`).
- **Preço-base por compra.** $15.000 → $45.000.
- **Abre caminho para.** Fim deste ramo no catálogo.
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido. A terceira entrada também exige largura mínima. Conferir o limite mostrado no mundo.

## store.tips

**Tips**

- **Descrição e efeito.** Aumenta a chance de receber gorjetas.
- **Pré-requisito.** [[Melhorias - Loja#store.earnings|Revenue]] (`store.earnings`).
- **Preço-base por compra.** $250 → $500 → $1.000 → $2.000 → $4.000 → $8.000 → $16.000 → $32.000 → $64.000 → $128.000.
- **Abre caminho para.** [[Melhorias - Loja#store.discount.card|Discount card]], [[Melhorias - Loja#store.patience|Patience]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.discount.card

**Discount card**

- **Descrição e efeito.** Aplica desconto nas compras de melhorias. Cada nível vale 5%, até 25%.
- **Pré-requisito.** [[Melhorias - Loja#store.tips|Tips]] (`store.tips`).
- **Preço-base por compra.** $500 → $1.000 → $2.000 → $4.000 → $8.000.
- **Abre caminho para.** [[Melhorias - Loja#store.success.penalties|Lighter penalties]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.

## store.patience

**Patience**

- **Descrição e efeito.** Aumenta a paciência dos clientes enquanto aguardam atendimento e abre consultas de espera. Libera Aumenta a paciência dos clientes enquanto aguardam atendimento e abre consultas de espera. Liga store.getWaitingCustomer e customer.getPatience.
- **Pré-requisito.** [[Melhorias - Loja#store.tips|Tips]] (`store.tips`).
- **Preço-base por compra.** $300 → $600 → $1.200 → $2.400 → $4.800.
- **Abre caminho para.** [[Melhorias - Loja#store.xp|More experience]].
- **A conferir no jogo.** Nome localizado, disponibilidade e preço exibido.
