# Revisão visual dos pares — 2026-11-01

MAP-01..03, solicitados após o usuário observar objetos presos no Before/After. Inspeção e autoria realizadas no Editor, sem Play Mode, caminhada ou nova execução de testes nesta revisão. A cena estava salva em After e fora do Play; as árvores e borboletas ficam estáticas nessa prévia por projeto. O movimento em Play já havia sido capturado em `evidence/plaza-restored-fauna/` antes deste pedido.

Inventário encontrou **36 objetos duplicados sem referências na apresentação da partida**, apesar de suas famílias já terem variantes aprovadas:

| Família | Objetos corrigidos |
| --- | ---: |
| Árvores | 2 |
| Construção do terraço | 1 |
| Postes, incluindo suas luzes | 5 |
| Bases de canteiro | 3 |
| Flores/arbustos | 7 |
| Vasos retangulares | 9 |
| Bancos | 5 |
| Muros | 4 |

As duplicações eram reconhecidas pela troca de prévia do Editor, mas não constavam nos arrays serializados usados pela partida. Foram adicionadas 31 ligações de sprites e cinco ligações de decoração/luz. Removidos 27 slots com renderer vazio, deixados por objetos apagados anteriormente; nenhuma geometria foi apagada. Transforms preservados, telhados do usuário sem nova autoria. Relatório por objeto em `evidence/plaza-pair-audit/repair.json`.

Comparação do mapa completo e recortes oeste/leste: `map-before.png`, `map-after.png`, `west-before.png`, `west-after.png`, `east-before.png`, `east-after.png`. Imagens visualizadas após a captura. `visual-comparison.json` registra em ambos os estados: zero sprites com estado incorreto entre os pares conhecidos, zero objetos visíveis com par aprovado sem ligação e zero problemas de pares de tiles. A prévia After foi restaurada e salva.

Exceções explícitas: três barris, três caixas e duas cercas não possuem variante After e conservam sua arte. Isso é falta de variante artística, não erro de ligação. Caio/Elias não têm transformação de personagem nesta entrega. Carta e foto são controladas por MemoryPickup/ClueObject; o portão, por MemoryGate durante a recuperação da memória. Não criar pares falsos para esses elementos.

Não houve build, teste automatizado ou percurso físico depois desta alteração de referências, conforme instrução do usuário. Os 1+3 testes documentados na integração são anteriores a esta última revisão visual. Duplicações futuras devem ser ligadas à apresentação; `AgentScripts/PlazaPairAudit.cs` permite inventariar e completar novamente as referências pelo Editor.

Atualização posterior solicitada pelo usuário: as três variantes artísticas de barris/caixas/cercas foram criadas e ligadas aos oito objetos em `plaza-restored-props-evidence.md`. A exceção de arte registrada acima permanece como histórico do inventário inicial e não descreve mais essas famílias na cena atual.
