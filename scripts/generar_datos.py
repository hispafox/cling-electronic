"""Genera los datos de ejemplo del taller. Todo es ficticio: productos, proveedores, precios y medidas.

Uso: python generar_datos.py <carpeta de salida>
Siempre sale lo mismo, porque la semilla es fija.
"""
import csv
import random
import sys
from datetime import date, timedelta
from pathlib import Path

A = random.Random(20261211)
HOY = date(2026, 12, 11)

# código, producto, fase, masa máx. kg, tensión V, potencia W, T. mín., T. máx., IP, vida (ciclos), ruido dB, coste objetivo €
PROYECTOS = [
    ("P-101", "Tostadora de dos ranuras", "Diseño", 1.8, 230, 900, 5, 40, 20, 10000, 55, 18),
    ("P-102", "Freidora de aire de 4 litros", "Prototipo", 4.5, 230, 1500, 5, 40, 20, 8000, 62, 46),
    ("P-103", "Estación meteorológica de exterior", "Validación", 2.2, 12, 6, -20, 55, 65, 50000, 35, 120),
    ("P-104", "Caja de control para riego", "Producción", 1.1, 24, 15, -10, 50, 66, 100000, 30, 64),
    ("P-105", "Brazo articulado para cámara de taller", "Diseño", 3.4, 24, 48, 5, 45, 40, 60000, 45, 210),
    ("P-106", "Banco de ensayo de motores pequeños", "Prototipo", 38.0, 230, 600, 10, 35, 30, 20000, 70, 980),
]
ROLES = ["Diseño mecánico", "Electrónica", "Software", "Calidad", "Compras"]
PROVEEDORES = [
    ("Mecanizados Albariza", "Mecánica"), ("Chapas del Guadalmedina", "Mecánica"), ("Plásticos Noreste", "Mecánica"),
    ("Tornillería Peñas Altas", "Mecánica"), ("Muelles Cantizal", "Mecánica"), ("Fundición Río Seco", "Mecánica"),
    ("Componentes Levadía", "Electrónica"), ("Circuitos Valdemora", "Electrónica"), ("Electrónica Tresmares", "Electrónica"),
    ("Sensores Altozano", "Electrónica"), ("Relés y Mandos Orvalle", "Electrónica"), ("Conectores Brisamar", "Electrónica"),
    ("Cables Fontalba", "Electrónica"), ("Motores Sotogrís", "Electrónica"), ("Etiquetas Montelar", "General"),
    ("Embalajes Las Tres Cruces", "General"), ("Laboratorio de Ensayos Nervalia", "Ensayos"), ("Calibraciones Puertolaz", "Ensayos"),
]
PLAZOS = {p: A.choice([5, 7, 10, 15, 20, 30, 45]) for p, _ in PROVEEDORES}

