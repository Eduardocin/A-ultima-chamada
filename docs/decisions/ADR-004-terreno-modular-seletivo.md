# ADR-004 — Terreno modular seletivo na cópia da praça

Data: 2026-10-23. Status: aceita pela instrução do usuário para aplicar as partes boas e adiar os arbustos com recortes ruins.

Contexto: a amostra Aurora Terrain v2 confirmou o piso modular e transições, mas a revisão da vegetação encontrou contornos cortados e pares incompatíveis. O usuário autorizou aproveitar o material aprovado.

Escolha: expandir somente a cópia PlazaTerrainV2Prototype para 64×48 células, pedra contínua até a fonte, sete canteiros recortados, overlays esparsos e dois exemplares do par Shrub_00. Desabilitar a apresentação do terreno anterior e remover os arbustos/hedges antigos soltos com sua colisão nessa cópia. Preservar árvores, floreiras, arquitetura, apoios e componentes de gameplay.

Alternativas consideradas: duplicar toda a vegetação importada ou reparar os PNGs agora. Adiadas conforme a seleção solicitada. Manter somente a amostra não atenderia à aplicação aprovada.

Correção solicitada pelo usuário durante a execução: fonte e 65 árvores também acompanham os pares Before/After existentes. Dois derivados de importação ajustam PPU/pivô da fonte e da árvore maior sem alterar os pixels originais. A fonte conserva a largura e o apoio; sua altura varia discretamente conforme o desenho do par. Transforms e colisão não mudam.

Consequências: terreno e vegetação V2 compartilham células, pivôs e footprints. A comparação inclui a fonte e as árvores; outros objetos antigos não precisam acompanhar o estado. Nenhum sistema narrativo, mudança de pipeline ou integração na cena original está incluído. A cópia salva independe dos auxiliares de autoria. Arbustos rejeitados permanecem importados sem uso na revisão.

Requisitos: FULL-01..06. [Spec](../specs/aurora-terrain-v2-expansion.md), [plano](../superpowers/plans/2026-10-23-aurora-terrain-v2-expansion.md) e [evidências](../aurora-terrain-v2-world-evidence.md).
