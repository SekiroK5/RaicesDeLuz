# Raíces de Luz — Documento de diseño (GDD)

Autor: Noé Chavero · Creación de Videojuegos · Recuperación 1, Unidad 2 · Unity 6.6 · WebGL

## 1. Concepto

| | |
|---|---|
| **Género** | Plataformas 2D con un nivel de disparos y un nivel de puzzle |
| **Tema educativo** | La fotosíntesis: qué necesita la planta, qué produce y en qué orden ocurre |
| **Público** | 10 años en adelante; cualquier persona que quiera repasar el tema |
| **Plataforma** | Navegador (WebGL en itch.io), teclado y mouse |
| **Estilo visual** | Pixel art luminoso: bosque nocturno azul y violeta, luces verdes y doradas que se encienden al avanzar |
| **Duración** | 15 a 20 minutos los tres niveles |

**Frase de venta:** un pequeño espíritu-semilla aprende cómo vive una planta para devolverle la luz a un bosque que se está apagando.

## 2. Historia

El Bosque del Sol Viejo vive de la luz que sus plantas guardan. Una noche llega la **Marchitez**: una plaga gris de esporas y hongos que confunde a las plantas y les roba la luz. Las flores se cierran, el agua se enturbia y el **Abuelo Ceiba**, el árbol más viejo y corazón del bosque, empieza a dormirse.

Con su última fuerza, el Abuelo hace brotar a **Lumi** en la única flor que sigue abierta. Lumi no sabe nada del mundo, así que el Abuelo le habla a través de sus raíces y le enseña.

- **Nivel 1 — El Despertar.** Lumi aprende a moverse, despierta las flores dormidas y junta el rocío del suelo del bosque para llevarlo a las raíces del Abuelo. *(Las plantas necesitan agua y luz.)*
- **Nivel 2 — La Plaga.** Las esporas de la Marchitez se disfrazan de lo que la planta necesita. Lumi tiene que distinguir las verdaderas de las falsas y disparar semillas de luz solo a las correctas. *(Qué entra y qué sale de la fotosíntesis.)*
- **Nivel 3 — El Corazón de la Ceiba.** Dentro del tronco, las raíces que llevan la savia están revueltas. Lumi las acomoda en el orden de la fotosíntesis para que la luz suba de la raíz a la flor del corazón y el Abuelo despierte. *(El orden de los pasos, causa y efecto.)*

**Final:** el Abuelo florece, la luz recorre todo el bosque y la Marchitez se deshace en polen dorado.

## 3. Personajes

| Personaje | Rol | Descripción visual |
|---|---|---|
| **Lumi** | Protagonista (jugador) | Espíritu-semilla pequeño y redondo, color crema con mejillas verdes, ojos grandes y un brote de dos hojas en la cabeza que brilla en verde claro. Deja chispas al saltar. |
| **Abuelo Ceiba** | Guía y narrador | Árbol enorme con cara amable en el tronco, ojos que brillan en ámbar, barba de musgo y flores rosas en las ramas. Habla en los diálogos del tutorial y da las pistas. |
| **La Marchitez** | Antagonista | Masa gris de esporas con ojos morados. Sus esporas y hongos son los enemigos del Nivel 2. |
| **Esporas y plagas** | Objetivos del Nivel 2 | Esporas flotantes, orugas grises y hongos saltarines. Cada una lleva una etiqueta con un concepto. |

## 4. Controles (los mismos en los tres niveles)

| Acción | Teclado y mouse |
|---|---|
| Moverse | `A` / `D` o flechas |
| Saltar | `Espacio` o `W` |
| Interactuar | `E` |
| Apuntar y disparar | Mouse y clic izquierdo |
| Cambiar munición | `1` `2` `3` o rueda del mouse |
| Mover y rotar piezas | Arrastrar con clic izquierdo; rotar con clic derecho o `R` |
| Pausa | `Esc` o `P` |

## 5. Estados de cada nivel

Los tres niveles usan el mismo controlador de estados:

- **Jugar**
- **Pausado:** reanudar, reiniciar, opciones (volumen) y salir al menú. El tiempo del juego se detiene.
- **Fin del nivel:** puntaje, tiempo, mejor puntaje guardado y botón al siguiente nivel.
- **Game Over:** reintentar o volver al menú.

## 6. Niveles

### Nivel 1 — El Despertar (Exploración, 3 a 5 minutos)

Recorrido lateral por el suelo del bosque. El Abuelo guía a Lumi con misiones que aparecen arriba de la pantalla y solo avanzan cuando el jugador **hace** la acción:

