# KAUE - Checklist de teste da Fase 2

Faça nesta ordem. Marque [x] quando passar. Se um item falhar, anote
o que aconteceu e pare por ali, para não testar em cima de um erro.

## Antes de começar

- [ ] No Unity, abra o projeto `KAUE-Fase1`, cenas `MainMenu` e `Game`
      em File > Build Settings, `MainMenu` primeiro.
- [ ] **Apague o save antigo:** no menu, Configurações > Apagar Save.
      O formato do save mudou (DoorId e bilhetes), e um save velho
      não restaura as portas certas.
- [ ] Na cena `Game`, confira os GameObjects: `StoryManager`,
      `NoteReader`, `ObjectiveUI`, `AudioManager`, `ScareManager`,
      `Sombra`, `GraphicsSetup`. O `Player` tem `PlayerFootsteps`
      e a Main Camera tem `CameraShake`.
- [ ] Aperte Play no Editor (PC) para testar com teclado e mouse
      antes de gerar o APK.

## 0. Menu e objetivo

- [ ] No menu, clique JOGAR. O jogo começa na entrada da casa.
- [ ] No topo da tela aparece: `Objetivo: Encontre os bilhetes da família (0/4)`.
- [ ] Ande com WASD e olhe com o mouse. O joystick não aparece no PC.
- [ ] Aperte F: a lanterna apaga e acende, com som de clique.

## 1. Chave

- [ ] Vá para a sala (oeste). Olhe para a chave dourada na mesa.
      O botão INTERAGIR aparece com `Pegar Chave do Banheiro`.
- [ ] Aperte E. Tem que aparecer `Pegou a Chave do Banheiro`,
      a chave some do chão e o inventário mostra `Chaves: Chave do Banheiro`.
- [ ] Vá para o banheiro (porta em x -5.5, z 2). Sem a chave, ao tentar
      abrir, tem que aparecer `Preciso da Chave do Banheiro` e a porta
      não abre.
- [ ] Com a chave, a porta destranca, mostra `Destrancou com Chave do Banheiro`
      e abre com som de rangido.
- [ ] Pegue a Chave do Porão no quarto 1 e a Chave do Sótão no quarto 2
      (andar de cima). Cada uma mostra a mensagem certa ao pegar.

## 2. Bilhete

- [ ] Na sala, perto do sofá, olhe para o papel branco no chão.
      O botão INTERAGIR aparece com `Ler bilhete`.
- [ ] Aperte E. O texto do Bilhete 1 aparece em tela cheia e o jogo pausa.
      O botão INTERAGIR some enquanto lê.
- [ ] Clique Fechar (ou aperte E). O painel fecha, o jogo volta,
      e o botão INTERAGIR volta a mostrar `Ler bilhete` (não `Fechar bilhete`).
- [ ] Leia o mesmo bilhete de novo. O objetivo não pode subir duas vezes:
      tem que continuar `(1/4)`.
- [ ] Leia os outros 3 bilhetes (quarto 1, mesa da cozinha, quarto 2).
      O objetivo tem que ir para `(2/4)`, `(3/4)` e `(4/4)`.
- [ ] Depois dos 4 bilhetes, o objetivo muda para
      `Encontre a Chave do Sótão`.

## 3. Criatura

- [ ] Espere. A sombra aparece sozinha depois de 20 a 50 segundos,
      num corredor ou quarto. Não aparece o tempo todo.
- [ ] Quando ela aparece, a música fica mais alta e tensa.
- [ ] Olhe para ela por mais de 2,5 segundos. Ela tem que começar
      a andar atrás de você, com passos e respiração.
- [ ] Aponte a lanterna ligada para ela por 1,5 segundo. Ela tem que sumir.
- [ ] Deixe ela te encostar. Tem que aparecer a tela vermelha de jumpscare,
      a tela tremer forte, tocar som alto por 1,5 segundo e depois
      você voltar para o último save (posição, portas e chaves de antes).
- [ ] Confira o visual: figura encapuzada, manto longo, olhos vermelhos,
      fumaça na base. Não pode parecer cápsula, boneco de palito ou quadrado.

## 4. Susto da porta errada

- [ ] Abra a PortaQuarto2 (andar de cima, em x 0, z -3). Tem que dar
      um susto: som, tela tremendo e a mensagem
      `Essa não era a porta certa...`.

## 5. Fuga (final)

- [ ] Com a Chave do Sótão no inventário, o objetivo tem que ser
      `Abra a Porta do Sótão`.
- [ ] Vá para a Porta do Sótão (base da escada do sótão, andar de cima).
      Sem a chave, tem que aparecer `Preciso da Chave do Sótão`.
- [ ] Com a chave, destranque e abra a porta. Tem que aparecer
      `Você escapou!` em tela cheia.
- [ ] Depois de 4 segundos, o jogo volta sozinho para o menu.
- [ ] No menu, o botão CONTINUAR tem que estar apagado (o save foi apagado
      no final). Clique JOGAR para começar uma partida nova do zero.

## 6. Save e pause (regressão da Fase 1)

- [ ] No meio do jogo, aperte ESC. O jogo pausa e salva.
- [ ] Feche o jogo, abra de novo e clique CONTINUAR. Você tem que voltar
      exatamente onde parou, com as mesmas chaves, portas abertas
      e bilhetes lidos (o objetivo mostra o número certo, ex.: `(2/4)`).

## O que foi corrigido nesta revisão

1. **CRÍTICO - PlayerController.Yaw:** o GameManager usava `player.Yaw`
   para salvar a direção, mas a propriedade não existia. O projeto
   não compilava. Corrigido com `public float Yaw { get { return yaw; } }`.
2. **CRÍTICO - Porta do Sótão:** o DoorId era `PortaSotao_Painel`
   e o StoryManager procurava `PortaSotao`. O final nunca disparava.
   Corrigido em HouseBuilder (`door.doorId = name`) e em StoryManager
   (aceita também `Contains("Sotao")`).
3. **CameraShake x head bob:** os dois escreviam na posição da câmera.
   O tremor agora roda em LateUpdate, por cima do head bob, e restaura
   o traumaDecay quando acaba.
4. **Bilhete preso em "Fechar":** fechar pelo botão Fechar deixava
   o IsReading do bilhete em true para sempre. Agora o NoteReaderUI
   avisa o bilhete de volta (OnReaderClosed).
5. **Botão INTERAGIR por cima da leitura:** escondido enquanto lê.
6. **Bilhete pequeno demais:** aumentado para 0.45 x 0.6, para mirar
   fácil no celular.
