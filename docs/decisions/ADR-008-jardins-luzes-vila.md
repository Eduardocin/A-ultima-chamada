# ADR-008 — Jardins e luzes locais da vila

Data: 2026-10-27. Status: aceita pela aprovação da spec VILA e implementação nesta sessão. Fonte aceita visualmente pelo usuário em `after-source.png`.

## Contexto

A V2 precisava de mais ornamento floral e luz acolhedora, seguindo a referência da vila. O usuário reposicionou objetos e restringiu a execução à `PlazaTerrainV2Prototype`.

## Decisão

Preservar a autoria atual com backup e snapshot próprios. Acrescentar faixas florais baixas nos quatro setores da fonte e jardins existentes, três floreiras e dois postes. Iluminar os 12 postes atuais e os dois novos por `Light2D` filhas, sem mudar materiais ou renderer. Manter a claridade com Global Light2D branca local à cena, validada por comparação sem diferença de pixels.

Apresentação explícita por pares Before/After e referência à fonte, como na água: Before seco/apagado; After florido/iluminado. Componente ausente de referência falha apagado. Salvar Before. Sem dia/noite ou estado global.

## Alternativas

Somente sprites decorativos não iluminariam o chão. Escurecer a praça, mudar renderização global ou criar ciclo de horário não atendia ao escopo. Reaproveitar recortes contaminados foi rejeitado; uma geração PixelLab produziu a floreira After limpa, mantendo 20 gerações para personagem/animações.

## Consequências e validação

Novos objetos são editáveis no Editor e as luzes acompanham seus postes. Há custo de 14 luzes locais; amostras do Editor estão registradas, sem promessa de FPS de build. O mecanismo segue o sprite da fonte apenas neste protótipo; progressão narrativa continua fora de escopo. Testes/limitações e aceite em [evidências](../aurora-village-dressing-evidence.md). Requisitos VILA-01 a VILA-07.
