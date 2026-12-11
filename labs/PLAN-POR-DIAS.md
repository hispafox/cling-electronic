# Los laboratorios, día a día

Doce laboratorios en tres días. En clase se hace lo principal de cada uno. Lo que pone «para después» está pensado para repetirlo con calma.

| Día | Horario | Laboratorios | Al acabar tienes |
|---|---|---|---|
| **Viernes 11** | 12:00 a 14:00 | 1, 2, 3, 4 y 5 | Los requisitos, la matriz, un equipo de revisores y las pantallas |
| **Lunes 14** | 15:00 a 17:30 | 6, 7 y 8 | Los issues y la aplicación funcionando |
| **Martes 15** | 15:00 a 17:30 | 9, 10, 11 y 12 | El Excel y el Word desde la aplicación, un cambio estudiado de principio a fin y la aplicación conectada a Claude |

```mermaid
flowchart LR
    subgraph V[Viernes · del documento al diseño]
        L1[1 Requisitos] --> L2[2 Matriz]
        L2 --> L5[5 Pantallas]
        L3[3 Normas y<br/>habilidad] --> L4[4 Equipo de<br/>revisores]
    end
    subgraph L[Lunes · la aplicación]
        L6[6 Issues] --> L7[7 Servidor] --> L8[8 Pantalla<br/>y ficha]
    end
    subgraph M[Martes · el equipo completo]
        L9[9 Dos tareas<br/>a la vez] --> L10[10 Probar<br/>al revisor]
        L11[11 Un cambio<br/>completo]
        L12[12 Hablar con<br/>la aplicación]
    end
    L4 --> L6
    L5 --> L6
    L8 --> L9
    L4 --> L11
    L9 --> L12
```

---

## Viernes 11 · Del documento al diseño

| Hora | Laboratorio | En clase | Para después | Cuenta |
|---|---|---|---|---|
| 12:05 | [1 · De dos documentos a los requisitos](lab-01-requisitos.md) | Tareas 1.1, 1.2, 2.1 y 2.2 | 2.3, 2.4 y el reto | Cualquiera |
| 12:25 | [2 · La matriz de trazabilidad](lab-02-matriz.md) | Tareas 1.1, 1.2 y 2.1 | 2.2, el ejercicio 3 y el reto | Cualquiera |
| 12:45 | Pausa | | | |
| 12:50 | [3 · Las normas y tu primera habilidad](lab-03-normas-y-habilidad.md) | Punto de partida y tareas 1.1, 1.3, 2.1 y 2.3 | 1.2, 2.2, 2.4, 2.5 y el reto | De pago |
| 13:10 | [4 · Un equipo de revisores](lab-04-equipo-de-revisores.md) | Tareas 1.1, 2.1 y 2.2 | 1.2, 2.3, el ejercicio 3 y el reto | De pago |
| 13:30 | [5 · Las pantallas, en Claude Design](lab-05-pantallas.md) | Tareas 1.1, 2.1 y 2.3 | 1.2, 2.2, el ejercicio 3 y el reto | Cualquiera |

**Conceptos del día:** proyecto, requisito comprobable, trazabilidad, Claude Code, git y commit, `CLAUDE.md`, habilidad, agente, orquestación, encargo, artefacto.

**Ten a mano:** el diseño base, el escandallo y, para el laboratorio 3, una carpeta en blanco con el material de partida.

**Antes del lunes:** piensa en un documento que repites cada mes. No lo traigas ni digas de qué proyecto es.

---

## Lunes 14 · La aplicación

| Hora | Laboratorio | En clase | Para después | Cuenta |
|---|---|---|---|---|
| 15:00 | [6 · De la especificación a los issues](lab-06-issues.md) | Tareas 1.2, 2.1, 2.2 y 3.2 | 1.1, 3.1, 3.3 y el reto | De pago, y GitHub |
| 15:15 | [7 · El servidor: reglas e importación](lab-07-servidor.md) | Tareas 1.1, 2.1, 3.1, 3.2 y 4.1 | 1.2, 2.2, 4.2 y el reto | De pago |
| 15:55 | [8 · La pantalla y la ficha](lab-08-pantalla-y-ficha.md), primera parte | Ejercicio 1 | | De pago |
| 16:30 | Pausa | | | |
| 16:40 | 8 · La pantalla y la ficha, segunda parte | Ejercicio 2 | El ejercicio 3 y el reto | De pago |
| 17:05 | La habilidad de tu documento | El reto del laboratorio 3, con el documento que has pensado | | Cualquiera |

**Conceptos del día:** especificación, GitHub, issue y criterio de aceptación, regla de negocio, rama, prueba automática, quien construye no verifica, API, los estados de una pantalla, ruta ligera.

**Ten a mano:** .NET 10 y Node instalados, y la carpeta del viernes.

**Antes del martes:** piensa qué cambio de tu trabajo pasaría por varias manos antes de aprobarse.

---

## Martes 15 · El equipo completo

| Hora | Laboratorio | En clase | Para después | Cuenta |
|---|---|---|---|---|
| 15:00 | [9 · Dos tareas a la vez](lab-09-dos-tareas-a-la-vez.md), primera parte | Ejercicios 1 y 2, y tarea 3.2 | 2.2, 3.1 y 3.3 | De pago |
| 15:40 | [10 · Poner a prueba al revisor](lab-10-probar-al-revisor.md) | Ejercicio 1 | El ejercicio 2 y el reto | De pago |
| 16:05 | Pausa | | | |
| 16:15 | 9 · Dos tareas a la vez, segunda parte | Ejercicio 4: el Word, con un botón | El reto | De pago |
| 16:35 | [11 · Un cambio, de principio a fin](lab-11-un-cambio-completo.md) | Ejercicio 2 | Los ejercicios 1 y 3 y el reto | De pago |
| 17:00 | [12 · Hablar con la aplicación](lab-12-hablar-con-la-aplicacion.md) | Tareas 1.2, 2.1 y 3.1 | 1.1, 1.3, 2.2, 3.2, 3.3 y el reto | De pago |
| 17:10 | Llevarlo a tu equipo | Qué habilidad, qué revisor y qué proyecto primero | | Cualquiera |

**Conceptos del día:** coordinador, puerta, copia de trabajo, *pull request*, lo que hace la IA y lo que hace el programa, fallo sembrado, evaluar a un agente, control de cambios, protocolo de ensayo, servidor MCP.

**Ten a mano:** la aplicación del lunes funcionando, con todas las pruebas en verde. Y el proyecto descargado, en la rama `paso-9-mcp`, para el laboratorio 12.

---

## Si tu cuenta es gratuita

Los laboratorios 1, 2 y 5 los haces enteros. En los demás sigues la demostración con la hoja delante y marcas las comprobaciones sobre lo que se ve en pantalla. Las peticiones están escritas completas para que los repitas cuando quieras.
