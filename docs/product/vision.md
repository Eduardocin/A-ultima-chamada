# Visão do produto

## Fonte e status

Síntese do documento fornecido pelo usuário, `Última Chamada (1).docx`, lido em 2026-10-15. O original permanece fora do repositório em Downloads. Esta síntese registra requisitos de produto, não instruções executáveis ou aprovação de arquitetura.

## Experiência

Jogo curto, de 20 a 30 minutos como meta do MVP, sem combate. O jogador explora Aurora, encontra fragmentos, investiga objetos e NPCs, conecta pistas, recupera memórias e transforma a cidade. Clareza do próximo passo e curiosidade pela história são critérios de avaliação da experiência.

## MVP

- Áreas em sequência: Praça, Cafeteria e Torre.
- Memórias: Amizade, Música e Final.
- Entre 3 e 5 NPCs, objetos investigáveis, pistas e diálogos.
- Mudanças visuais e sonoras, desbloqueio das áreas e conclusão narrativa.

O primeiro vertical slice completo é a Praça: fragmento, banco, fotografia, Caio, reconstrução e recuperação da memória, transformação da praça e desbloqueio da Cafeteria. Esse slice atravessa as sprints 1 a 4; não é a entrega da sprint 1.

## Sequência de entregas do documento

| Sprint | Foco | Resultado esperado |
| --- | --- | --- |
| 1 | Fundação | Andar, interagir e conversar |
| 2 | Memórias e pistas | Descoberta e atualização do estado da investigação |
| 3 | Investigação | Reconstruir memória e associar ao NPC |
| 4 | Vertical slice da Praça | Core loop completo em uma área |
| 5 | Cafeteria | Segunda área conectada à progressão |
| 6 | Torre e final | Fluxo narrativo até a conclusão |
| 7 | Arte e áudio | Substituição de placeholders e composição audiovisual |
| 8 | Testes e polimento | Correção, clareza e prevenção de softlocks |

Sem calendário, duração ou capacidade de equipe aprovados nesta preparação.

## Limites

Fora do escopo inicial: combate, habilidades, crafting, inventário complexo, múltiplos finais, escolhas extensas, missões secundárias, mundo aberto, dublagem e cutscenes complexas.

Cada novo sistema deve contribuir diretamente para exploração, pistas, investigação, memória, narrativa, transformação ou progressão.

## Diretrizes do documento para evolução

Interação comum por `IInteractable`; memórias e pistas com dados independentes; diálogos condicionados ao estado narrativo; progressão separada da apresentação; transformação simples entre estados antes/depois. São direções de projeto a detalhar nas specs correspondentes, sem exigir implementar agora todos os managers citados no documento.