# área, texto, unidad, límite, sentido (max/min), ensayo, origen
PLANTILLAS = [
    ("Mecánica", "La masa total no pasa de {v} kg", "kg", lambda p: p[3], "max", "Pesada en báscula calibrada", "Cliente"),
    ("Mecánica", "El conjunto aguanta una caída de {v} mm sobre superficie dura", "mm", lambda p: 800 if p[3] < 5 else 100, "min", "Caída sobre placa de acero", "Cliente"),
    ("Mecánica", "La carcasa soporta una fuerza de {v} N en el centro de la tapa", "N", lambda p: 250 if p[3] < 5 else 900, "min", "Fuerza con punzón y dinamómetro", "Diseño"),
    ("Mecánica", "La flecha máxima del soporte es de {v} mm con la carga de uso", "mm", lambda p: 1.5, "max", "Flecha con reloj comparador", "Diseño"),
    ("Mecánica", "La holgura entre piezas móviles no pasa de {v} mm", "mm", lambda p: 0.4, "max", "Galgas de espesores", "Fabricación"),
    ("Mecánica", "El par de apriete de los tornillos de cierre llega a {v} N·m", "N·m", lambda p: 1.2 if p[3] < 5 else 8, "min", "Llave dinamométrica", "Fabricación"),
    ("Mecánica", "El mecanismo aguanta {v} ciclos de uso", "ciclos", lambda p: p[9], "min", "Banco de ciclos", "Cliente"),
    ("Mecánica", "La fuerza para accionar el mando no pasa de {v} N", "N", lambda p: 20, "max", "Dinamómetro en el mando", "Cliente"),
    ("Térmica", "Las zonas que se tocan no pasan de {v} °C", "°C", lambda p: 60, "max", "Termopares con el equipo a régimen", "Seguridad"),
    ("Térmica", "El equipo funciona a {v} °C de temperatura ambiente", "°C", lambda p: p[7], "min", "Cámara climática, calor", "Cliente"),
    ("Térmica", "El interior de la caja de control no pasa de {v} °C", "°C", lambda p: 75, "max", "Termopares en la placa", "Diseño"),
    ("Térmica", "El equipo llega a régimen antes de {v} s", "s", lambda p: 120, "max", "Cronómetro y termopar", "Cliente"),
    ("Electrónica", "El consumo no pasa de {v} W", "W", lambda p: p[5], "max", "Analizador de potencia", "Cliente"),
    ("Electrónica", "El consumo en reposo no pasa de {v} W", "W", lambda p: 0.5, "max", "Analizador de potencia, 30 min en reposo", "Cliente"),
    ("Electrónica", "La resistencia de aislamiento llega a {v} MΩ", "MΩ", lambda p: 7, "min", "Medidor de aislamiento a 500 V", "Seguridad"),
    ("Electrónica", "La continuidad de tierra no pasa de {v} Ω", "Ω", lambda p: 0.1, "max", "Micróhmetro entre borne y chasis", "Seguridad"),
    ("Electrónica", "La tensión de la alimentación de control se queda por encima de {v} V", "V", lambda p: 4.75, "min", "Osciloscopio, carga máxima", "Diseño"),
    ("Electrónica", "El rizado de la alimentación no pasa de {v} mV", "mV", lambda p: 50, "max", "Osciloscopio, 20 MHz", "Diseño"),
    ("Electrónica", "Las pistas de potencia no se calientan más de {v} °C sobre el ambiente", "°C", lambda p: 20, "max", "Cámara termográfica", "Diseño"),
    ("Electrónica", "El equipo arranca con la red al {v} % de su valor", "%", lambda p: 90, "max", "Fuente regulable", "Diseño"),
    ("Software", "El equipo responde a una pulsación antes de {v} ms", "ms", lambda p: 150, "max", "Captura con analizador lógico", "Cliente"),
    ("Software", "Tras un bloqueo, el control se reinicia antes de {v} ms", "ms", lambda p: 500, "max", "Bloqueo provocado por depurador", "Seguridad"),
    ("Software", "El registro guarda al menos {v} eventos", "eventos", lambda p: 1000, "min", "Lectura del registro", "Cliente"),
    ("Software", "El error de la medida de temperatura no pasa de {v} °C", "°C", lambda p: 1.5, "max", "Comparación con sonda patrón", "Cliente"),
    ("Software", "Las pruebas automáticas cubren al menos el {v} % del código de control", "%", lambda p: 80, "min", "Informe de cobertura", "Calidad"),
    ("Ambiente", "El ruido a un metro no pasa de {v} dB", "dB", lambda p: p[10], "max", "Sonómetro a un metro", "Cliente"),
    ("Ambiente", "El equipo aguanta {v} h en cámara de niebla salina", "h", lambda p: 96 if p[8] >= 65 else 24, "min", "Niebla salina", "Cliente"),
    ("Ambiente", "La caja aguanta {v} min bajo chorro de agua sin que entre", "min", lambda p: 3 if p[8] >= 65 else 1, "min", "Chorro de agua con boquilla", "Cliente"),
    ("Ambiente", "El equipo aguanta {v} min de vibración por eje", "min", lambda p: 30, "min", "Mesa de vibración, tres ejes", "Cliente"),
    ("Fabricación", "El montaje de una unidad no pasa de {v} min", "min", lambda p: 12 if p[3] < 5 else 90, "max", "Cronometraje de cinco unidades", "Fabricación"),
    ("Fabricación", "El coste de materiales no pasa de {v} €", "€", lambda p: p[11], "max", "Suma del escandallo", "Cliente"),
    ("Fabricación", "El número de referencias distintas de tornillo no pasa de {v}", "ref.", lambda p: 4, "max", "Recuento en la lista de materiales", "Fabricación"),
    ("Calidad", "La repetibilidad de la medida principal no pasa del {v} %", "%", lambda p: 5, "max", "Diez medidas con dos operarios", "Calidad"),
    ("Calidad", "El marcado se lee después de {v} pasadas con un paño húmedo", "pasadas", lambda p: 50, "min", "Frotado manual", "Calidad"),
    ("Calidad", "Cada unidad guarda su número de serie durante {v} años", "años", lambda p: 10, "min", "Revisión del registro", "Calidad"),
]
PIEZAS = [
    ("Carcasa superior", "Mecánica", 2.1, 1), ("Carcasa inferior", "Mecánica", 2.4, 1), ("Tornillo M3 × 8", "Mecánica", 0.03, 12),
    ("Tornillo M4 × 12", "Mecánica", 0.05, 8), ("Arandela dentada M4", "Mecánica", 0.02, 8), ("Muelle de retorno", "Mecánica", 0.35, 2),
    ("Soporte de chapa plegada", "Mecánica", 1.8, 2), ("Eje de acero de 6 mm", "Mecánica", 1.1, 1), ("Casquillo de bronce", "Mecánica", 0.6, 2),
    ("Junta tórica", "Mecánica", 0.12, 2), ("Pie de goma", "Mecánica", 0.08, 4), ("Placa de control", "Electrónica", 3.9, 1),
    ("Microcontrolador de 8 bits", "Electrónica", 0.62, 1), ("Regulador de 5 V", "Electrónica", 0.41, 1), ("Regulador de 12 V", "Electrónica", 0.46, 1),
    ("Relé de 12 V", "Electrónica", 1.35, 1), ("Fusible térmico", "Electrónica", 0.9, 1), ("Varistor", "Electrónica", 0.28, 1),
    ("Condensador electrolítico", "Electrónica", 0.11, 4), ("Resistencia de 1 %", "Electrónica", 0.01, 22), ("Diodo rectificador", "Electrónica", 0.04, 4),
    ("Conector de cuatro vías", "Electrónica", 0.33, 3), ("Cable de red con clavija", "Electrónica", 2.6, 1), ("Mazo de cables interno", "Electrónica", 1.9, 1),
    ("Sensor de temperatura", "Electrónica", 0.85, 2), ("Pulsador", "Electrónica", 0.22, 3), ("LED indicador", "Electrónica", 0.05, 2),
    ("Zumbador", "Electrónica", 0.38, 1), ("Etiqueta de características", "General", 0.06, 1), ("Caja de cartón", "General", 0.75, 1),
]
CAUSAS = ["Plano con una cota antigua", "Pieza recibida fuera de tolerancia", "Montaje sin seguir la instrucción", "Cambio sin avisar a compras",
          "Equipo de medida sin calibrar", "Documento con dos versiones", "Error de cálculo", "Proveedor cambió el material"]
