"""Genera la cartera grande: 40 electrodomésticos ficticios con todo su historial.

Uso: python scripts/generar_cartera.py datos/cartera
Productos, proveedores, precios, medidas y decisiones son inventados. Siempre sale lo mismo.
Usa las mismas plantillas que generar_datos.py, que hace los seis productos de los laboratorios.
"""
import random
import sys
from datetime import timedelta
from pathlib import Path

from generar_datos import CAUSAS, HOY, MOTIVOS, PIEZAS, PLANTILLAS, ROLES, guardar, n
from generar_datos import PROVEEDORES as PRIMEROS

A = random.Random(20261212)

# producto, masa kg, tensión V, potencia W, IP, vida en ciclos, ruido dB, coste objetivo €
PRODUCTOS = [
    ("Tostadora de cuatro ranuras", 2.6, 230, 1600, 20, 10000, 55, 27), ("Hervidor de agua de 1,7 litros", 1.3, 230, 2200, 20, 12000, 68, 15),
    ("Cafetera de goteo", 2.1, 230, 900, 20, 9000, 58, 22), ("Cafetera exprés manual", 4.8, 230, 1450, 20, 15000, 66, 74),
    ("Molinillo de café", 1.1, 230, 150, 20, 8000, 82, 14), ("Batidora de mano", 1.2, 230, 800, 20, 9000, 79, 17),
    ("Robot de cocina", 7.9, 230, 1500, 20, 12000, 76, 168), ("Amasadora planetaria", 8.6, 230, 1000, 20, 10000, 74, 121),
    ("Exprimidor eléctrico", 1.4, 230, 85, 20, 15000, 70, 13), ("Licuadora lenta", 5.1, 230, 240, 20, 10000, 62, 64),
    ("Sandwichera", 1.6, 230, 750, 20, 8000, 40, 14), ("Gofrera", 2.2, 230, 1000, 20, 8000, 40, 18),
    ("Plancha de asar", 3.0, 230, 2000, 20, 8000, 42, 25), ("Horno de sobremesa de 30 litros", 9.4, 230, 1800, 20, 10000, 48, 69),
    ("Microondas de 23 litros", 12.5, 230, 1250, 20, 20000, 56, 71), ("Olla de cocción lenta", 4.1, 230, 280, 20, 8000, 35, 29),
    ("Arrocera", 2.7, 230, 700, 20, 8000, 38, 21), ("Yogurtera", 1.5, 230, 25, 20, 6000, 30, 15),
    ("Envasadora al vacío", 2.4, 230, 120, 20, 12000, 72, 33), ("Deshidratador de alimentos", 3.3, 230, 350, 20, 6000, 52, 31),
    ("Panificadora", 5.6, 230, 600, 20, 7000, 54, 52), ("Campana extractora de 60 cm", 9.8, 230, 165, 20, 25000, 64, 66),
    ("Nevera para vinos de 12 botellas", 14.2, 230, 70, 20, 50000, 38, 95), ("Aspiradora sin cable", 2.7, 25, 400, 20, 12000, 78, 92),
    ("Aspiradora de trineo", 5.2, 230, 800, 20, 12000, 75, 61), ("Robot aspirador", 3.6, 14, 45, 20, 15000, 65, 118),
    ("Fregona a vapor", 2.8, 230, 1300, 40, 8000, 60, 37), ("Plancha de vapor", 1.5, 230, 2400, 20, 10000, 58, 20),
    ("Centro de planchado", 4.4, 230, 2400, 20, 12000, 66, 63), ("Cepillo de vapor para ropa", 1.1, 230, 1500, 20, 7000, 60, 18),
    ("Ventilador de torre", 4.0, 230, 45, 20, 30000, 52, 28), ("Ventilador de techo", 6.2, 230, 65, 20, 50000, 48, 59),
    ("Calefactor cerámico", 1.9, 230, 2000, 20, 12000, 54, 19), ("Radiador de aceite", 9.1, 230, 2000, 20, 15000, 30, 41),
    ("Humidificador ultrasónico", 1.8, 230, 30, 20, 20000, 38, 22), ("Deshumidificador de 12 litros", 11.7, 230, 220, 20, 25000, 46, 89),
    ("Secador de pelo", 0.6, 230, 2100, 20, 9000, 81, 12), ("Afeitadora recargable", 0.3, 5, 6, 67, 15000, 60, 24),
    ("Cepillo de dientes eléctrico", 0.2, 5, 2, 67, 20000, 62, 16), ("Báscula de cocina", 0.7, 3, 1, 40, 30000, 20, 8),
]
FASES = ["Idea", "Diseño", "Diseño", "Prototipo", "Prototipo", "Validación", "Producción", "Producción", "Producción"]
AVANCE = {"Idea": 0.1, "Diseño": 0.3, "Prototipo": 0.6, "Validación": 0.85, "Producción": 1.0}
PROVEEDORES = PRIMEROS + [
    ("Estampados Valdelagua", "Mecánica"), ("Inyección Costa Brava Sur", "Mecánica"), ("Aceros Montequinto", "Mecánica"), ("Resortes Albariño", "Mecánica"),
    ("Troqueles Sierra Parda", "Mecánica"), ("Juntas y Retenes Olivar", "Mecánica"), ("Gomas Técnicas Arrabal", "Mecánica"), ("Plegados Río Tinto Viejo", "Mecánica"),
    ("Placas Nordeste", "Electrónica"), ("Semiconductores Faro Azul", "Electrónica"), ("Transformadores Peñalara Baja", "Electrónica"), ("Cableados Entrerríos", "Electrónica"),
    ("Baterías Altamar", "Electrónica"), ("Sondas Térmicas Retama", "Electrónica"), ("Motores Pequeños Duero Alto", "Electrónica"), ("Pulsadores Trigal", "Electrónica"),
    ("Imprenta Técnica Alameda", "General"), ("Cartonajes del Henar", "General"), ("Laboratorio Electrotécnico Vega Norte", "Ensayos"), ("Ensayos Climáticos Brezal", "Ensayos"),
]
PLAZO = {p: A.choice([3, 5, 7, 10, 12, 15, 20, 25, 30, 45, 60]) for p, _ in PROVEEDORES}
SECCION = {"Mecánica": "4", "Térmica": "5", "Electrónica": "6", "Software": "7", "Ambiente": "8", "Fabricación": "9", "Calidad": "10"}
FALTA = ["Falta repetirlo con tres muestras más", "Falta probarlo con la tensión un 10 % por debajo", "Falta probarlo con la tensión un 10 % por encima", "Solo se ha hecho en vacío",
         "Falta hacerlo a la temperatura más alta", "Falta medirlo después del ensayo de vida", "Falta el informe del laboratorio", "Se ha hecho con una pieza provisional"]
