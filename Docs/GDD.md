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

Arena con fondo de bosque contaminado. Arriba se muestra la **consigna** de la oleada, por ejemplo *"Dispara a lo que la planta ABSORBE"*. Las esporas entran con etiquetas (*Agua, Luz solar, CO₂, Oxígeno, Glucosa, Humo…*) y cada tipo tiene un comportamiento: las esporas caen en zigzag, las orugas patrullan plataformas y los hongos saltan.

- **Munición limitada:** 3 tipos de semilla (raíz, hoja y flor), según la parte de la planta que corresponde al concepto. El HUD muestra cuántas quedan de cada una.
- **Error = recarga educativa:** si Lumi dispara a una respuesta incorrecta, pierde puntos y el lanzador se recarga 2 segundos. Mientras tanto, el Abuelo explica por qué estaba mal (por ejemplo, "El oxígeno no se absorbe: es lo que la planta libera").
- **Victoria:** acertar 15 objetivos correctos en 3 oleadas.
- **Derrota:** quedarse sin munición o sin las 3 hojas de vida (las esporas correctas que llegan al suelo quitan una hoja).
- **Más difícil que el Nivel 1:** hay presión, más objetivos, más velocidad en cada oleada y recursos limitados.

### Nivel 3 — El Corazón de la Ceiba (Puzzle)

Cuadrícula dentro del tronco. El punto **A** es la raíz (entrada de agua) y el **B** es la flor del corazón. Las piezas son tramos de raíz con un paso del proceso:

1. La raíz absorbe agua y minerales
2. El tallo (xilema) sube el agua a las hojas
3. Los estomas de la hoja toman CO₂ del aire
4. La clorofila capta la luz del sol
5. Con luz, agua y CO₂ se produce glucosa
6. La hoja libera oxígeno

- Las piezas se **intercambian** arrastrándolas y se **rotan** para alinear la conexión.
- Al presionar **"Enviar savia"**, la luz recorre el camino. Si dos pasos no tienen relación de causa-efecto, el flujo se detiene en esa unión, la pieza parpadea en rojo y el Abuelo da una pista ("Antes de producir glucosa, la hoja necesita captar la luz").
- **Sin temporizador.** El tiempo solo aparece como dato en Fin del Nivel.
- **Game Over:** no hay. No se define límite de intentos porque el nivel evalúa el razonamiento, no la velocidad ni el ensayo y error, y castigar los intentos iría contra ese objetivo. Los intentos se registran y bajan el puntaje final, pero no terminan la partida.

## 7. Interfaz

- **Splash:** logotipo de *Raíces de Luz* con un brote que crece, y después el menú.
- **Menú principal:** Jugar, Continuar (va al último nivel desbloqueado), Opciones, Créditos y Salir. En navegador, Salir regresa al splash, porque una página web no puede cerrarse a sí misma.
- **HUD:** puntaje, misión actual (N1), munición y hojas de vida (N2), intentos (N3) y botón de pausa.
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
