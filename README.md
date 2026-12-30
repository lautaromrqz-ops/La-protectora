# LA PROTECTORA — Una aventura entre bigotes

Proyecto Unity 6 / URP en desarrollo. Esta rama contiene una base jugable inicial; no es todavía el juego completo ni un producto AAA.

## Incluido
- Generación procedural de una pequeña calle de inspiración histórica.
- Protagonista provisional con movimiento relativo a la cámara.
- Cámara de seguimiento en tercera persona con control táctil de órbita.
- Gatos provisionales con movimiento, temperamento, confianza y necesidades básicas.
- Interacción de acercamiento, alimentación y rescate.
- Guardado local de progreso mediante PlayerPrefs.
- Controles táctiles Android: joystick virtual por arrastre en el lado izquierdo y botones de acción en pantalla.
- Herramientas de Editor para crear una escena y compilar Android.

## Controles
- PC: WASD o flechas para moverse, Shift para correr, E para interactuar y F para alimentar. Mantener botón derecho y mover el mouse para rotar cámara.
- Android: arrastrar en la mitad izquierda para moverse; arrastrar en la mitad derecha para rotar la cámara; usar los botones de acción en pantalla.

## Abrir el proyecto
Abrir la carpeta del proyecto en Unity Hub con la versión indicada en `ProjectSettings/ProjectVersion.txt`. Dejar que Unity resuelva los paquetes. En el menú `LA PROTECTORA > Crear escena jugable`, generar la escena inicial y luego probar Play.

## Compilación Android
La configuración de Codemagic está en `codemagic.yaml`. Requiere configurar de forma segura las variables del grupo `unity_credentials` en Codemagic (no subir credenciales al repositorio). La compilación debe validarse en un dispositivo real.

## Estado y limitaciones
- Prototipo temprano: geometría procedural temporal para edificios, protagonista y gatos.
- No incluye todavía modelos 3D finales, rigging, motion capture, animaciones de calidad, interiores, mundo abierto, multitudes, tráfico, historia completa, cinemáticas ni audio final.
- No se ha ejecutado Unity ni se ha verificado una compilación APK o pruebas en Android desde este entorno.
- Los efectos gráficos avanzados deben elegirse y optimizarse según el hardware Android objetivo.
