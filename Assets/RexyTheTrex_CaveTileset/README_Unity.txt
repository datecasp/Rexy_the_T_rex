REXY THE TREX — CAVE TILESET
============================

Contenido
---------
- Sprites/: piezas PNG individuales con canal alpha, separadas por categorías.
- Original_Atlas_Reference.png: lámina completa de referencia.
- Unity/: herramienta de editor para importar/configurar los PNG como sprites 2D.

Importación
-----------
1. Descomprime RexyTheTrex_CaveTileset.zip dentro de Assets/Art/ o copia la carpeta
   en tu proyecto Unity.
2. Espera a que Unity importe los PNG.
3. En el menú Tools > Rexy the Trex > Configure Cave Sprites ejecuta la herramienta.
4. La herramienta configura Texture Type = Sprite (2D and UI), Sprite Mode = Single,
   Alpha Is Transparency = activado, Mesh Type = Tight, Filter Mode = Bilinear,
   Compression = None y Pixels Per Unit = 100.
5. Ajusta Pixels Per Unit al mismo valor que uses en el resto de los sprites del juego.

Nota importante
---------------
La separación se ha realizado automáticamente desde una lámina generada. Revisa
los PNG antes de montar el nivel: algunas piezas que estaban muy próximas entre sí
pueden haber quedado agrupadas en un mismo recorte y quizá quieras dividirlas
manualmente con Sprite Editor. Los PNG conservan transparencia donde se detectó
el fondo claro del atlas.
