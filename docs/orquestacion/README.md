# Cómo se orquesta este equipo

Orquestar es decidir qué se hace, en qué orden y quién lo hace. Escribir un coordinador es pasar a un fichero las decisiones que una persona toma de cabeza.

| Documento | Qué contesta |
|---|---|
| Este | Cuándo reparte un coordinador y cuándo trabaja un solo agente |
| `rutas.md` | Por dónde va cada cambio, qué puertas cruza y quién las abre |
| `encargos.md` | Qué tiene que llevar un encargo para que se entienda solo |
| `../ARQUITECTURA-AGENTES.md` | Cómo está montado el equipo y el ciclo completo, paso a paso |
| `../skills-orquestacion.md` | En qué orden van las habilidades y qué deja cada una |
| `../equipo.md` | Quién es quién y qué puede tocar cada uno |
| `../decisiones/` | Qué se decidió, con sus alternativas |
| `../hoja-de-consumo.md` | Cuánto costó cada tarea y si sirvió |

## El equipo, de un vistazo

```mermaid
flowchart TD
    P([Persona]) -->|petición| C[coordinador]
    C --> A[analista]
    C --> Q[arquitecto]
    C --> S[especificador]
    C --> L[planificador]
    C --> D[desarrollador]
    C --> V[verificador]
    C --> M[documentador]
    Q -. consulta .-> R1[revisor-electronico]
    Q -. consulta .-> R2[revisor-mecanico]
    Q -. consulta .-> R3[revisor-calidad]
    C -->|para en cada puerta| P
```

## Dos formas de orquestar

| | Repartir siempre | Trabajar y delegar con motivo |
|---|---|---|
| Agente | `coordinador` | `encargado` |
| Quién trabaja | Los especialistas | Él mismo, salvo que haya un motivo |
| Lo que da | Cada paso tiene su agente y su resultado | Menos gasto y menos espera |
| Lo que cuesta | Cada agente vuelve a leer lo que necesita | Queda menos rastro |
| Para qué | Decisiones por tomar o trabajo que habrá que enseñar | El día a día |

Se empieza por el encargado. Se pasa al coordinador cuando el cambio tiene una señal dura, que están en `rutas.md`.

## ¿Agente o habilidad?

| Lo que necesita el trabajo | Qué le toca |
|---|---|
| Solo un procedimiento distinto | Una habilidad |
| Otras herramientas, por ejemplo no poder editar | Un agente |
| Otro modelo | Un agente |
| No ver lo que han hecho los demás | Un agente |

## Lo que protege de verdad

Una frase en el coordinador orienta. Lo que pone el límite son las herramientas de cada agente: si un revisor solo puede leer, da igual quién lo llame, porque no va a cambiar nada.
