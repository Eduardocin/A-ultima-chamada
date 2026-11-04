# Village Furniture Implementation Plan

> **For agentic workers:** Use superpowers:executing-plans inline; implementação autorizada nesta sessão pelo usuário. Um único review independente ao final. Sem commit/push/merge.

**Goal:** Restaurar no After os 11 bancos e 34 muretas da V2 com as duas artes aprovadas.

**Architecture:** Acrescentar 45 pares ao `VillageDecorPresentation` existente, sem novo comportamento runtime. Editor helper protege a cena e importa somente novos After; Before aponta aos assets originais.

**Tech Stack:** Unity6000.5.9f1, URP2D existente, Unity Test Framework, Pipeline CLI.

**Spec:** `docs/superpowers/specs/2026-10-27-aurora-village-furniture-design.md`.

## Global Constraints

- Somente PlazaTerrainV2Prototype, posições atuais, física/materiais/controles/configurações preservados. Cena/prefab/importadores apenas pelo Editor.
- Duas amostras já aprovadas; zero novas gerações. Saldo37, reserva20 personagem.
- Before preserva sprites antigos; After usa cópias dos PNGs aprovados, com GUIDs novos. Largura e linha de apoio compatíveis, sem esticar.
- Somente testes Village e integrações pertinentes à V2; nenhum mapa antigo ou suíte integral. Salvar Before.

## Review Focus

1. Adição das ligações deve preservar os pares existentes, inclusive a vegetação e os 14 postes.
2. Pareamento deve encontrar também muretas/bancos dos grupos Landscape, sem depender de nomes históricos ou posição.
3. Footprint/pivô podem divergir entre PNGs de dimensões diferentes; conferir largura e apoio com alpha sólido e teste de importação.
4. Round trip/desativação deve restaurar todos os 45 sprites sem trocar transform/material/collider/order.
5. Novas edições do usuário devem ser protegidas antes de salvar, sem restaurar snapshots históricos.

### Task 1: Integrar e verificar mobiliário

**Files:** criar `AgentScripts/VillageFurnitureIntegration.cs`, `Assets/Tests/PlayMode/VillageFurnitureTests.cs`, dois PNGs/metas em `Assets/Art/Environment/Plaza/VillageFurniture/After`; alterar somente a cena V2 pelo Editor e documentação de evidências.

**Interfaces:** helper `Backup()`, `Integrate()`, `Validate()` e `Finish()` retornam string; testes usam componente existente `RefreshPresentation()` e campos Binding renderer/before/after/light.

- [x] Backup pelo Editor da cena atual e manifesto com os 45 apoios, materiais e colliders. Esperado: cena identificada, EditMode/Before; baseline atual protegido antes de importação/testes.
- [x] Escrever dois PlayMode testes da cena salva: todos os45 mudam/restauram com física invariável e desativação; pares têm largura/pivô de apoio compatíveis e referências válidas. Rodar filtro VillageFurniture; esperado RED por ausência das ligações/After.
- [x] Importar as duas artes aprovadas pelo Editor (Point, Uncompressed, sem mipmaps), preservando largura de mundo e apoio sólido. Anexar45 bindings sem mudar runtime ou pares anteriores, salvar Before.
- [x] Rodar VillageFurniture novamente; esperado2/2 GREEN. Rodar Village completo; esperado11/11, incluindo9 existentes.
- [x] Capturar Before/After de banco+mureta juntos na V2, entrar em Play para comprovar avanço, água/luzes/presentation coexistindo; finalizar EditMode/Before com preservação e referências verificadas.
- [x] Registrar resultados, cota e limitação do percurso anterior. Review independente desta extensão e integração Village. Nenhum teste antigo de mapa ou nova geração.

## Self-review

MOB01 troca/retorno nos testes; MOB02 arte aprovada + captura contextual; MOB03 backup e comparação da física/apoio; MOB04 nenhuma geração; MOB05 testes V2 e condição final. Não há interface nova consumida por runtime.
