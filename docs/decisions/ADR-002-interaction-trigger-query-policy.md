# ADR-002 — Política de triggers na consulta de interação

Data: 2026-10-15.
Status: aceita pelo usuário durante a implementação da tarefa 3.
Requisito relacionado: S01-INT.

## Evidência

No Unity 6000.5.9f1, consulta OverlapCircle com ContactFilter2D.useTriggers=true retornou um trigger quando Physics2D.queriesHitTriggers=true e nenhum quando false. O diagnóstico reproduziu o resultado nas APIs por lista e coleção nativa, restaurando o valor global ao terminar.

A premissa técnica original do plano de independência da configuração global não é suportada pelo comportamento observado. A spec não exige alvos configurados como triggers nem alteração global de física.

## Decisão aprovada

Preservar a configuração do projeto e documentar que triggers seguem queriesHitTriggers. O filtro local permite triggers quando a configuração global permite. Colliders sólidos na máscara continuam elegíveis. O componente de interação não modifica essa configuração.

O usuário escolheu explicitamente essa opção entre preservar a política global e restringir alvos somente a colliders sólidos. Atualizar plano e teste técnico de triggers conforme essa decisão; manter a falha anterior nas evidências. Não alterar os critérios de aceite da spec.

## Consequências

Na tarefa 5, usar colliders sólidos ou conferir a política global existente ao configurar um alvo trigger. Se o projeto desabilitar consultas de triggers, esses alvos não terão prompt nem serão selecionados; o comportamento passa a ser documentado e testado. Não atualizar Editor ou pacote para contornar essa característica.
