# Biblioteca — Gestión de préstamos

**Trabajo práctico · Técnico Superior en Análisis de Sistemas (ISIV) · 2026**<br>
Autor: **Franco Damico**

Aplicación de escritorio en **Visual Basic .NET (Windows Forms)** conectada a una base de datos **SQLite** para administrar libros, préstamos y devoluciones, con historial y control de integridad de los datos.

📄 Estudio de caso en mi portafolio: [francodamico.github.io/es/formacion/trabajos/biblioteca](https://francodamico.github.io/es/formacion/trabajos/biblioteca/)

## Funcionalidades

**Libros**
- Alta, modificación y baja (con confirmación).
- Búsqueda por título o autor.
- Estado de cada libro calculado en la consulta: **Disponible** o **Prestado**.
- No permite eliminar un libro que tenga préstamos registrados.

**Préstamos y devoluciones**
- Registro de préstamo con la fecha del día.
- Vista de todos los préstamos o solo los pendientes (resaltados).
- Registro de devolución; un préstamo ya devuelto no se puede devolver otra vez.
- Los préstamos no se borran: quedan como historial.

## Modelo de datos

```sql
CREATE TABLE Libros (
    IdLibro INTEGER PRIMARY KEY AUTOINCREMENT,
    Titulo  TEXT NOT NULL CHECK (length(trim(Titulo)) > 0),
    Autor   TEXT NOT NULL CHECK (length(trim(Autor)) > 0)
);

CREATE TABLE Prestamos (
    IdPrestamo      INTEGER PRIMARY KEY AUTOINCREMENT,
    IdLibro         INTEGER NOT NULL,
    NombreLector    TEXT NOT NULL CHECK (length(trim(NombreLector)) > 0),
    FechaPrestamo   TEXT NOT NULL,
    FechaDevolucion TEXT DEFAULT NULL,
    FOREIGN KEY (IdLibro) REFERENCES Libros(IdLibro) ON DELETE RESTRICT,
    CHECK (FechaDevolucion IS NULL OR FechaDevolucion >= FechaPrestamo)
);
```

## Decisiones técnicas

- **Consultas parametrizadas** en todas las operaciones (evitan errores y la inyección SQL).
- **Módulos separados**: conexión (`ModConexion`), libros (`ModLibros`) y préstamos (`ModPrestamos`).
- **Reglas de negocio también en la base**: restricciones `CHECK` y clave foránea con `ON DELETE RESTRICT`.
- Las conexiones se abren y cierran en cada operación (`Using`).
- Mensajes claros ante errores de SQLite (base ocupada, bloqueada, de solo lectura, dañada o inexistente).

## Cómo ejecutarlo

Requiere Windows, Visual Studio (carga de trabajo **Desarrollo de escritorio de .NET**) y .NET Framework 4.8.

1. Crear la carpeta `C:\data` y copiar ahí `BaseDeDatos\biblioteca.db`.
2. Abrir `Biblioteca.sln` con Visual Studio. El paquete `System.Data.SQLite.Core` se restaura automáticamente (NuGet).
3. Ejecutar con **F5**.

## Estructura

| Ruta | Descripción |
| --- | --- |
| `Biblioteca/` | Proyecto con el código fuente |
| `BaseDeDatos/biblioteca.db` | Base de datos SQLite vacía, lista para usar |

## Tecnologías

Visual Basic .NET · Windows Forms · SQLite · SQL · .NET Framework 4.8 · Visual Studio

---

Más proyectos en mi portafolio: **[francodamico.github.io](https://francodamico.github.io)**
