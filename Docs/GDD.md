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

### Nivel 2 — La Plaga (Zona de fuego)

Arena de una sola pantalla en el bosque enfermo (fondo de Flow). Lumi se mueve con los mismos controles, **apunta con el mouse y lanza semillas de luz con clic**. Arriba se muestra la **consigna** de la oleada, y los enemigos de la Marchitez llevan un concepto escrito.

| Oleada | Consigna | Correctos | Distractores |
|---|---|---|---|
| 1 | Lo que la planta **ABSORBE** | Agua, Luz solar, CO2, Minerales | Oxígeno, Glucosa, Humo, Plástico |
| 2 | Lo que la planta **PRODUCE** | Oxígeno, Glucosa, Azúcar | Agua, CO2, Luz solar, Minerales |
| 3 | Lo que está **EN LA HOJA** | Clorofila, Estomas, Cloroplastos, Nervaduras | Raíz, Pelos radicales, Polen, Semilla |

- **Comportamiento programado de cada objetivo:** la **espora** cae en zigzag desde arriba, la **oruga** patrulla de un lado a otro sobre una plataforma o el suelo, y el **hongo** avanza dando saltos.
- **Munición limitada:** 32 semillas de luz para todo el nivel. El HUD muestra cuántas quedan y las 3 hojas de vida.
- **Error = recarga educativa:** si la semilla golpea un distractor, se restan 20 puntos y el lanzador se **recarga 2.5 segundos**. Es una **minipausa**: los enemigos se detienen y no aparecen nuevos. Mientras tanto, un panel con barra de recarga muestra la **pista correcta** (por ejemplo, "El oxígeno NO se absorbe en la fotosíntesis: es lo que la planta LIBERA al final").
- **Acierto:** +50 puntos, y el Abuelo Ceiba confirma por qué era correcto.
- **Victoria:** 5 aciertos en cada oleada (15 en total). Bono por semillas sobrantes (+10 c/u) y hojas de vida (+100 c/u).
- **Derrota (Game Over):** perder las 3 hojas de vida (cada **espora correcta que llega al suelo** quita una; las orugas y hongos que se van no quitan vidas) o quedarse sin semillas antes de completar los aciertos.
- **Más difícil que el Nivel 1:** hay presión de tiempo real, recursos limitados y castigo por error, y cada oleada aparece más rápido (cada 1.9 s → 1.6 s → 1.3 s), con objetivos más veloces y más en pantalla a la vez (4 → 5 → 6).

### Nivel 3 — El Corazón de la Ceiba (Puzzle)

Dentro del tronco (fondo de Flow) hay un tablero de 3×3 con un camino en forma de S desde la **raíz (A)** hasta la **flor del corazón (B)**. Las 8 piezas empiezan **revueltas en la bandeja y giradas al azar**. Cinco son los pasos de la fotosíntesis y tres son distractores:

| Paso | Pieza | Forma del tramo |
|---|---|---|
| 1 | La raíz absorbe agua y minerales | Recto |
| 2 | El tallo sube el agua hasta las hojas | Curva |
| 3 | La hoja toma CO2 y capta la luz del sol | Recto |
| 4 | La hoja produce glucosa y libera oxígeno | Curva |
| 5 | La glucosa viaja y la planta crece y florece | Recto |
| — | La raíz produce glucosa bajo la tierra | Curva (distractor) |
| — | La flor absorbe CO2 en la noche | Recto (distractor) |
| — | La hoja absorbe oxígeno para hacer agua | Curva (distractor) |

- **Mover, intercambiar y rotar:** se arrastran con el mouse (si se sueltan sobre otra pieza, se intercambian) y se giran con clic derecho o con la tecla R.
- **Flujo de energía:** al presionar **"Enviar savia"**, la luz recorre el camino tramo por tramo; cada tramo correcto se ilumina en verde con sonido, y al llegar a B la flor se abre con partículas.
- **Validación de causa y efecto:** el flujo se detiene en la primera casilla incorrecta, que parpadea en rojo. La pista depende del error:
  - casilla vacía: falta una raíz;
  - distractor: por qué esa idea es falsa;
  - paso adelantado: "Todavía no: eso pasa DESPUÉS…" con la causa que falta;
  - paso atrasado: "Eso tiene que pasar ANTES…";
  - paso correcto pero mal girado: que lo gire.
- **Sin temporizador:** el HUD solo muestra puntaje e intentos; el tiempo aparece únicamente como dato en Fin del Nivel.
- **Puntaje:** 1000 − 100 por cada intento fallido (mínimo 300).
- **Game Over: no aplica.** No se define límite de intentos porque el nivel evalúa el razonamiento y no la velocidad ni la suerte: castigar los intentos iría contra ese objetivo. Los intentos fallidos solo bajan el puntaje. La pantalla de Game Over existe en el controlador común de los niveles, pero este nivel nunca la activa.

## 7. Interfaz

- **Splash:** logotipo de *Raíces de Luz* con un brote que crece, y después el menú.
- **Menú principal:** Jugar, Continuar (va al último nivel desbloqueado), Opciones, Créditos y Salir. En navegador, Salir regresa al splash, porque una página web no puede cerrarse a sí misma.
- **HUD:** puntaje y botón de pausa en todos; misión y rocío (N1); consigna, munición, hojas de vida y aciertos (N2); intentos, sin reloj (N3).
- **Acceso directo para la demostración:** en la versión web, `index.html?nivel=2` o `?nivel=3` abre ese nivel directamente.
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
