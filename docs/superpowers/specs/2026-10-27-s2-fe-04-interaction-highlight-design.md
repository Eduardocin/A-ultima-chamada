# S2-FE-04 — Destaque do alvo interativo

Status: aprovada pelo usuário em 2026-10-27. Escolha visual: camada luminosa discreta sobre o sprite.

## Intenção

Ao se aproximar de objetos interativos na exploração, o jogador identifica visualmente qual deles receberá a próxima interação. O destaque deve acompanhar a seleção já feita por `PlayerInteraction`, sem alterar o contrato `IInteractable` nem o estado de exame/coleta.

## Comportamento proposto e critérios de aceite

- **FE04-01 — Alvo único:** somente o `CurrentTarget` elegível de `PlayerInteraction` recebe o destaque. A seleção continua baseada na distância ao ponto de interação e mantém a regra atual de empate. Trocar o alvo apaga o destaque anterior e acende o novo no mesmo refresh.
- **FE04-02 — Limpeza:** sem alvo, fora de alcance, indisponível, coletado, durante diálogo, com controle travado ou com `PlayerInteraction` desabilitado, o destaque fica apagado. Volta quando houver alvo elegível após a liberação.
- **FE04-03 — Visual:** uma camada translúcida de tom quente acompanha o sprite do alvo, inclusive se ele mudar durante animação/exame. O efeito não altera `SpriteRenderer.color`, `sprite` ou material do objeto original; não oculta a aparência de “examinado”. Alvos sem sprite configurado continuam interativos e sem erro.
- **FE04-04 — Integração:** os interativos visíveis de teste na `Foundation` e na `PracaTeste` recebem a configuração do destaque no Editor, incluindo objetos de pista, fragmento e NPC, onde presentes. O prompt e o despacho de E continuam apontando para o mesmo alvo destacado.
- **FE04-05 — Verificação:** testes PlayMode cobrem aquisição, troca entre candidatos, empate estável, perda de elegibilidade, diálogo/trava e preservação da cor/sprite original. A inspeção visual em Play Mode confirma legibilidade e ausência de erro no Console nas cenas de teste.

## Abordagens consideradas

- **Camada luminosa separada — escolhida pelo usuário.** Permite um sinal visual uniforme sem disputar a cor que `InspectableObject` usa para marcar exame. Exige uma referência de apresentação para cada prefab/cena visível.
- **Contorno:** delimita melhor sprites escuros, mas requer shader ou geometria adicional e mais trabalho de ajuste em pixel art e sprites animados.
- **Tingir o sprite original:** configuração simples, porém pode sobrescrever a cor de exame e exige restaurar corretamente mudanças que aconteçam enquanto o alvo está destacado.

## Desenho técnico proposto

Um componente de apresentação do alvo mantém a camada separada e controla sua visibilidade. `PlayerInteraction` anuncia mudanças por `TargetChanged`; um apresentador ligado ao Player acompanha esse evento e liga apenas a apresentação do alvo corrente. O componente de apresentação segue o `SpriteRenderer` fonte sem escrever nele. As referências são explícitas nos prefabs/cenas; nenhum manager global ou busca recorrente pela cena é necessário. A ausência do componente de apresentação não impede a interação.

## Fora do escopo

Alterar alcance/prioridade da seleção, adicionar som ou animação elaborada, redefinir arte, alterar `IInteractable`, integrar PRs na `development` e concluir S2-FE-05.

## Restrições e dependências

Manter os contratos entre eixos e os GUIDs existentes. Editar prefabs/cenas pelo Unity Editor ou ferramenta suportada. Preservar alterações locais do usuário. O aceite visual depende de execução no Editor.
