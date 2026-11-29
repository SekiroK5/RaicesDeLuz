# Raíces de Luz

Videojuego 2D de plataformas, disparos y puzzle sobre **la fotosíntesis y el equilibrio del bosque**. Lo desarrollé de forma individual para la **Recuperación 1 de la Unidad 2** de la materia *Creación de Videojuegos*, en **Unity 6.6** para **navegador (WebGL)**.

> **Estado actual:** Avance 1 en curso. Ya están el diseño del juego ([Docs/GDD.md](Docs/GDD.md)) y el arte base del Nivel 1 (Lumi animado, el Abuelo Ceiba, objetos, enemigos, plataformas y fondo). El proyecto de Unity y el Nivel 1 jugable se agregan en los siguientes commits. El avance completo está en [Avances](#avances).

**Jugar en el navegador:** *(el enlace de itch.io se agrega al publicar el build)*

![Raíces de Luz: Lumi y el Abuelo Ceiba](Docs/Arte/portada.jpg)

## ¿De qué trata?

El **Bosque del Sol Viejo** se está apagando. La **Marchitez**, una plaga gris de esporas y hongos, se está comiendo la luz que las plantas guardan, y el árbol más viejo del bosque, el **Abuelo Ceiba**, está a punto de dormirse para siempre.

En la última flor que queda despierta nace **Lumi**, un espíritu-semilla con un brote que brilla en la cabeza. El Abuelo le enseña a moverse por el bosque, a juntar el rocío y la luz y a reconocer lo que una planta necesita para vivir. Lumi tiene que despertar el bosque, limpiar la plaga y volver a encender el corazón del Abuelo Ceiba antes de que llegue la noche eterna.

En cada nivel el jugador aprende algo de la fotosíntesis mientras juega: qué necesita una planta, qué produce y en qué orden pasa todo.

## Niveles

| # | Nivel | Tipo | Qué hace el jugador | Qué aprende |
|---|---|---|---|---|
| 1 | **El Despertar** | Exploración y tutorial | Recorre el suelo del bosque guiado por el Abuelo: camina, salta, despierta flores y junta gotas de rocío hasta llegar a sus raíces. No se pierde puntaje ni vidas. | Los controles y que las plantas necesitan agua y luz |
| 2 | **La Plaga** | Zona de fuego | Dispara semillas de luz solo a las esporas que llevan la respuesta correcta (por ejemplo, *lo que la planta absorbe*). Munición limitada; si falla, el lanzador se recarga y el Abuelo da una pista. | Qué entra y qué sale en la fotosíntesis, y las partes de la planta |
| 3 | **El Corazón de la Ceiba** | Puzzle | Rota e intercambia raíces con los pasos de la fotosíntesis para que la savia de luz fluya de la raíz (A) a la flor del corazón (B). Sin tiempo límite. | El orden de los pasos y la relación causa-efecto |

La dificultad sube en cada nivel: el primero no castiga, el segundo pone presión con munición y vidas, y el tercero pide razonar el orden completo del proceso.

## Arte

Personajes, objetos y escenario listos para usarse en Unity (recortados de las hojas de Google Flow, con fondo transparente):

![Sprites de Raíces de Luz](Docs/Arte/galeria_sprites.png)

| Personaje | Diseño |
|---|---|
| **Lumi**, el espíritu-semilla | ![Lumi](Docs/Arte/Flow/lumi_diseno_flow.jpg) |
| **Abuelo Ceiba**, el guía del bosque (normal, retrato para diálogos y dormido) | ![Abuelo Ceiba](Docs/Arte/Flow/ceiba_flow.jpg) |

## Controles

| Acción | Teclado y mouse |
|---|---|
| Moverse | `A` / `D` o flechas |
| Saltar | `Espacio` o `W` |
| Interactuar (despertar flores, hablar) | `E` |
| Apuntar y disparar (Nivel 2) | Mouse y clic izquierdo |
| Cambiar munición (Nivel 2) | `1` `2` `3` o rueda del mouse |
| Mover y rotar piezas (Nivel 3) | Arrastrar con clic izquierdo, rotar con clic derecho o `R` |
| Pausa | `Esc` o `P` |

## Pantallas y estados

- **Splash** con el logotipo, y **menú principal** con Jugar, Continuar, Opciones, Créditos y Salir.
- **Opciones** con volumen de música y de efectos (se guardan).
- En cada nivel: **Jugar**, **Pausa** (reanudar, reiniciar, opciones, salir al menú), **Fin del nivel** (puntaje, tiempo y siguiente nivel) y **Game Over** (reintentar o volver al menú).
- **Guardado** del nivel desbloqueado y del puntaje máximo de cada nivel.

## Abrir el proyecto

1. Instala **Unity 6.6 (6000.6.0f1)** desde Unity Hub con el módulo **WebGL Build Support**.
2. Clona el repositorio:
   ```
   git clone https://github.com/SekiroK5/RaicesDeLuz.git
   ```
3. En Unity Hub: **Add > Add project from disk** y elige la carpeta `RaicesDeLuz`.
4. Abre la escena `Assets/Scenes/Splash.unity` y presiona **Play**. También puedes abrir directamente `Assets/Scenes/Nivel1.unity` para probar el nivel.

Menú **Raíces de Luz** dentro de Unity:

- **Construir escenas**: vuelve a armar las escenas (Splash, MenuPrincipal, Nivel1 y Proximamente) desde `Assets/Scripts/Editor/ConstructorEscenas.cs`. Ahí están la posición de cada plataforma, gota, flor y brote del Nivel 1.
- **Construir WebGL (itch.io)**: genera el build para navegador en `Builds/WebGL` con los ajustes que funcionan en itch.io.

## Cómo está hecho

| Carpeta | Contenido |
|---|---|
| `Assets/Scripts/Nucleo` | `Guardado` (progreso y volumen con PlayerPrefs) y `Escenas` (cambio de escena con fundido) |
| `Assets/Scripts/Jugador` | `ControlLumi` (movimiento, salto con *coyote time* y búfer, interacción con E) y `AnimadorSprites` |
| `Assets/Scripts/Nivel` | `ControladorNivel` (estados Jugar, Pausa, Fin del nivel y Game Over; puntaje y tiempo), `TutorialNivel1` (misiones), rocío, flores, brotes, charcos y la meta |
| `Assets/Scripts/UI` | Menú principal, splash, opciones, diálogo del Abuelo Ceiba y la fábrica de interfaz |
| `Assets/Scripts/Audio` | Música y efectos sintetizados por código |
| `Assets/Scripts/Efectos` | Partículas, textos flotantes, parallax del fondo |
| `Assets/Scripts/Editor` | Importación del arte, constructor de escenas y build WebGL |

## Estructura del repositorio

```
RaicesDeLuz/
├── Assets/
│   ├── Scenes/        Splash, MenuPrincipal, Nivel1 y Proximamente
│   ├── Scripts/       Código del juego (ver "Cómo está hecho")
│   ├── Art/           Sprites, fondos, interfaz y materiales
│   └── Fonts/         Fuente Pixelify Sans y su licencia
├── Docs/
│   ├── GDD.md         Documento de diseño: historia, niveles, mecánicas y justificaciones
│   ├── CREDITOS.md    Autor, herramientas y licencias de los recursos
│   └── Arte/
│       ├── PROMPTS.md       Prompts usados en Google Flow para cada diseño
│       ├── Flow/            Imágenes originales generadas en Flow
│       └── Sprites/         Sprites ya recortados con fondo transparente
├── Packages/ y ProjectSettings/   Configuración de Unity
└── README.md
```

## Avances

| Avance | Entregable | Estado |
|---|---|---|
| 1 | Repositorio, prototipo base y Nivel 1 jugable (tutorial y misiones) | En curso |
| 2 | Nivel 2, HUD, menú principal y audio | Pendiente |
| 3 | Nivel 3, guardado, opciones y build web publicado | Pendiente |

## Créditos

Autor: **Noé Chavero** ([@SekiroK5](https://github.com/SekiroK5)). El detalle de herramientas y licencias está en [Docs/CREDITOS.md](Docs/CREDITOS.md).

Los diseños de personajes, sprites y fondos los generé con **Google Flow** a partir de mis descripciones, para que se adaptaran a la historia y al estilo del juego. Después los recorté y les quité el fondo para usarlos en Unity. Los originales y los prompts están en `Docs/Arte/`.
