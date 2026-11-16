# Painel Before / After da V2

Status: aprovado na conversa. Após explicar uma janela com dois botões, um único mapa e troca de sprites/tiles preservando posições, o usuário autorizou «adicione». Execução inline nesta sessão; sem nova pausa de escolha de método/plano.

## Escopo e escolhas

- **PAINEL-01:** janela acessível por `Aurora > Mapa > Before e After`, dois botões Before/After e estado atual. Funciona na Scene fora do Play. UI Toolkit/CreateGUI proposto pelo agente por ser ferramenta nova do Editor; nenhum Canvas ou mapa duplicado.
- **PAINEL-02:** atuar somente na PlazaTerrainV2Prototype aberta. Trocar os pares aprovados de terreno, árvores, fonte, prédios e decoração/mobiliário; atualizar água/luzes pelos controladores existentes. Não depender de arquivos temporários em Logs nem de AgentScripts para funcionar. Usar configuração própria sob Assets/Editor, derivada dos pares aprovados.
- **PAINEL-03:** preservar objetos, GUIDs, transforms, células pintadas/adicionadas, colisores, entrada, Elias e câmera. Não reconstruir layout nem reaplicar coordenadas de baseline. Trocar tiles existentes conservando matrix/flags e cores personalizadas; converter apenas os tints padrão conhecidos de cada estado. Objetos sem par reconhecido permanecem iguais. Instâncias duplicadas de peças com par inequívoco também alternam.
- **PAINEL-04:** Undo/Redo para a troca visual; não salvar automaticamente nem reabrir a cena. Edições de posição feitas entre trocas permanecem. Mudanças podem ser salvas pelo usuário com Ctrl+S.
- **PAINEL-05:** botões desabilitados em Play/transição, V2 ausente ou contexto inválido; informar como resolver. Validar pares necessários antes de mutar e rejeitar falha sem troca parcial. Não abrir outra cena automaticamente.
- **PAINEL-06:** verificar ida/volta e Undo em cópias temporárias da V2 no Editor; conferir a janela e comparação real na Scene. Não executar regressão em mapas antigos. Preservar autoria/stage; não atualizar pacotes/configuração global, gerar imagens, fazer commit/push/merge. Entregar com janela aberta e estado original restaurado.

## Abordagens

Escolhida: ferramenta Editor sobre um mapa, usando sprites/tiles existentes. Duplicar Before/After inteiro foi descartado na explicação ao usuário por duplicar manutenção/posições; troca manual peça a peça não atende a comparação completa solicitada. A implementação troca referências das células atuais e não chama os antigos métodos Paint que reconstruíam o layout.
