REXY THE TREX — CAVE WALLS / UNITY KIT

Este paquete conserva los sprites del sheet original que aportaste: muros laterales irregulares con rocas y plantas, piezas de pared/codo y tres entradas/salidas arqueadas. No se han rediseñado los elementos.

CONTENIDO
- Sprites/VerticalWalls: 8 módulos verticales altos para laterales de bifurcaciones.
- Sprites/CornerWalls: módulos laterales/curvos de transición.
- Sprites/Decorations: pieza(s) aislada(s) de roca/vegetación.
- Sprites/Entrances: 3 variantes de entrada/salida de cueva.
- Preview: sheet original y hoja de contacto.
- Editor: script opcional de configuración de importación.

IMPORTAR
1. Descomprime la carpeta RexyCaveWalls_Unity dentro de la carpeta Assets de tu proyecto Unity.
2. Espera a que Unity importe los PNG.
3. Opcional: coloca el script Editor/RexyCaveWallsImporter.cs dentro de Assets/Editor (o déjalo donde está dentro de la carpeta importada).
4. En Unity ejecuta Rexy > Configure Cave Wall Sprites (PPU 100).

CONFIGURACIÓN
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Alpha Is Transparency: activado
- Compression: None
- Filter Mode: Bilinear
- Mip Maps: desactivados

Cada PNG está recortado al contorno de su elemento, con transparencia y un pequeño margen. Las dimensiones se conservan proporcionalmente; no se ha forzado una celda cuadrada para no deformar los módulos.

NOTA
Los módulos son piezas gráficas. Para colisiones, añade PolygonCollider2D/CompositeCollider2D a los GameObjects o prefabs que uses en escena; no se han inventado colliders automáticos porque dependen de cómo montes cada bifurcación.
