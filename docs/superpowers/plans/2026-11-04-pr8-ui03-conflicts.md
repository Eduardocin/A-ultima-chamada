# PR 8 + UI03: plano de conciliação (2026-11-04)

Base: PR 8 em 2ecbcec; development em db6869e (PR 10).
Decisão vigente: preservar HUD e três pistas do PR 8, saídas norte/sul; incorporar áudio e pausa de UI03. O usuário escolheu os textos novos de UI03.

1. Integrar development no checkout isolado da branch codex/aurora-large-map. Resolver os conflitos de cena, assets e teste mantendo a cena completa do PR 8 como base; selecionar textos UI03 e manter três requiredClues e openingFragment. Não editar YAML Unity manualmente.
2. Usar o Editor do checkout isolado para executar a autoria idempotente de AgentScripts/Ui03Setup.cs na PracaTeste. Preservar o HUD e acrescentar AudioManager, PlazaMusic, efeitos, sino, ambiente da fonte, EventSystem e PauseMenu. Ajustar o script de autoria ou testes apenas se houver incompatibilidade comprovada.
3. Atualizar ADR-011 e o registro de resolução com a precedência UI03, alterações e limites.
4. Conferir estaticamente índice sem conflitos, referências de cena, três pistas, textos, branch e diff. Não rodar Test Runner, Play Mode ou build por preferência expressa do usuário. Solicitar validação manual no Unity após a autoria.

Arquivos esperados: Assets/Scenes/PracaTeste.unity; Assets/ScriptableObjects/Investigation/{Clue_photo,Memory_friendship}.asset; AgentScripts/Ui03Setup.cs se necessário; Assets/Tests/PlayMode/InvestigationFlowTests.cs; docs/decisions/ADR-011-pr8-conflict-resolution.md e registro da integração. Dependências: UI03 spec aprovada, ADR-011, Unity Editor do checkout isolado.
