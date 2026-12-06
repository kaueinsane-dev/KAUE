# KAUE - Gráfico realista (não quadrado / não low-poly)

O visual quadrado vem de 3 coisas: sem anti-aliasing, sem sombras suaves
e materiais chapados. Este guia corrige as 3. Faça na ordem.

## 1. O que já foi corrigido no código

- `ShadowCreature.cs` refeito: figura encapuzada com manto longo, ombros,
  capuz, rosto escuro, olhos vermelhos, braços, fumaça e brilho vermelho.
  Sem pernas: ela flutua. Aparece e some com fade, não pisca.
- `GraphicsSetup.cs` novo: aplica anti-aliasing 4x, sombras suaves,
  neblina e HDR em runtime. Coloque num GameObject vazio na cena Game.
- Materiais da criatura: Standard, cor quase preta, Glossiness 0.85,
  Metallic 0.05, transparente para o fade. Nada de cor chapada.

## 2. O que você tem que mudar no Unity (obrigatório)

### A. Anti-aliasing e qualidade - Edit > Project Settings > Quality
1. Selecione o nível Medium (o padrão do jogo).
2. Anti Aliasing: **4x Multi Sampling**.
3. Anisotropic Textures: **Forced On**.
4. Shadow Resolution: **High**.
5. Shadows: **All**.
6. Soft Particles: marcado.
7. Pixel Light Count: **4**.
8. Texture Quality: **Full Res**.

Sem anti-aliasing, toda borda fica serrilhada e quadrada. É o ajuste
que mais muda o visual.

### B. Sombras suaves - Edit > Project Settings > Quality
1. Shadow Projection: **Stable Fit** (não Close Fit).
2. Shadow Cascades: **2**.
3. Shadow Distance: **40**.

### C. Câmera - selecione a Main Camera
1. Marque **Allow HDR** e **Allow MSAA**.
2. Clipping Planes: Near 0.1, Far 100.
3. Background: preto bem escuro (0, 0, 0).

### D. Luz - Window > Rendering > Lighting
1. Environment Lighting: Source **Color**, cor (0.08, 0.08, 0.10).
2. Fog: marcado, Mode **Exponential Squared**, Density **0.02**,
   cor (0.05, 0.05, 0.06).
3. Realtime Global Illumination: marcado.

### E. Materiais - nunca use cor chapada
1. No material, Shader: **Standard**.
2. Metallic: **0 a 0.1**. Smoothness / Glossiness: **0.6 a 0.9** para
   tecido e pele, **0.1 a 0.3** para parede e madeira.
3. Use texturas com roughness variado. Sem textura, a luz fica chapada
   e o objeto parece de plástico quadrado.
4. Para a casa, use as cores escuras do HouseBuilder, não branco puro.

## 3. Para ficar ainda mais realista (recomendado): trocar para URP

O Built-in Render Pipeline tem limite de realismo. Para gráfico de
terror de celular atual, use URP:

1. Window > Package Manager > instale **Universal RP** (mesma versão do Unity).
2. Clique com o botão direito em Assets > Create > Rendering >
   **Universal Render Pipeline Asset**. Crie também o Renderer.
3. Edit > Project Settings > Graphics > Scriptable Render Pipeline Settings:
   arraste o URP Asset para lá.
4. Edit > Project Settings > Quality > Render Pipeline Asset: o mesmo URP Asset.
5. No URP Asset: marque **HDR**, MSAA **4x**, Shadow Atlas **2048**,
   Soft Shadows marcado.
6. Adicione Post Processing: GameObject > Volume > Global Volume,
   crie um Profile e adicione **Bloom, Vignette, Film Grain,
   Color Adjustments e Ambient Occlusion**. Isso tira o aspecto
   "jogo de PS1" e deixa com cara de jogo atual.
7. Troque os materiais de Standard para **Lit (URP)**. O Unity converte
   sozinho em Edit > Render Pipeline > Upgrade Materials.

Com URP + Post Processing + anti-aliasing 4x, o mesmo mapa fica
muito mais bonito, sem trocar nenhum modelo.

## 4. Para a criatura ficar 100% realista: usar um modelo real

A figura procedural já é bem melhor que cápsula + esfera, mas um
modelo humanoide real é o que deixa 10/10:

1. Baixe um modelo humanoide gratuito: **Mixamo** (adobe.com/mixamo,
   baixe um personagem com animação de andar) ou na Asset Store,
   pesquise "free horror ghost" / "free dark creature".
2. Importe o FBX para Assets/Models.
3. Na cena Game, no GameObject Sombra, arraste o modelo para o campo
   **Creature Model** do ShadowCreature.
4. O script pinta o modelo de preto, mantém os olhos vermelhos
   (se o modelo tiver objetos chamados Eye / Olho) e usa a fumaça
   e o brilho vermelho por cima.
5. Se o modelo tiver Animator, marque o Animator dele como ativo:
   a sombra vai andar com animação real, não deslizando.

Sem modelo, a figura encapuzada + fumaça + luz vermelha + neblina
já passa longe de Minecraft / boneco de palito, principalmente
no escuro, que é onde ela aparece.