DECISIONES = ["Se cambia el diseño", "Se cambia el requisito", "Se acepta"]


def hallazgo(requisito, medidas, piezas):
    """Un hallazgo que habla de datos que existen: el requisito, una medida suya o una pieza del producto."""
    num, limite, unidad = requisito["Requisito"], requisito["Límite"], requisito["Unidad"]
    pieza = A.choice(piezas)
    valor = float(limite.replace(",", "."))
    otro = n(valor * A.choice([0.8, 0.9, 1.1, 1.2, 1.25]))
    opciones = [
        ("Contradicción", "Corregir", f"El plano y {num} no dicen lo mismo", f"El requisito pide {limite} {unidad} y el plano lleva {otro} {unidad}.", "¿Cuál de los dos manda?"),
        ("Contradicción", "Corregir", f"La cantidad de «{pieza['Pieza']}» no coincide", f"La lista de piezas lleva {pieza['Cantidad']} y el diseño habla de {int(pieza['Cantidad']) + A.choice([1, 2])}.", "¿Se corrige la lista o el diseño?"),
        ("Contradicción", "Observación", f"El manual redondea el dato de {num}", f"El manual dice «unos {n(round(valor))} {unidad}» y el requisito, {limite} {unidad}.", "¿Se pone el valor exacto en el manual?"),
        ("Hueco", "Corregir", f"{num} no dice en qué condiciones se mide", "No consta la temperatura del laboratorio ni la tensión de alimentación.", "¿En qué condiciones se da por bueno?"),
        ("Hueco", "Corregir", f"Falta la tolerancia de «{pieza['Pieza']}»", "El plano da la medida nominal y deja la tolerancia en blanco.", "¿Qué tolerancia admite el montaje?"),
        ("Hueco", "Observación", f"El precio de «{pieza['Pieza']}» está sin confirmar", f"Los {pieza['Precio unitario (€)']} € salen de una oferta sin fecha.", "¿Quién pide una oferta nueva?"),
        ("Duda técnica", "Observación", f"«{pieza['Pieza']}» depende de un solo proveedor", f"Solo la sirve {pieza['Proveedor']}, en {pieza['Plazo (días)']} días.", "¿Se busca una segunda fuente?"),
        ("Duda técnica", "Bloquea" if requisito["Origen"] == "Seguridad" else "Corregir", f"No se sabe cómo envejece lo que pide {num}", "Todas las medidas son de muestras nuevas.", "¿Hace falta medirlo después del ensayo de vida?"),
    ]
    if medidas:
        m = A.choice(medidas)
        margen = abs(float(m["Medida"].replace(",", ".")) - valor) / valor * 100 if valor else 0
        if m["Resultado"] == "No cumple":
            opciones = [("Duda técnica", "Bloquea", f"{num} no cumple en la muestra {m['Muestra']}", f"La medida es {m['Medida']} {unidad} y el límite, {limite} {unidad}.", "¿Ha fallado la muestra, el método o el diseño?")] * 4 + opciones
        elif margen < 6:
            opciones = [("Duda técnica", "Corregir", f"{num} cumple con un margen del {n(round(margen, 1))} %", f"La medida es {m['Medida']} {unidad} y el límite, {limite} {unidad}.", "¿Basta ese margen con el producto envejecido?")] * 3 + opciones
    return A.choice(opciones)


