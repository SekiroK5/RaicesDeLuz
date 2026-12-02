# Arte de Raíces de Luz en Google Flow

Todo el arte se generó en **Google Flow** con el modelo **Nano Banana 2.1**, en el proyecto de Flow *Raices de Luz*. Las hojas de sprites se piden sobre verde puro `#00FF00` para quitarles el fondo después. Los originales sin tocar se guardan en `Docs/Arte/Flow/`.

Para que el personaje se vea igual en todas las hojas, primero se genera su **diseño de referencia**. Después, cada hoja de animación se genera con esa imagen como *ingrediente* de Flow.

## 1. Lumi — diseño de referencia (`lumi_diseno_flow.jpg`)

```
Pixel art character design sheet for a cute 2D platformer game called 'Raices de Luz'. The hero is LUMI, a tiny round seed spirit: soft cream-colored round body like a bean seed, light green blush cheeks, big shiny dark eyes, tiny stubby arms and legs, and a small sprout with two bright green leaves on top of its head that glows with a soft lime-green light and tiny sparkles. Show the same character 4 times in a row: front view, side view facing right, back view, and a happy jumping pose. Clean 16-bit pixel art style, dark outline, vibrant warm palette, consistent pixel size. Solid flat pure green #00FF00 background, no shadows, no text, no labels.
```

## 2. Lumi — hoja de animaciones (`lumi_hoja_flow.jpg`, con el diseño de referencia como ingrediente)

La primera versión salió con las filas muy juntas: el brote de una fila tocaba los pies de la de arriba y los cuadros se recortaban con pedazos de hojas. La volví a generar pidiendo espacio entre filas:

```
Pixel art sprite sheet of EXACTLY this same character from the reference image: the same tiny round cream seed spirit Lumi with green blush cheeks, big dark eyes and the glowing two-leaf green sprout on its head. Same pixel art style, outline, palette and pixel size as the reference. Same character identical in every frame, side view facing RIGHT, full body, small size. Grid of 4 rows x 4 columns with LARGE empty green gaps between every row and every column: each frame is small and centered in its own cell, nothing touches or overlaps another frame, the sprout of one row never reaches the feet of the row above. Row 1 idle breathing cycle (4 frames, sprout gently swaying); row 2 walking cycle (4 frames, tiny legs stepping); row 3 jump (4 frames: crouch, rising with arms up, top of jump, falling); row 4: throwing a glowing golden light seed forward (3 frames: wind up, throw, follow-through) and 1 happy frame. Solid flat pure green #00FF00 background, no ground lines, no shadows, no text, no labels.
```

## 3. Abuelo Ceiba (`ceiba_flow.jpg`)

```
Pixel art character design for a 2D platformer game called 'Raices de Luz'. ABUELA CEIBA, a wise ancient giant ceiba tree spirit: thick spiky grey-green trunk with a kind elderly face carved in the bark, gentle glowing amber eyes, a long beard made of hanging green moss, wide branches with soft pink ceiba flowers and tiny floating golden light particles, huge roots spreading at the base that glow faintly. Show 3 versions side by side: full tree in front view, a close-up portrait of her face for dialogue boxes (smiling and talking), and a sleepy withered version with grey leaves and closed eyes. Clean 16-bit pixel art style, dark outline, consistent pixel size, warm magical palette. Solid flat pure green #00FF00 background, no shadows, no text, no labels.
```

Flow lo dibujó como un abuelo con barba de musgo. Me gustó cómo quedó, así que en la historia el personaje pasó a ser el **Abuelo Ceiba**.

## 4. Objetos y enemigos (`objetos_flow.jpg`)

