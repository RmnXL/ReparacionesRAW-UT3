# Reparaciones RAW — UT3 (avance 1)

Aplicación de consola en C# para gestionar pedidos de reparación de móviles.
Ampliación de la aplicación de la UT2 con métodos estáticos.

## Cómo ejecutar

Requisitos: .NET SDK 8 (o superior).

```bash
dotnet run
```

O compilar y ejecutar:

```bash
dotnet build
dotnet run --project ReparacionesRAW-UT3.csproj
```

## Menú (avance 1)

1. Nueva operación
2. Resumen de la sesión
0. Salir

## Estructura

- `Program.cs`: código fuente completo (métodos estáticos).
- `ReparacionesRAW-UT3.csproj`: proyecto de .NET 8.
- `.gitignore`: excluye `bin/` y `obj/`.

## Avance 1 — Modularización

Se extrae cada tarea a un método estático (`LeerOpcion`,
`LeerTextoObligatorio`, `ElegirReparacion`, `ElegirModalidad`,
`GestionarComplementos`, `CalcularTotal`, `ValidarPago`,
`PrepararJustificante`, `MostrarResumen`...), se usan arrays paralelos
para los catálogos, `List<int>` para los complementos seleccionados y
`ArrayList` para guardar la ficha de cada operación confirmada.
