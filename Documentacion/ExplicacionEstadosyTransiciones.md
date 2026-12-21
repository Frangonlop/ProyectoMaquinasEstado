# Máquina de Estados Finitos (FSM) del NPC

## 1. Introducción

En este proyecto se ha desarrollado un NPC en Unity cuyo comportamiento está controlado mediante una máquina de estados finitos (FSM). El objetivo es que el personaje pueda modificar su comportamiento dependiendo de la posición del jugador y de las situaciones que se producen durante la partida.

La máquina está formada por cuatro estados: Patrol, Chase, Search y Return.

## 2. Descripción de los estados

**Patrol (Patrulla)**

El NPC se desplaza entre una serie de puntos establecidos en el escenario. Mientras no detecta al jugador, continúa realizando este recorrido.

**Chase (Persecución)**

Cuando el jugador entra dentro del rango de detección, el NPC abandona la patrulla y comienza a perseguirlo utilizando NavMesh.

**Search (Búsqueda)**

Cuando el NPC pierde de vista o deja de detectar al jugador, se dirige hacia la última posición conocida e intenta localizarlo.

**Return (Regreso)**

Si termina la búsqueda sin encontrar al jugador, el NPC regresa a su recorrido de patrulla para continuar con su comportamiento inicial.

## 3. Condiciones de transición

Las transiciones entre estados se producen mediante las siguientes condiciones:

- **Patrol → Chase:** cuando el jugador es detectado por el NPC.
- **Chase → Search:** cuando el NPC deja de detectar al jugador.
- **Search → Return:** cuando finaliza el tiempo o proceso de búsqueda sin localizar al jugador.
- **Return → Patrol:** cuando el NPC regresa a su recorrido de patrulla.

## 4. Implementación

La máquina de estados se ha programado en C# mediante scripts de Unity. El controlador del NPC gestiona el estado actual y utiliza corrutinas para ejecutar los diferentes comportamientos.

Para el desplazamiento del NPC se ha integrado NavMesh, permitiendo la navegación por el escenario, evitando los obstáculos configurados.

