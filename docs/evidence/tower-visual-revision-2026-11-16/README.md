# Evidências — revisão visual da Torre

Implementação iniciada em 2026-11-16. Preparação do commit e revisão estática em 2026-11-17.

**Atenção:** as capturas e os testes históricos abaixo pertencem à montagem registrada durante a implementação. A cena atual recebeu um fix separado de pickup/UI e vínculos órfãos em 2026-11-17. Os resultados atuais estão em [fix-validation.json](fix-validation.json); ver também [escopo e pendências do commit](../../sprints/sprint-06-commit-preparation.md). As capturas antigas não constituem aceite visual da composição atual.

[Auditoria estática da cena atual](current-static-audit.json), com hash do arquivo, objetos ausentes e contagens de referências nulas. Essa inspeção não executa o mapa.

## Apresentação registrada

- [Before — visão geral](before-overview-1920x1080.png) e [After — visão geral](after-overview-1920x1080.png).
- [Before — exploração](before-gameplay-1920x1080.png) e [After — exploração](after-gameplay-1920x1080.png).
- As mesmas quatro vistas em 1280 × 720 estão neste diretório.
- [Sino em Play Mode](bell-runtime.gif), [poses reais](runtime-poses-contact.png) e [tempos/âncoras](runtime-motion.json): 34 amostras, 4,187 s, índices 0 a 7 presentes e posições do eixo/altar constantes.
- As capturas estáticas foram renderizadas pela câmera para comparar composição. Não são capturas da aba Game com HUD; a tentativa de capturar a aba Game não encontrou render target aberto.

## Testes registrados

- **Fix em 2026-11-17: 20/20 EditMode e 11/11 PlayMode.** Inclui Torre e regressão `InvestigationFlowTests`. [Resultados e preservação](fix-validation.json).

- [Componentes EditMode — 23/23](tests-runtime-green.json).
- [Cena PlayMode — 7/7](tests-scene-current.json): piso, perímetro, referências-base, transição, recarga, percurso físico dos dois lados da plataforma e coleta/diálogo/liberação pelo fluxo existente.
- Arquivos terminados em `red.json` documentam falhas anteriores às implementações; não representam uma nova rodada de testes da cena atual.
- A rodada dirigida após o fix é registrada separadamente em `fix-validation.json`. Rodada completa do projeto e build standalone permanecem sem execução.

## Assets e geração

[Manifesto](generation-manifest.json), [prompts/parâmetros](prompts.md), [configuração das folhas finais](sequences.json), [entrada do sino](bell-source.png) e [metadados do recorte](bell-source.json).

O usuário autorizou a variação de acabamento somente nos quadros animados do sino. Os originais estáticos foram preservados. A sequência final usa os índices consecutivos 3 a 10 da primeira geração, a 6 FPS; a segunda tentativa foi rejeitada por não mostrar o balanço em profundidade. A integração da sequência não equivale a aceite visual final.

Os motes finais foram refeitos no PixelLab com pontos menores. Metadados/fontes selecionados de VFX estão em `vfx-source/`. URLs temporárias, quadros brutos e candidatos intermediários permanecem locais, não são dependências de execução. As folhas finais do jogo estão em `Assets/Art/Environment/Tower/Animations/`.

Backups e auxiliares temporários estão em `.superpowers/`, fora do conjunto versionável. O snapshot e a descrição do estado inicial estão em [baseline.md](baseline.md) e `baseline-layout.json`.

## Limpeza dos auxiliares

Builders/importador temporários da Torre, efeitos antigos substituídos, seus testes e o entry point do reparo foram arquivados fora de `Assets` e do commit. A cena entregue não depende dessas ferramentas. Foram preservados os transforms dos objetos existentes e as demais remoções atuais; somente pickup/UI foram recuperados do snapshot. O caminho antigo de captura que sobrescrevia o piso ampliado saiu do projeto. O teste do piso agora verifica os tiles realmente pintados.

## Aceite visual final

Em 2026-11-17 o usuário validou a cena no Unity, aprovou o resultado e autorizou commit e push da branch `codex/torre`. A validação dirigida permanece 20/20 EditMode e 11/11 PlayMode; o hash da cena conferido antes do commit corresponde ao relatório.
