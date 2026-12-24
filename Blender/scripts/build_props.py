"""Genera todos los modelos del Simulador LOTO y los exporta como FBX.

Uso:
  blender -b -P Blender/scripts/build_props.py -- <carpeta_salida> [asset1 asset2 ...]

Sin lista de assets genera todos. Ver convenciones en loto_lib.py.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import loto_lib as L  # noqa: E402
from loto_lib import BUILDERS  # noqa: E402
import props_pump  # noqa: E402,F401  (registra bomba, motor, válvulas y manómetro)
import props_electrical  # noqa: E402,F401  (tablero, seccionador, botonera y borneras)
import props_loto  # noqa: E402,F401  (candado, etiqueta, bloqueo de válvula y estación)
import props_people  # noqa: E402,F401  (EPP y operador)
import props_room  # noqa: E402,F401  (muebles, herramientas y ambientación)

ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
OUT = os.path.abspath(ARGS[0] if ARGS else ".")
ONLY = set(ARGS[1:])


def main():
    os.makedirs(OUT, exist_ok=True)
    names = [n for n in BUILDERS if not ONLY or n in ONLY]
    for name in names:
        L.reset()
        BUILDERS[name]()
        L.export(OUT, name)
    print(f"[done] {len(names)} assets -> {OUT}")


main()
