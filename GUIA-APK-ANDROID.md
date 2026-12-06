# KAUE - Como gerar o APK para Android e instalar no celular

## 1. Instalar o que falta (só uma vez)

1. Abra o **Unity Hub**.
2. Em Installs, clique nos três pontinhos da versão **Unity 2022.3 LTS**
   e depois em Add Modules.
3. Marque **Android Build Support** e, dentro dele, **Android SDK & NDK
   Tools** e **OpenJDK**. Clique em Install e espere terminar.
4. Se já tiver o Unity instalado sem o módulo Android, é só adicionar
   o módulo, não precisa reinstalar o Unity.

## 2. Trocar o projeto para Android

1. No Unity, abra o projeto `KAUE-Fase1`.
2. File > Build Settings.
3. Selecione **Android** na lista da esquerda e clique em
   **Switch Platform**. Espere a troca terminar.
4. Na mesma janela, clique em **Add Open Scenes** com as cenas
   `MainMenu` e `Game` abertas, ou arraste as duas para a lista.
   A ordem tem que ser: `MainMenu` primeiro, `Game` depois.
5. Marque **Development Build** só se quiser ver os erros no celular.
   Para jogar, deixe desmarcado, fica mais leve.

## 3. Configurar o Player (só uma vez)

File > Build Settings > Player Settings, ou Edit > Project Settings > Player:

- **Company Name:** Kaue Games
- **Product Name:** KAUE
- **Package Name:** `com.kauegames.kaue` (tem que ser único, sem espaço)
- **Version:** 1.0
- **Default Orientation:** Landscape Left (o jogo é deitado)
- **Minimum API Level:** Android 7.0 (API 24)
- **Target API Level:** a mais alta instalada (ex.: API 34)
- **Scripting Backend:** IL2CPP
- **Target Architectures:** marque só **ARM64** e desmarque ARMv7.
  O APK fica mais leve e roda liso nos celulares atuais.
- **Internet Access:** Not Required

## 4. Gerar o APK

1. File > Build Settings.
2. Clique em **Build**. Escolha uma pasta, dê o nome `KAUE.apk`
   e clique em Salvar.
3. Espere a compilação terminar. Na primeira vez demora mais
   (5 a 15 minutos). Nas próximas, é mais rápido.
4. Se aparecer um erro de SDK, NDK ou JDK, volte ao passo 1 e
   confirme que o módulo Android foi instalado com SDK, NDK e OpenJDK.
   Em Edit > Preferences > External Tools, deixe os caminhos do
   Android SDK, NDK e JDK como o Unity instalou (não mude à mão).

## 5. Instalar no celular

1. Copie o `KAUE.apk` para o celular: por cabo USB, Google Drive,
   WhatsApp ou e-mail para você mesmo.
2. No celular, toque no arquivo `KAUE.apk` para instalar.
3. Se o celular bloquear, toque em **Permitir instalar de fontes
   desconhecidas** para o app que está instalando (Arquivos, Drive
   ou Chrome) e toque em Instalar de novo.
4. Abra o jogo **KAUE**. Ele abre em tela cheia, deitado.
5. No menu, toque em JOGAR. O joystick aparece no canto inferior
   esquerdo, os botões no canto inferior direito.

## 6. Controles no celular

- **Joystick (canto inferior esquerdo):** empurre para andar.
- **Arrastar na metade direita da tela:** olhar. Arrastar nos botões
  não gira a câmera.
- **CORRER (botão grande, canto inferior direito):** segure para correr.
  Solte para voltar a andar.
- **LANTERNA:** toque para ligar/desligar. O botão mostra ON ou OFF.
- **AGACHAR:** toque para agachar, toque de novo para levantar.
- **INTERAGIR:** aparece no meio da tela quando você olha para uma
  porta, chave, pilha ou bilhete.
- **Pausar (canto superior direito):** pausa o jogo e salva.

## 7. Se travar ou ficar pesado

1. No menu do jogo, Configurações > Qualidade > **Baixo**.
2. Feche os outros apps do celular antes de jogar.
3. Na próxima build, confirme que só ARM64 está marcado e que
   a qualidade padrão é Média (GraphicsSetup já deixa em 60 FPS).
4. Se o APK ficar muito grande, confira se não há arquivos extras
   na pasta Assets fora do projeto do jogo.