| # | Misión | Qué enseña |
|---|---|---|
| 1 | "Muévete hacia la luz" (llegar a un punto) | Moverse con A/D |
| 2 | "Salta al tronco" | Saltar |
| 3 | "Recoge tu primera gota de rocío" | Recolectar (sonido, partículas y +10 puntos) |
| 4 | "Despierta la flor dormida" (presionar E cerca) | Interactuar; la flor se abre y se vuelve plataforma |
| 5 | "Junta 10 gotas de rocío" | Explorar el camino y las plataformas |
| 6 | "Lleva el rocío a las raíces del Abuelo" | Llegar a la meta: victoria rápida |

- **Sin penalizaciones.** Caer a un charco regresa a Lumi al último brote (checkpoint) sin quitarle puntos ni vidas.
- **Game Over:** no ocurre en este nivel. La pantalla existe en el controlador, pero ninguna regla del nivel la activa, como pide el instrumento para un nivel de exploración.
- **Puntaje:** gotas (+10), flores despertadas (+25) y bono por terminar.
- **Semillas secretas:** dos semillas doradas (+100 c/u) muy arriba de las flores 2 y 3; solo se alcanzan despertando la flor y usando su impulso. Así esas flores tienen un propósito y se premia explorar. La pantalla final muestra "Semillas secretas: X de 2".
- **Puntos de control:** los brotes se activan al pasar a cualquier altura, así una caída nunca regresa al jugador más atrás del último brote que dejó atrás.

### Nivel 2 — La Plaga (Zona de fuego)

Arena de una sola pantalla en el bosque enfermo (fondo de Flow). Lumi se mueve con los mismos controles, **apunta con el mouse y lanza semillas de luz con clic**. Cada oleada cuenta una parte del proceso, y **el color dice a qué grupo pertenece cada enemigo**. Cada figura significa siempre lo mismo:

| Color | Grupo | Espora (cae en zigzag) | Gusanito (patrulla) | Honguito (salta) |
|---|---|---|---|---|
| **Azul** | Lo que **entra** a la planta | CO2 | Agua | Minerales |
| **Dorado** | Lo que la planta **produce** | Oxígeno | Glucosa | Almidón |
| **Rojo** | Lo que la **contamina** | Humo | Plástico | Basura |

| Oleada | Se dispara a | Se deja pasar | Ritmo |
|---|---|---|---|
| 1 · Lo que ENTRA | Azules | Dorados | Cada 1.9 s, hasta 4 en pantalla |
| 2 · Lo que se PRODUCE | Dorados | Azules y rojos | Cada 1.6 s, hasta 5 |
| 3 · Lo que CONTAMINA | Rojos | Azules y dorados | Cada 1.3 s, hasta 6, más rápidos |

- **Poco texto mientras se juega.** Los enemigos no llevan letrero: la figura y el color ya dicen qué son.
  - Al inicio, la pantalla **"Cómo se juega"** muestra una demostración animada y la tabla de figuras por color con los puntos.
  - Antes de cada oleada, una pantalla corta muestra solo las 3 figuras que hay que atacar.
- **Explicación entre oleadas.** Al superar cada oleada, el Abuelo Ceiba explica esa parte del proceso:
  - Oleada 1: cómo entra el agua por la raíz y el CO2 por los estomas, y cómo la clorofila capta la luz.
  - Oleada 2: qué es la glucosa, el almidón y el oxígeno.
  - Oleada 3: cómo daña la contaminación.
- **Munición limitada:** 32 semillas para todo el nivel. El HUD muestra las que quedan y las 5 hojas de vida.
- **Error = recarga educativa:** golpear otro color resta 20 puntos y activa una **minipausa** de 2.5 s (los enemigos se detienen) con una línea de pista, por ejemplo "«Almidón» es DORADO: lo que la planta produce. En esta oleada dispara solo a los AZULES".
- **Acierto:** +50 puntos. **Victoria:** 5 aciertos por oleada. Bono por semillas sobrantes (+10 c/u) y hojas (+100 c/u).
- **Derrota (Game Over):** perder las 5 hojas (cada **espora del color de la oleada que toca el suelo** quita una) o quedarse sin semillas.
- **Más difícil que el Nivel 1:** presión en tiempo real, recursos limitados, castigo por error y oleadas cada vez más rápidas.

### Nivel 3 — El Corazón de la Ceiba (Puzzle)

Dentro del tronco (fondo de Flow) hay **tres raíces revueltas, cada una con una función**. Cada raíz es un puzzle con su propio camino de la **raíz (A)** a una **flor (B)** en un tablero de 3×3, y sus propios distractores:

