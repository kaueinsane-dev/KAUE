# KAUE - Resumo final do jogo completo

Jogo de terror 3D para Android, em primeira pessoa, Unity 2022.3 LTS.
Protagonista Kaue, baseado nas fotos dele: cabelo curto cacheado,
camisa amarela e azul, tatuagem no rosto e no pescoço.
Duração: cerca de 30 minutos na primeira vez.

## O que o jogo tem

### Fase 1 - Casa, movimento e save
- Casa abandonada com sala, cozinha, corredor, quarto 1, banheiro,
  quarto 2, sótão e porão, com escadas, portas, móveis e luzes fracas.
- Kaue em primeira pessoa: andar (WASD / joystick), correr (Shift /
  botão CORRER), olhar com o mouse ou arrastando na tela, head bob leve.
- Lanterna com bateria que drena, pisca abaixo de 20% e apaga em 0%.
  Pilhas espalhadas pela casa recarregam +50%.
- Interação: olhar e apertar E (PC) ou INTERAGIR (celular) para abrir
  portas, pegar pilhas, ler bilhetes e acender luzes.
- Menu inicial com JOGAR, CONTINUAR, Configurações (qualidade Baixo /
  Médio / Alto, sensibilidade, volume, apagar save). Pausa com ESC
  ou botão de pausa, com save automático.
- Save em JSON: posição, direção, bateria, pilhas, portas abertas,
  portas destrancadas, chaves, bilhetes lidos e configurações.
  CONTINUAR volta exatamente de onde parou.

### Fase 2 - Terror, chaves, criaturas, sustos e história
- 3 chaves: Chave do Banheiro (sala), Chave do Porão (quarto 1),
  Chave do Sótão (quarto 2). Portas trancadas só abrem com a chave certa.
  Sem a chave, aparece "Preciso da Chave do Porão".
- A Sombra: figura alta encapuzada, manto longo, olhos vermelhos,
  fumaça na base, flutua, aparece e some com fade. Aparece de vez em
  quando, observa, persegue se olhar por 2,5 segundos, some com a
  lanterna, faz passos e respiração. Se encostar, jumpscare e Game Over.
- Sustos e sons: passos do Kaue, respiração da criatura, porta rangendo,
  susto na porta errada (PortaQuarto2), luz piscando, música tensa que
  aumenta quando a criatura aparece, jumpscare com tela tremendo e som alto.
- História em 4 bilhetes: a família que sumiu, os sussurros, O Vigia
  e a fuga pelo sótão. Ler pausa o jogo e mostra o texto em tela cheia.
- Objetivo na tela: bilhetes (0/4), depois "Encontre a Chave do Sótão",
  depois "Abra a Porta do Sótão".
- Final: pegar a Chave do Sótão e abrir a Porta do Sótão mostra
  "Você escapou!" e volta para o menu, apagando o save.

### Fase 3 - Celular
- Joystick virtual no canto inferior esquerdo, com zona morta.
- Arrastar na metade direita da tela para olhar, sem girar a câmera
  ao tocar nos botões.
- Botões na tela: CORRER (grande, segurar), LANTERNA (ON/OFF),
  AGACHAR (tocar para agachar/levantar), INTERAGIR e PAUSAR.
- Tela cheia, celular não apaga a tela, 60 FPS.
- Gráfico realista: anti-aliasing 4x, sombras suaves, HDR, neblina,
  material liso na sombra. Guia em GRAFICOS-REALISTAS.md.
  Para a sombra ficar 10/10, arraste um modelo FBX no campo
  Creature Model do ShadowCreature.

### Fase 4 - Final e polimento
- Menu com KAUE em vermelho sangue, piscando, e o subtítulo
  "A casa não te deixa sair...".
- Game Over: "GAME OVER - A sombra te pegou", com Tentar de Novo
  (volta para o último save) e Voltar ao Menu (sem apagar o save,
  para o CONTINUAR funcionar).
- Você Escapou: tela com contagem de 4 segundos e volta ao menu.
- Casa mais escura e assustadora: luz ambiente mais escura, neblina
  mais densa, luzes mais fracas e uma luz piscando sozinha de vez em quando.

## Arquivos do projeto

- Pasta do projeto: `~/workspace/kaue-jogo-fase1/KAUE-Fase1/`
- Scripts: `Assets/Scripts/` - 35 scripts, todos revisados, sem erro.
- Guias na pasta do projeto:
  - `GUIA-APK-ANDROID.md` - como gerar o APK e instalar no celular.
  - `GRAFICOS-REALISTAS.md` - como deixar o gráfico realista, sem quadrado.
  - `CHECKLIST-TESTE-FASE2.md` - checklist de teste da Fase 2.

## Como gerar o KAUE.apk e instalar no celular

1. No Unity Hub, instale o módulo **Android Build Support** com SDK,
   NDK e OpenJDK na versão Unity 2022.3 LTS.
2. No Unity, abra o projeto `KAUE-Fase1`.
3. File > Build Settings > **Android** > **Switch Platform**.
4. Na mesma janela, adicione as cenas `MainMenu` (primeiro) e `Game`.
5. Player Settings: Product Name **KAUE**, Package Name
   `com.kauegames.kaue`, orientação Landscape, Minimum API 24,
   Scripting Backend **IL2CPP**, arquiteturas só **ARM64**.
6. File > Build Settings > **Build**, salve como `KAUE.apk`.
7. Copie o APK para o celular (USB, Drive ou WhatsApp), toque no
   arquivo, permita instalar de fontes desconhecidas e instale.
8. Abra o jogo KAUE, toque em JOGAR e jogue em tela cheia, deitado.

## Controles no celular

- Joystick (canto inferior esquerdo): andar.
- Arrastar na metade direita da tela: olhar.
- CORRER (canto inferior direito, botão grande): segurar para correr.
- LANTERNA: tocar para ligar/desligar.
- AGACHAR: tocar para agachar, tocar de novo para levantar.
- INTERAGIR: aparece quando olha para porta, chave, pilha ou bilhete.
- Pausar (canto superior direito): pausa e salva.
