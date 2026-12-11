"""Crea el Excel de trazabilidad a partir de la matriz en CSV.

Uso: python crear_matriz.py datos/matriz.csv entregables/matriz-trazabilidad.xlsx
Necesita openpyxl.
"""
import csv
import sys
from pathlib import Path

from openpyxl import Workbook
from openpyxl.styles import Alignment, Font, PatternFill
from openpyxl.utils import get_column_letter

COLORES = {"Con ensayo": "DDEFD9", "Parcial": "FFF2CC", "Sin ensayo": "F8CBAD"}
ANCHOS = [12, 44, 20, 14, 20, 40, 13, 40, 12]
FILA_CABECERA = 8


def leer(ruta):
    with open(ruta, encoding="utf-8-sig", newline="") as f:
        filas = list(csv.DictReader(f, delimiter=";"))
    if not filas:
        raise ValueError(f"{ruta} no tiene requisitos")
    vistos = set()
    for fila in filas:
        numero, estado = fila["Requisito"], fila["Estado"]
        if numero in vistos:
            raise ValueError(f"{numero} está repetido")
        if estado not in COLORES:
            raise ValueError(f"{numero} tiene un estado que no existe: «{estado}»")
        vistos.add(numero)
    return filas


def crear(filas, destino, titulo="Trazabilidad: de cada requisito a su ensayo"):
    libro = Workbook()
    hoja = libro.active
    hoja.title = "Trazabilidad"
    hoja["A1"] = titulo
    hoja["A1"].font = Font(bold=True, size=14)

    primera = FILA_CABECERA + 1
    ultima = FILA_CABECERA + len(filas)
    recuento = [("Requisitos", f"=COUNTA(A{primera}:A{ultima})")]
    recuento += [(e, f'=COUNTIF(G{primera}:G{ultima},"{e}")') for e in COLORES]
    for i, (etiqueta, formula) in enumerate(recuento, 3):
        hoja.cell(i, 1, etiqueta).font = Font(bold=True)
        hoja.cell(i, 2, formula).alignment = Alignment(horizontal="left")

    columnas = list(filas[0])
    for c, nombre in enumerate(columnas, 1):
        celda = hoja.cell(FILA_CABECERA, c, nombre)
        celda.font = Font(bold=True, color="FFFFFF")
        celda.fill = PatternFill("solid", fgColor="1F3A5F")
    for f, fila in enumerate(filas, primera):
        for c, nombre in enumerate(columnas, 1):
            hoja.cell(f, c, fila[nombre] or None).alignment = Alignment(wrap_text=True, vertical="top")
        hoja.cell(f, 7).fill = PatternFill("solid", fgColor=COLORES[fila["Estado"]])

    for c, ancho in enumerate(ANCHOS, 1):
        hoja.column_dimensions[get_column_letter(c)].width = ancho
    hoja.freeze_panes = f"B{primera}"
    hoja.auto_filter.ref = f"A{FILA_CABECERA}:{get_column_letter(len(columnas))}{ultima}"
    Path(destino).parent.mkdir(parents=True, exist_ok=True)
    libro.save(destino)


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    requisitos = leer(sys.argv[1])
    crear(requisitos, sys.argv[2])
    print(f"{len(requisitos)} requisitos en {sys.argv[2]}")
