# Hierarquia do chão — peças que faltam

2026-10-23. Requisitos GROUND-01..04 e decisão D5 de [aurora-ground-hierarchy](specs/aurora-ground-hierarchy.md): nenhuma arte nova nesta fase. Esta lista registra o que o tint por célula não resolve, para a decisão de uma fase posterior. Nada aqui está aprovado para produção ou geração.

## O que o tint resolveu

A cena `PlazaTerrainV2Prototype` usa os 12 `Stone` V2 com cor por classe: periferia escurecida, caminho sem tint, pátio levemente quente e anel escuro (valores em [aurora-ground-hierarchy-layout.json](aurora-ground-hierarchy-layout.json)). Na vista geral, o eixo de entrada, o pátio da fonte e as ligações às regiões se leem sem rótulos, em Before e After. A diferença é de tom, não de material: de perto, caminho e periferia continuam sendo a mesma pedra.

## Peças existentes avaliadas

| Peça | O que é | Veredito |
|---|---|---|
| `PathBorders`, `CircleBorder`, `CircleInnerBorder`, `PathStone`, `CircleCourt` (`Plaza/LevelDesign`) | Malhas procedurais com materiais de cor chapada (`LDBorderMaterial`, `LDCentralMaterial`, `LDPathMaterial`), do `SurfaceGeometry` da revisão PLAZA-LD | Não usar: são geometria de blockout, e o ADR-004 desativou esse grupo na cópia V2 |
| `LDCourtStone`, `LDGroundStone`, `LDPathCoverage` | Tiles do mesmo sprite `LDStoneNeutralA` com cores diferentes | Mesma técnica do tint atual, em outra pedra; não acrescentam material |
| `Stone_00..11` (V2) | Uma pedra quadrada com contorno escuro e medalhão por célula; variantes quase idênticas | Base atual; o contorno por célula forma a grade visível (D4, fora desta fase) |
| `GrassOnStoneCurbed` (V2) | Bordas grama↔pedra com meio-fio, máscara NESW | Só serve para canteiros; não há equivalente caminho↔pedra |

## Peças que faltam

Todas no formato do terreno V2: 64×64 px, 64 PPU, Point, sem compressão, um par Before/After por peça com o mesmo recorte e pivô, emendas testadas em mosaico 3×3.

1. **Pedra de caminho** (4 variantes): material diferente da periferia (lajota alinhada ou mais clara), para o caminho se distinguir pela textura, não só pelo tom.
2. **Borda caminho↔periferia** (16 máscaras NESW, como `GrassOnStoneCurbed`): meio-fio fino que desenha a beira do caminho. Sem ela, a borda é um degrau de cor em escada.
3. **Pátio e anel circulares**: peças radiais (medalhão central e arcos em 8 orientações, ou quadrantes de 3×3). Hoje o anel é um octógono em degraus de uma célula.
4. **Pedra base sem contorno por célula**, ou peças 2×2 com junta interna: remove a grade regular que domina o chão em qualquer tom (D4, fase 1 ou fase de arte).
5. **Transição pátio↔caminho** (opcional): peça de junção nos quatro acessos ao pátio.

## Origem possível

A prancha `Assets/Art/Environment/Plaza/Source/ChatGPT Image Oct 22, 2026, 06_00_35 PM-1.png` contém pisos, caminhos, medalhão circular e bordas ([inventário](plaza-art-inventory.md)), mas nenhuma peça foi certificada como seamless. Recortar dessa prancha cria derivados e exige aprovação do usuário, assim como gerar peças (spike PixelLab discutido em D5).
