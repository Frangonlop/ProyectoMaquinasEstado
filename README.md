# Proyecto individual: NPC controlado mediante una máquina de estados finitos (FSM)

## 1. Descripción del proyecto

Este proyecto consiste en una pequeña demostración desarrollada en Unity 2D en la que un personaje no jugador (NPC) controla su comportamiento mediante una máquina de estados finitos (FSM).

El NPC modifica su comportamiento dependiendo de la posición del jugador y de las situaciones que se producen durante la partida.

El objetivo es demostrar el funcionamiento de los diferentes estados y las transiciones entre ellos.

## 2. Estados implementados

La máquina de estados está formada por cuatro estados:

- **Patrol (Patrulla):** el NPC se desplaza entre diferentes puntos establecidos en el escenario.
- **Chase (Persecución):** cuando detecta al jugador, abandona su recorrido y comienza a perseguirlo.
- **Search (Búsqueda):** cuando pierde al jugador, se dirige hacia su última posición conocida e intenta localizarlo.
- **Return (Regreso):** cuando termina la búsqueda sin encontrar al jugador, vuelve a su recorrido de patrulla.

### Transiciones

Las transiciones implementadas son:

1. Patrol → Chase: detecta al jugador.
2. Chase → Search: pierde al jugador.
3. Search → Return: finaliza el proceso de búsqueda.
4. Return → Patrol: regresa a su recorrido de patrulla.

## 3. Tecnologías utilizadas

- Unity.
- C#.
- Máquina de estados finitos (FSM).
- Corrutinas de C# en Unity.
- NavMeshPlus para navegación en escenarios 2D.
- Git y GitHub para el control de versiones.

## 4. Estructura del proyecto

- `Assets/`: recursos, escenas y scripts del proyecto.
- `Packages/`: paquetes y dependencias de Unity.
- `ProjectSettings/`: configuración del proyecto.
- `Documentacion/`: documentación y diagrama de la máquina de estados.

## 5. Cómo ejecutar el proyecto

1. Descargar o clonar este repositorio.
2. Abrir Unity Hub.
3. Añadir el proyecto seleccionando la carpeta que contiene `Assets`, `Packages` y `ProjectSettings`.
4. Abrir el proyecto con Unity.
5. Ejecutar la escena principal desde el editor mediante el botón Play.

## 6. Comprobación del funcionamiento

Durante las pruebas se ha comprobado que:

- El NPC patrulla cuando el jugador está lejos.
- Persigue al jugador cuando entra en su rango de detección.
- Busca al jugador cuando deja de detectarlo.
- Regresa a su recorrido de patrulla cuando finaliza la búsqueda.

El funcionamiento de los cuatro estados se ha comprobado directamente dentro de Unity.

## 7. Documentación adicional

En la carpeta `Documentacion/` se incluye:

- Diagrama de la máquina de estados finitos.
- Explicación del funcionamiento de los estados.
- Condiciones que provocan las transiciones entre estados.

---

**Proyecto individual de Unity: NPC controlado mediante una FSM.**