MOTIVOS = ["Abaratar la pieza", "El proveedor deja de fabricarla", "No pasa el ensayo", "Facilitar el montaje", "Lo pide el cliente", "Reducir referencias"]


def n(x):
    x = round(x, 2)
    return str(int(x) if x == int(x) else x).replace(".", ",")


def generar():
    t = {k: [] for k in ["proyectos", "requisitos", "ensayos", "componentes", "proveedores", "hallazgos", "cambios", "no-conformidades", "entregas"]}
    for nombre, tipo in PROVEEDORES:
        t["proveedores"].append({"Proveedor": nombre, "Tipo": tipo, "Plazo (días)": PLAZOS[nombre], "Valoración (1 a 5)": A.randint(2, 5),
                                 "Última auditoría": HOY - timedelta(days=A.randint(40, 900))})
    for p in PROYECTOS:
        cod, producto, fase = p[:3]
        inicio = HOY - timedelta(days=A.randint(150, 420))
        t["proyectos"].append({"Proyecto": cod, "Producto": producto, "Fase": fase, "Inicio": inicio, "Entrega prevista": HOY + timedelta(days=A.randint(20, 240)),
                               "Coste objetivo (€)": n(p[11])})
        avance = {"Diseño": 0.35, "Prototipo": 0.65, "Validación": 0.85, "Producción": 1.0}[fase]
        for i, (area, texto, unidad, limite, sentido, metodo, origen) in enumerate(PLANTILLAS, 1):
            v = limite(p)
            req = f"{cod}-R{i:02}"
            con_ensayo = A.random() > 0.14
            t["requisitos"].append({"Proyecto": cod, "Requisito": req, "Área": area, "Qué tiene que cumplir": texto.format(v=n(v)), "Límite": n(v), "Unidad": unidad,
                                    "Sentido": "Como máximo" if sentido == "max" else "Como mínimo", "Origen": origen, "Versión": A.choice("AAABBC"),
                                    "Responsable": {"Mecánica": "Diseño mecánico", "Térmica": "Diseño mecánico", "Ambiente": "Calidad", "Fabricación": "Compras"}.get(area, area)})
            if not con_ensayo:
                continue
            for vez in range(1, 4):
                hecho = A.random() < avance
                falla = hecho and A.random() < (0.16 if vez == 1 else 0.05)
                holgura = A.uniform(0.02, 0.25)
                signo = (1 if falla else -1) * (1 if sentido == "max" else -1)
                medida = v * (1 + signo * holgura)
                if unidad in ("ciclos", "eventos", "pasadas", "años", "ref."):
                    medida = round(medida)
                cumple = medida <= v if sentido == "max" else medida >= v
                fecha = inicio + timedelta(days=A.randint(30, max(31, (HOY - inicio).days - 1)))
                t["ensayos"].append({"Ensayo": f"E-{len(t['ensayos']) + 1:04}", "Requisito": req, "Método": metodo, "Muestra": f"{cod}-M{vez:02}",
                                     "Fecha": fecha if hecho else "", "Medida": n(medida) if hecho else "", "Unidad": unidad,
                                     "Resultado": ("Cumple" if cumple else "No cumple") if hecho else "Pendiente", "Lo hace": A.choice(["Calidad", "Calidad", "Electrónica", "Laboratorio externo"])})
        escala = p[11] / 30
        for i, (pieza, tipo, precio, cant) in enumerate(PIEZAS, 1):
            prov = A.choice([x for x, y in PROVEEDORES if y == tipo])
            t["componentes"].append({"Proyecto": cod, "Referencia": f"{cod}-C{i:02}", "Pieza": pieza, "Cantidad": cant, "Precio unitario (€)": n(max(0.01, precio * A.uniform(0.7, 1.3) * max(0.4, escala ** 0.5))),
                                     "Proveedor": prov, "Plazo (días)": PLAZOS[prov], "En almacén": A.choice([0, 0, 5, 20, 50, 120, 400]), "Crítica": A.choice(["Sí", "No", "No", "No"])})
        reqs = [r["Requisito"] for r in t["requisitos"] if r["Proyecto"] == cod]
        for _ in range(25):
            abierto = inicio + timedelta(days=A.randint(20, (HOY - inicio).days))
            cerrado = A.random() < avance * 0.85
            tipo = A.choice(["Contradicción", "Hueco", "Duda técnica"])
            frase = {"Contradicción": "El valor del plano y el del requisito no coinciden", "Hueco": "Falta decir con qué se mide", "Duda técnica": "El margen parece justo para el uso previsto"}[tipo]
            t["hallazgos"].append({"Hallazgo": f"H-{len(t['hallazgos']) + 1:03}", "Proyecto": cod, "Requisito": A.choice(reqs), "Tipo": tipo, "Hallazgo en una frase": frase,
                                   "Gravedad": A.choices(["Bloquea", "Corregir", "Observación"], [1, 4, 3])[0], "Lo vio": A.choice(ROLES), "Abierto": abierto,
                                   "Cerrado": min(HOY, abierto + timedelta(days=A.randint(1, 60))) if cerrado else "", "Decisión": A.choice(["Se cambia el diseño", "Se cambia el requisito", "Se acepta"]) if cerrado else ""})
        for _ in range(10):
            pieza = A.randint(1, len(PIEZAS))
            t["cambios"].append({"Cambio": f"C-{len(t['cambios']) + 1:03}", "Proyecto": cod, "Pieza": f"{cod}-C{pieza:02}", "Motivo": A.choice(MOTIVOS), "Pedido": inicio + timedelta(days=A.randint(30, (HOY - inicio).days)),
                                 "Coste por unidad (€)": n(A.uniform(-1.5, 2.5)), "Estado": A.choices(["Aprobado", "En estudio", "Rechazado"], [5, 3, 2])[0], "Requisito afectado": A.choice(reqs)})
        for _ in range(9):
            abierta = inicio + timedelta(days=A.randint(30, (HOY - inicio).days))
            t["no-conformidades"].append({"No conformidad": f"NC-{len(t['no-conformidades']) + 1:03}", "Proyecto": cod, "Referencia": f"{cod}-C{A.randint(1, len(PIEZAS)):02}", "Detectada en": A.choice(["Recepción", "Montaje", "Ensayo", "Cliente"]),
                                          "Causa": A.choice(CAUSAS), "Unidades": A.randint(1, 40), "Coste (€)": n(A.uniform(8, 620)), "Abierta": abierta, "Estado": A.choices(["Cerrada", "En curso", "Abierta"], [5, 3, 2])[0]})
        for hito, dias in [("Requisitos aprobados", -90), ("Revisión de diseño", -30), ("Planos para prototipo", 5), ("Prototipo montado", 12), ("Informe de ensayos", 26), ("Expediente técnico", 45), ("Primera serie", 80)]:
            fecha = HOY + timedelta(days=dias + A.randint(-8, 14))
            t["entregas"].append({"Proyecto": cod, "Entrega": hito, "Fecha": fecha, "Responsable": A.choice(ROLES), "Estado": ("Entregado" if A.random() < 0.8 else "Retrasado") if fecha < HOY else "Pendiente"})
    return t


def guardar(tablas, carpeta):
    carpeta.mkdir(parents=True, exist_ok=True)
    for nombre, filas in tablas.items():
        with open(carpeta / f"{nombre}.csv", "w", encoding="utf-8-sig", newline="") as f:
            w = csv.DictWriter(f, filas[0].keys(), delimiter=";")
            w.writeheader()
            for fila in filas:
                w.writerow({k: v.strftime("%d/%m/%Y") if isinstance(v, date) else v for k, v in fila.items()})


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    datos = generar()
    guardar(datos, Path(sys.argv[1]))
    for nombre, filas in datos.items():
        print(f"{nombre}: {len(filas)} filas")