```
Pixel art game asset sheet for a 2D forest platformer 'Raices de Luz', all items evenly spaced in a 4 x 3 grid, no overlapping: row 1: a shiny blue dew water drop collectible, a glowing golden light seed collectible, a small green sprout checkpoint (unlit, grey), the same sprout checkpoint lit with green glow; row 2: a closed sleeping pink flower bud (grey, droopy), the same flower half open, the same flower fully open and glowing pink with pollen sparkles, a big round glowing ceiba flower goal; row 3: a grey poisonous spore ball enemy with purple eyes, a grey caterpillar enemy, a grey jumping mushroom enemy, a heart-shaped green leaf life icon. Clean 16-bit pixel art style, dark outline, consistent pixel size and palette. Solid flat pure green #00FF00 background, no shadows, no text, no labels.
```

## 5. Logotipo (`logo_flow.jpg`)

```
Pixel art game logo for a video game titled 'Raices de Luz' (Spanish, written exactly: Raices de Luz). Glowing title lettering made of twisting green roots and vines with soft lime-green and golden light, small pink flowers and leaves woven into the letters, a tiny cute round cream-colored seed spirit with a glowing two-leaf sprout on its head sitting on top of the letter R. 16-bit pixel art style, dark outline, magical forest feeling. Solid flat pure green #00FF00 background, no shadows, no other text.
```

## 6. Fondo del Nivel 1 (`fondo_nivel1_flow.jpg`)

```
Wide side-scrolling 2D platformer game background in 16-bit pixel art for 'Raices de Luz', level 1 'El Despertar': a magical forest floor at dusk that is starting to fade, deep blue and violet sky with soft stars, layers of tall dark tree trunks and giant ferns in the distance, glowing green fireflies, soft rays of golden light coming through the canopy, some grey withered plants mixed with a few glowing pink flowers, mist near the ground. Calm, hopeful and magical mood. Horizontal composition, no characters, no ground platforms in the foreground, no text, no UI.
```

## 7. Plataformas y decoración (`plataformas_flow.jpg`)

```
Pixel art platformer tileset sheet for a magical forest game 'Raices de Luz', side view, evenly spaced in a grid, no overlapping: a long grassy forest ground platform with dark soil, roots and small glowing mushrooms (left end, middle, right end pieces), a floating mossy log platform, a floating stone platform with moss, a big tree stump, a giant mushroom platform, a small puddle of dark murky water, a hanging vine, bushes with glowing berries, small pink and blue flowers and tall grass decorations, a wooden signpost without text. Clean 16-bit pixel art, dark outline, deep greens and browns with soft glow accents, consistent pixel size. Solid flat pure green #00FF00 background, no shadows, no text, no labels.
```

## 8. Fondo del Nivel 2 (`fondo_nivel2_flow.jpg`)

```
Wide 2D side-view game arena background in 16-bit pixel art for 'Raices de Luz', level 2 'La Plaga': the same magical forest but sick and infested by a grey plague, twisted dark trees covered in grey fungus and mold, floating grey spores with faint purple glow in the air, withered grey plants, a few surviving green glowing plants fighting back, dim purple and teal dusk sky with thick fog, moody but not scary, readable for a children's educational game. Horizontal composition, empty open space in the middle for gameplay, no characters, no ground platforms in the foreground, no text, no UI.
```

## 9. Fondo del Nivel 3 (`fondo_nivel3_flow.jpg`)

```
Wide 2D game background in 16-bit pixel art for 'Raices de Luz', level 3 'El Corazon de la Ceiba': the inside of a giant ancient magical ceiba tree trunk, a huge warm hollow chamber of carved wood and bark, glowing roots and veins of golden-green sap of light running along the walls, soft amber light, small floating golden particles, moss and tiny pink flowers on the ledges, calm, cozy and mysterious mood, slightly dark in the center so puzzle pieces drawn on top are easy to read. Horizontal composition, no characters, no text, no UI.
```

## Recorte

Cada hoja se recortó cuadro por cuadro y se le quitó el fondo verde para dejarla transparente. Las animaciones se alinearon por los pies. Los sprites listos están en [Sprites/](Sprites/), y los detalles en [Sprites/LEEME.md](Sprites/LEEME.md).
