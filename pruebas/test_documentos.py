"""Pruebas de los dos documentos. Se lanzan con: python -m unittest discover pruebas"""
import sys
import tempfile
import unittest
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
for habilidad in ("matriz-trazabilidad", "informe-revision"):
    sys.path.insert(0, str(RAIZ / ".claude/skills" / habilidad / "scripts"))

import crear_informe  # noqa: E402
import crear_matriz  # noqa: E402
from docx import Document  # noqa: E402
from openpyxl import load_workbook  # noqa: E402


class Matriz(unittest.TestCase):
    def setUp(self):
        self.carpeta = Path(tempfile.mkdtemp())
        self.texto = (RAIZ / "datos/matriz.csv").read_text(encoding="utf-8-sig")

    def escribir(self, texto):
        ruta = self.carpeta / "matriz.csv"
        ruta.write_text(texto, encoding="utf-8-sig")
        return ruta

    def test_recuento_de_la_tostadora(self):
        estados = [f["Estado"] for f in crear_matriz.leer(RAIZ / "datos/matriz.csv")]
        self.assertEqual(15, len(estados))
        self.assertEqual([8, 3, 4], [estados.count(e) for e in crear_matriz.COLORES])

    def test_el_excel_lleva_una_fila_por_requisito(self):
        destino = self.carpeta / "m.xlsx"
        crear_matriz.crear(crear_matriz.leer(RAIZ / "datos/matriz.csv"), destino)
        hoja = load_workbook(destino).active
        self.assertEqual(["R-01", "R-15"], [hoja["A9"].value, hoja["A23"].value])
        self.assertEqual('=COUNTIF(G9:G23,"Sin ensayo")', hoja["B6"].value)

    def test_un_requisito_repetido_se_rechaza(self):
        with self.assertRaisesRegex(ValueError, "R-01 está repetido"):
            crear_matriz.leer(self.escribir(self.texto.replace("R-02;", "R-01;")))

    def test_un_estado_desconocido_se_rechaza(self):
        with self.assertRaisesRegex(ValueError, "no existe"):
            crear_matriz.leer(self.escribir(self.texto.replace(";Parcial;", ";A medias;")))


class Informe(unittest.TestCase):
    def setUp(self):
        self.carpeta = Path(tempfile.mkdtemp())

    def test_el_word_ordena_por_gravedad(self):
        destino = self.carpeta / "r.docx"
        crear_informe.crear(*crear_informe.leer(RAIZ / "revisiones/diseno.md"), destino)
        filas = [[c.text for c in f.cells] for f in Document(destino).tables[0].rows][1:]
        self.assertEqual(8, len(filas))
        self.assertEqual(["Bloquea"] * 2 + ["Corregir"] * 4 + ["Observación"] * 2, [f[2] for f in filas])

    def test_un_hallazgo_sin_pregunta_se_rechaza(self):
        ruta = self.carpeta / "r.md"
        ruta.write_text("# R\n\n## H-01 · Algo\n\nTipo: Hueco\nGravedad: Corregir\nDónde: 1\nQué se ve: x\n", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "falta Pregunta"):
            crear_informe.leer(ruta)


if __name__ == "__main__":
    unittest.main()
