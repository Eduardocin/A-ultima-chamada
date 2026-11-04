# Vida na Praça restaurada — 2026-11-01

Pedidos do usuário: borboletas azuis no depois, vasos com versão restaurada e árvores com movimento perceptível. Telhados retirados do escopo: o usuário os ajustou; preservar a cena aberta e não executar novamente a autoria dos telhados.

- **FAU-01:** borboletas azuis pequenas, batendo asas e voando em trajetórias curtas junto aos jardins, exclusivamente no After. Escolha de implementação: quatro grupos de três, malha colorida local, sem física, interação ou novas dependências. No Before/desativação, ocultar; fora da câmera, não renderizar.
- **VAS-01:** vasos redondos secos recebem flores e folhas no After, preservando recipiente, apoio, posição, escala e colisão. Completar também os vasos retangulares secos que ainda não possuem par. Troca reversível no painel e na recuperação da memória.
- **ARV-05:** aumentar moderadamente o vento para ser legível no zoom atual: deslocamento máximo aproximado de 0,06 unidade no Before e 0,09 no After. Manter copa animada, base fixa, fases diferentes, pétalas apenas no After. Não alterar câmera/escala das árvores nem configurações globais de execução.

Os requisitos acima vêm dos pedidos expressos; contagem de borboletas, trajetórias e intensidade são escolhas locais de implementação. A geração do vaso usa o sprite seco como referência; não substituir os vasos floridos já existentes.

Plano (skills writing-plans e executing-plans; execução inline):
1. Preservar backup da cena aberta incluindo ajustes do usuário nos telhados.
2. Diagnosticar tempo/shader das árvores; atualizar apenas intensidades serializadas e conferir movimento em frames reais.
3. Criar BlueButterflyFlight e material/malha locais pelo Editor; ligar os quatro grupos à fonte After e à câmera existente.
4. Importar variante florida por TextureImporter e completar pares de apresentação/configuração/referências da V2 pelo Editor. Não reconstruir cenário.
5. Uma verificação dirigida de Before/After, voo/limpeza, vasos, referências e preservação de telhados/colisores. Sem suíte completa. Registrar evidência e limites.
