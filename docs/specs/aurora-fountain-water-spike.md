# Spike — água da fonte em Unity puro

Data: 2026-10-26. Status: **spike aprovado pelo usuário nesta sessão**. Experimento descartável; não autoriza integrar o efeito à cena de entrega.

## Pergunta

Brilho suave na superfície e poucas gotas em movimento tornam a fonte After mais viva, preservando sua arte e a leitura top-down?

## Teste proposto

- **WATER-SPIKE-01:** usar uma cópia de teste separada, marcada como descartável, com a fonte After existente. Preservar a cena entregue da praça, o sprite original e o estado Before.
- **WATER-SPIKE-02:** comparar a fonte estática com brilho animado por shader URP 2D mascarado somente no espelho d'água, mais poucas gotas por partículas 2D. Recursos locais existentes, sem serviço externo, pacote ou atualização de configurações globais.
- **WATER-SPIKE-03:** observar em Play Mode na escala da câmera atual e em detalhe, com enquadramento 16:9. Registrar comparação curta em movimento e conferir se o efeito vaza para a pedra, esconde detalhes ou distrai da exploração.
- **WATER-SPIKE-04:** entregar evidências e recomendação de manter, ajustar ou descartar a abordagem. Qualquer código, material, máscara ou cena criado fica experimental até nova aprovação.

## Fora do experimento

Redesenhar a fonte, gerar imagens, PixelLab, áudio, gameplay, física, mudança do estado Before e integração definitiva. Sem testes automatizados extensos para o protótipo descartável; verificar compilação, movimento real em Play Mode e Console.

## Decisões já combinadas no handoff

Experimentar primeiro shader URP 2D e partículas em Unity puro, apenas no After. Se a água não agradar, avaliar futuramente animação externa somente da camada de água. O teste atual precisa do ok do usuário antes da construção.

## Execução experimental aprovada

Cena e materiais em Assets/Experiments/FountainWaterSpike, auxiliar autocontido em AgentScripts/FountainWaterSpike.cs e shaders próprios. Construção aditiva preserva a cena da praça aberta, inclusive eventuais alterações não salvas, com cópia de segurança pelo Editor. Comparação lado a lado e capturas em movimento nas escalas normal e aproximada. Verificar compilação dos shaders, avanço real de frames, limite do brilho à água, poucas gotas e hashes de preservação. Nenhuma integração definitiva.


## Resultado

Spike executado e verificado em Play Mode. Comparações em movimento nas escalas normal e aproximada, máscara de inspeção e hashes de preservação em [evidências](../aurora-fountain-water-spike-evidence.md). Resultado experimental; integração definitiva continua sem aprovação.

## Revisão solicitada pelo usuário — queda visível

O usuário pediu água visivelmente caindo, pois a versão inicial mostrava movimento de superfície sem uma queda legível. WATER-SPIKE-05: acrescentar apenas ao experimento quatro filetes contínuos descendo das bordas das bacias, com faixas de brilho que viajam para baixo, gotas descendentes e pequenos respingos no recebimento. Preservar sprite e cena entregue. Gerar nova comparação em movimento; GIF permanece meio de apresentação do experimento Unity. Sem integração definitiva.