def generar():
    t = {k: [] for k in ["productos", "requisitos", "ensayos", "componentes", "proveedores", "hallazgos", "cambios", "no-conformidades", "entregas"]}
    for nombre, tipo in PROVEEDORES:
        t["proveedores"].append({"Proveedor": nombre, "Tipo": tipo, "Plazo (días)": PLAZO[nombre], "Valoración (1 a 5)": A.choices([1, 2, 3, 4, 5], [1, 2, 5, 6, 4])[0], "Última auditoría": HOY - timedelta(days=A.randint(20, 1100))})
    for i, (producto, masa, tension, potencia, ip, ciclos, ruido, coste) in enumerate(PRODUCTOS):
        cod, fase = f"P-{201 + i}", A.choice(FASES)
        p = (cod, producto, fase, masa, tension, potencia, 5, 40, ip, ciclos, ruido, coste)
        inicio = HOY - timedelta(days=A.randint(60, 900))
        avance = AVANCE[fase]
        dias = (HOY - inicio).days
        t["productos"].append({"Producto": cod, "Nombre": producto, "Fase": fase, "Inicio": inicio, "Entrega prevista": HOY + timedelta(days=A.randint(15, 420)), "Responsable": A.choice(ROLES[:4]), "Coste objetivo (€)": n(coste)})

        escala = coste / sum(precio * cant for _, _, precio, cant in PIEZAS) * A.uniform(0.78, 1.18)
        piezas = []
        for j, (pieza, tipo, precio, cant) in enumerate(PIEZAS, 1):
            prov = A.choice([x for x, y in PROVEEDORES if y == tipo])
            piezas.append({"Producto": cod, "Referencia": f"{cod}-C{j:02}", "Pieza": pieza, "Cantidad": cant, "Precio unitario (€)": n(max(0.01, precio * A.uniform(0.75, 1.25) * escala)), "Proveedor": prov,
                           "Plazo (días)": PLAZO[prov], "En almacén": A.choice([0, 0, 0, 10, 25, 60, 150, 500, 1200]), "Crítica": A.choice(["Sí", "No", "No", "No"])})
        t["componentes"] += piezas

        for j, (area, texto, unidad, limite, sentido, metodo, origen) in enumerate(PLANTILLAS, 1):
            v, num = limite(p), f"R-{j:02}"
            cobertura = A.choices(["Con ensayo", "Parcial", "Sin ensayo"], [0.55 + 0.3 * avance, 0.15, 0.3 - 0.25 * avance + 0.02])[0]
            requisito = {"Producto": cod, "Requisito": num, "Área": area, "Qué tiene que cumplir": texto.format(v=n(v)), "Límite": n(v), "Unidad": unidad, "Sentido": "Como máximo" if sentido == "max" else "Como mínimo",
                         "Origen": origen, "Sección": f"{SECCION[area]}.{A.randint(1, 6)}", "Componentes": ", ".join(sorted({f"C{A.randint(1, len(PIEZAS)):02}" for _ in range(A.randint(1, 3))})),
                         "Cobertura": cobertura, "Qué falta": A.choice(FALTA) if cobertura == "Parcial" else ""}
            t["requisitos"].append(requisito)
            medidas = []
            for vez in range(1, A.randint(1, 5) + 1 if cobertura != "Sin ensayo" else 1):
                hecho = A.random() < avance
                falla = hecho and A.random() < (0.12 if fase != "Producción" else 0.05)
                medida = v * (1 + (1 if falla else -1) * (1 if sentido == "max" else -1) * A.uniform(0.01, 0.22))
                if unidad in ("ciclos", "eventos", "pasadas", "años", "ref."):
                    medida = round(medida)
                medida = round(medida, 2)
                cumple = medida <= v if sentido == "max" else medida >= v
                ensayo = {"Ensayo": f"E-{len(t['ensayos']) + 1:05}", "Producto": cod, "Requisito": num, "Método": metodo, "Muestra": f"M{vez:02}", "Fecha": inicio + timedelta(days=A.randint(20, dias - 1)) if hecho else "",
                          "Medida": n(medida) if hecho else "", "Unidad": unidad, "Resultado": ("Cumple" if cumple else "No cumple") if hecho else "Pendiente",
                          "Evidencia": f"INF-{inicio.year}-{A.randint(100, 999)}" if hecho else "", "Lo hace": A.choice(["Calidad", "Calidad", "Electrónica", "Laboratorio externo"])}
                t["ensayos"].append(ensayo)
                if hecho:
                    medidas.append(ensayo)
            for _ in range(A.choices([0, 1, 2], [50, 38, 12])[0]):
                tipo, gravedad, frase, se_ve, pregunta = hallazgo(requisito, medidas, piezas)
                abierto = inicio + timedelta(days=A.randint(15, dias))
                cerrado = A.random() < 0.25 + 0.6 * avance
                t["hallazgos"].append({"Producto": cod, "Hallazgo": f"H-{sum(h['Producto'] == cod for h in t['hallazgos']) + 1:02}", "Requisito": num, "Frase": frase, "Tipo": tipo, "Gravedad": gravedad, "Dónde": f"diseño, {requisito['Sección']}",
                                       "Qué se ve": se_ve, "Pregunta": pregunta, "Lo vio": A.choice(ROLES), "Abierto": abierto, "Decisión": A.choice(DECISIONES) if cerrado else "",
                                       "Decide": A.choice(ROLES) if cerrado else "", "Cerrado": min(HOY, abierto + timedelta(days=A.randint(1, 75))) if cerrado else ""})

        for _ in range(A.randint(4, 18)):
            t["cambios"].append({"Cambio": f"C-{len(t['cambios']) + 1:04}", "Producto": cod, "Referencia": A.choice(piezas)["Referencia"], "Motivo": A.choice(MOTIVOS), "Pedido": inicio + timedelta(days=A.randint(15, dias)), "Coste por unidad (€)": n(A.uniform(-0.06, 0.08) * coste),
                                 "Estado": A.choices(["Aprobado", "En estudio", "Rechazado"], [5, 3, 2])[0], "Requisito afectado": f"R-{A.randint(1, len(PLANTILLAS)):02}"})
        for _ in range(round(A.randint(3, 22) * max(0.2, avance))):
            t["no-conformidades"].append({"No conformidad": f"NC-{len(t['no-conformidades']) + 1:04}", "Producto": cod, "Referencia": A.choice(piezas)["Referencia"], "Detectada en": A.choice(["Recepción", "Recepción", "Montaje", "Ensayo", "Cliente"]),
                                          "Causa": A.choices(CAUSAS, [6, 9, 5, 7, 2, 4, 2, 5])[0], "Unidades": A.randint(1, 60), "Coste (€)": n(A.uniform(8, 900)), "Abierta": inicio + timedelta(days=A.randint(20, dias)), "Estado": A.choices(["Cerrada", "En curso", "Abierta"], [6, 3, 2])[0]})
        for hito, desfase in [("Requisitos aprobados", -90), ("Revisión de diseño", -40), ("Planos para prototipo", 4), ("Prototipo montado", 18), ("Informe de ensayos", 40), ("Expediente técnico", 70), ("Primera serie", 120)]:
            fecha = HOY + timedelta(days=desfase + A.randint(-15, 25))
            t["entregas"].append({"Producto": cod, "Entrega": hito, "Fecha": fecha, "Responsable": A.choice(ROLES), "Estado": ("Entregado" if A.random() < 0.82 else "Retrasado") if fecha < HOY else "Pendiente"})
    return t


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    datos = generar()
    guardar(datos, Path(sys.argv[1]))
    for nombre, filas in datos.items():
        print(f"{nombre}: {len(filas)} filas")
    print("total:", sum(map(len, datos.values())))
