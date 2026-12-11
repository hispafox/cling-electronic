"""Pasa a Word una revisión de diseño escrita en Markdown.

Uso: python crear_informe.py revisiones/diseno.md entregables/diseno-revision.docx
Necesita python-docx.
"""
import re
import sys
from pathlib import Path

from docx import Document
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Pt, RGBColor

CAMPOS = ["Tipo", "Gravedad", "Dónde", "Qué se ve", "Pregunta para el equipo"]
GRAVEDADES = {"Bloquea": "F8CBAD", "Corregir": "FFF2CC", "Observación": "DDEBF7"}


def leer(ruta):
    texto = Path(ruta).read_text(encoding="utf-8")
    cabecera, *bloques = re.split(r"(?m)^## ", texto)
    titulo = re.search(r"(?m)^# (.+)$", cabecera)
    if not titulo:
        raise ValueError("Falta el título de la revisión")
    hallazgos = []
    for bloque in bloques:
        numero, _, frase = bloque.splitlines()[0].partition(" · ")
        datos = dict(re.findall(r"(?m)^([^:\n]+): (.+)$", bloque))
        faltan = [c for c in CAMPOS if c not in datos]
        if faltan:
            raise ValueError(f"{numero}: falta {', '.join(faltan)}")
        if datos["Gravedad"] not in GRAVEDADES:
            raise ValueError(f"{numero}: gravedad «{datos['Gravedad']}» no existe")
        hallazgos.append({"numero": numero, "frase": frase, **{c: datos[c] for c in CAMPOS}})
    orden = list(GRAVEDADES)
    hallazgos.sort(key=lambda h: orden.index(h["Gravedad"]))
    return titulo[1], dict(re.findall(r"(?m)^(Documento|Fecha): (.+)$", cabecera)), hallazgos


def pintar(celda, color):
    fondo = OxmlElement("w:shd")
    fondo.set(qn("w:val"), "clear")
    fondo.set(qn("w:fill"), color)
    celda._tc.get_or_add_tcPr().append(fondo)


def crear(titulo, datos, hallazgos, destino):
    doc = Document()
    doc.styles["Normal"].font.name = "Calibri"
    doc.styles["Normal"].font.size = Pt(11)
    doc.add_heading(titulo, 0)
    for clave, valor in datos.items():
        doc.add_paragraph().add_run(f"{clave}: {valor}").font.color.rgb = RGBColor(0x59, 0x59, 0x59)

    doc.add_heading("Resumen", 1)
    tabla = doc.add_table(rows=1, cols=3, style="Table Grid")
    for celda, texto in zip(tabla.rows[0].cells, ["N.º", "Hallazgo", "Gravedad"]):
        celda.paragraphs[0].add_run(texto).bold = True
    for h in hallazgos:
        celdas = tabla.add_row().cells
        for celda, texto in zip(celdas, [h["numero"], h["frase"], h["Gravedad"]]):
            celda.text = texto
        pintar(celdas[2], GRAVEDADES[h["Gravedad"]])

    doc.add_heading("Detalle", 1)
    for h in hallazgos:
        doc.add_heading(f"{h['numero']} · {h['frase']}", 2)
        for campo in CAMPOS:
            parrafo = doc.add_paragraph()
            parrafo.add_run(f"{campo}: ").bold = True
            parrafo.add_run(h[campo])

    doc.add_heading("Decisión del equipo", 1)
    doc.add_paragraph("Revisado por:\n\nFecha:\n\nDecisión:")
    Path(destino).parent.mkdir(parents=True, exist_ok=True)
    doc.save(destino)


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    contenido = leer(sys.argv[1])
    crear(*contenido, sys.argv[2])
    print(f"{len(contenido[2])} hallazgos en {sys.argv[2]}")
