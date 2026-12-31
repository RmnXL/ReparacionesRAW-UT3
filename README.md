# Reparaciones RAW — UT3

Aplicación de consola en C# para gestionar pedidos de reparación de móviles.
Es la ampliación de la aplicación de la UT2 (`Reparaciones RAW`) con métodos
estáticos y estructuras de datos trabajadas en clase en la UT3: arrays,
`List<T>`, `ArrayList`, `Dictionary<int, string>` y una matriz `int[,]`.

## Cómo ejecutar

Requisitos: tener instalado el **.NET SDK 8** (o superior).

Desde la carpeta del proyecto:

```bash
dotnet run
```

También puedes compilar y ejecutar el programa ya generado:

```bash
dotnet build -c Release
dotnet bin/Release/net8.0/ReparacionesRAW-UT3.dll
```

En Visual Studio Code, abre la carpeta completa del proyecto y pulsa
**F5** (o ejecuta `dotnet run` desde el terminal integrado).

## Menú principal

| Opción | Acción |
|---|---|
| 1. Nueva operación | Registra un pedido: cliente, reparación, modalidad, complementos, cálculo, cobro y justificante. |
| 2. Resumen de la sesión | Muestra operaciones confirmadas, recaudación, importe medio y pedido más caro con su cliente. |
| 3. Historial | Lista las operaciones de más antigua a más nueva y permite recuperar el justificante por número. |
| 4. Informe de actividad | Recuento por reparación (categoría) y modalidad, con totales por fila, por columna y de la sesión. |
| 0. Salir | Muestra el número de operaciones y la recaudación final acumulada. |

## Reglas del negocio

- Reparaciones: **Cambiar pantalla 60,00 €**, **Cambiar batería 40,00 €**,
  **Limpieza y revisión general 25,00 €**.
- Modalidades: **normal (0,00 €)** y **urgente en el día (+15,00 €)**.
  La modalidad urgente pide y valida un teléfono de contacto obligatorio.
- Complementos (se pueden añadir y quitar, sin duplicados):
  **Protector de pantalla 8,00 €**, **Copia de seguridad 10,00 €**,
  **Funda 12,00 €**.
- El total es: reparación + modalidad + complementos.
  Si el subtotal es **mayor o igual que 100,00 €**, se aplica un
  **10 % de descuento**.
- El pago se valida: si el importe entregado es insuficiente, se vuelve a
  pedir. Se muestra el cambio y todos los importes con dos decimales.
- Al confirmar se asigna el número de operación, se muestra el justificante,
  se guarda en el historial y su texto queda en un diccionario por número.
  En el resumen, en caso de empate a pedido más caro se conserva el primero.

## Estructura del proyecto

| Archivo | Descripción |
|---|---|
| `Program.cs` | Código fuente completo: `Main` solo prepara las estructuras y coordina el menú; el resto son métodos estáticos. |
| `ReparacionesRAW-UT3.csproj` | Archivo de proyecto de .NET 8 (aplicación de consola). |
| `.gitignore` | Excluye `bin/` y `obj/` para no subir los archivos generados al compilar. |
| `README.md` | Este archivo, con las instrucciones de ejecución. |

Estructuras utilizadas (una fila por estructura):

| Estructura | Datos que guarda | Método que la consulta o modifica |
|---|---|---|
| Arrays paralelos de reparaciones | Nombres y precios base de las 3 reparaciones | `ElegirReparacion`, `NuevaOperacion` |
| Arrays paralelos de complementos | Nombres y precios de los 3 complementos | `GestionarComplementos`, `CalcularTotalComplementos` |
| Arrays paralelos de modalidades | Nombres y precios (normal / urgente) | `ElegirModalidad`, `NuevaOperacion` |
| `List<int>` de selección | Índices de complementos elegidos en la operación en curso | `GestionarComplementos` (añadir/quitar) |
| `ArrayList` de historial (fichas) | Número, cliente, reparación, modalidad y total de cada operación confirmada | `RegistrarOperacion`, `MostrarResumen`, `MostrarHistorial`, `MostrarCierre` |
| `Dictionary<int, string>` | Texto del justificante de cada operación, con su número como clave | `RegistrarOperacion`, `MostrarHistorial` |
| Matriz `int[,]` de informe | Recuento confirmado por reparación × modalidad | `RegistrarOperacion`, `MostrarInforme` |

## Métodos principales

`Main` (bucle del menú), `LeerOpcion`, `LeerTextoObligatorio`,
`ElegirReparacion`, `ElegirModalidad`, `GestionarComplementos`,
`CalcularTotalComplementos`, `CalcularTotal`, `MostrarDesglose`,
`ValidarPago`, `PrepararJustificante`, `RegistrarOperacion`,
`NuevaOperacion`, `CalcularRecaudacion`, `MostrarResumen`,
`MostrarHistorial`, `MostrarInforme` y `MostrarCierre`.

## Avances en Git

El historial tiene dos commits principales en días distintos:

1. **Modularización**: se extrae cada tarea a métodos estáticos y se
   introducen arrays paralelos, `List<int>` y `ArrayList` (menú con nueva
   operación, resumen y cierre).
2. **Historial e informe**: se añade el diccionario de justificantes, la
   consulta por número en el historial y el informe de actividad con la
   matriz, completando el menú 0–4.

> Nota: los archivos `bin/` y `obj/` no se suben al repositorio gracias al
> `.gitignore`. Al clonar el proyecto basta con ejecutar `dotnet run`.
