# ADR-002 — Protótipo separado da Praça explorável

Status: aceita com a aprovação da spec PLAZA-EXP pelo usuário nesta sessão, resposta «Pode continuar».
Data: 2026-10-22.

## Contexto

A arte da Praça foi validada em uma cena comparativa estática. O usuário escolheu prosseguir com mapa de 64×48 tiles. Este checkout tem movimento/entrada, mas não possui câmera de acompanhamento, diálogo ou memória integrados.

## Decisão

Criar PlazaExplorationPrototype separada de SampleScene e PlazaArtPrototype. Usar tiles físicos de uma unidade, estado Before, player com velocidade local 5 unidades/s, câmera própria 7,5 com contenção e colisões 2D. Preservar código/controles compartilhados e as cenas existentes. Comércio e pontos narrativos ficam provisórios.

## Alternativas consideradas

Mapa compacto 32×24 foi oferecido e o usuário escolheu 64×48. Substituir o laboratório de arte prejudicaria sua finalidade. Implementar memória/diálogo agora anteciparia escopo e sistemas ausentes.

## Consequências

O tamanho do piso real (76 px a 76 PPU) define a escala física sem forçar arte a 16×16. Os limites da câmera pertencem ao protótipo PLAZA-EXP; S01-CAM não muda. A fundação e o vertical slice narrativo continuam com aceites separados. O plano de implementação foi revisado e aprovado pelo usuário («Aprovado»); execução nativa autorizada neste checkout.

Requisitos afetados: PLAZA-EXP-01 a PLAZA-EXP-07. Não substitui ADR-001.