| Raíz | Función | Pasos en orden | Distractores |
|---|---|---|---|
| 1 · Del agua | Cómo entra y sube el agua | La raíz absorbe agua → El agua sube por el tallo → El agua llega a las hojas | "El agua baja de la hoja", "La raíz absorbe humo" |
| 2 · De la luz | Cómo la hoja fabrica su alimento | La clorofila capta la luz → La luz une agua y CO2 → Se forma la glucosa → Sale oxígeno al aire | "La hoja absorbe oxígeno" |
| 3 · De la vida | Cómo se reparte la energía | La glucosa entra a la savia → El floema la reparte → La planta crece → Florece y da semillas | "La glucosa sale al aire", "La flor capta luz de noche" |

- **Pantalla "Cómo se juega"** al inicio, con una demostración animada: un cursor arrastra una pieza, la gira y presiona "Enviar savia".
- **Mover, intercambiar y rotar:** las piezas empiezan revueltas en la bandeja y giradas al azar. Se arrastran (si se sueltan sobre otra pieza, se intercambian) y se giran con clic derecho o R. Cada tubo tiene **bridas** en los extremos que muestran hacia dónde conecta, aunque el texto tape el centro.
- **Flujo de energía:** con "Enviar savia" la luz recorre el camino tramo por tramo; cada tramo correcto se ilumina en verde con sonido y la flor de esa raíz se abre.
- **Validación de causa y efecto:** el flujo se detiene en la primera casilla incorrecta, que parpadea en rojo. La pista cambia según el error:
  - casilla vacía;
  - distractor, con la explicación de por qué es falso;
  - paso adelantado ("Todavía no… pasa DESPUÉS", más la causa que falta);
  - paso atrasado;
  - pieza bien elegida pero mal girada.
- **Explicación al resolver cada raíz:** el Abuelo explica el xilema, la fotosíntesis en la hoja y el floema. Al despertar las tres se abre la gran flor del corazón.
- **Sin temporizador:** el HUD solo muestra puntaje e intentos; el tiempo aparece únicamente como dato en Fin del Nivel.
- **Puntaje:** 1500 − 100 por cada error de razonamiento (orden o distractor), con mínimo 300. **Girar mal una pieza no resta puntos**, porque es un detalle de manejo y no de razonamiento.
- **Game Over: no aplica.** No se define límite de intentos porque el nivel evalúa el razonamiento y no la velocidad ni la suerte: castigar los intentos iría contra ese objetivo. La pantalla de Game Over existe en el controlador común de los niveles, pero este nivel nunca la activa.

## 7. Interfaz

- **Splash:** logotipo de *Raíces de Luz* con un brote que crece, y después el menú.
- **Menú principal:** Jugar, Continuar (va al último nivel desbloqueado), Opciones, Créditos y Salir. En navegador, Salir regresa al splash, porque una página web no puede cerrarse a sí misma.
- **HUD:** puntaje y botón de pausa en todos; misión y rocío (N1); consigna, munición, hojas de vida y aciertos (N2); intentos, sin reloj (N3).
- **Acceso directo para la demostración:** en la versión web, `index.html?nivel=2` o `?nivel=3` abre ese nivel directamente. Con `&prueba=1` se activa el modo de prueba: en el Nivel 2, la tecla N cuenta como un acierto para avanzar rápido una oleada.
- **Adaptable:** el Canvas escala con la resolución (referencia 1920×1080, ajuste por ancho y alto).

## 8. Guardado

`PlayerPrefs` (en WebGL se guarda en el navegador): nivel desbloqueado, mejor puntaje por nivel, volumen de música y volumen de efectos.

## 9. Arte y audio

- **Arte:** diseños de personajes, sprites y fondos generados en **Google Flow** a partir de mis descripciones (los prompts están en `Docs/Arte/PROMPTS.md`). Las hojas se generan sobre verde #00FF00 para recortarlas y dejarles el fondo transparente.
- **Partículas:** chispas del brote de Lumi, rocío, polen dorado al despertar flores y esporas grises.
- **Audio:** música de fondo por nivel, efectos de salto, recoger, disparo, error y conexión correcta. Las licencias están en `Docs/CREDITOS.md`.

## 10. Plan por avances

| Avance | Contenido |
|---|---|
| 1 | Repositorio, diseños de Flow, proyecto de Unity, Lumi jugable, tutorial y misiones del Nivel 1, estados del nivel |
| 2 | Nivel 2 completo, HUD, menú principal, splash y audio |
| 3 | Nivel 3, guardado, opciones, créditos y build WebGL publicado en itch.io |
