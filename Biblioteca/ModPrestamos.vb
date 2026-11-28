' Consultas y operaciones sobre la tabla Prestamos.
' Los préstamos no se eliminan: quedan guardados como historial.
Module ModPrestamos

    ' Libros que no tienen un préstamo pendiente, para cargar el ComboBox.
    ' Se muestra el código porque cada registro es un ejemplar físico.
    Public Function ObtenerLibrosDisponibles() As DataTable
        Dim sql As String =
            "SELECT l.IdLibro, " &
            "       l.Titulo || ' - ' || l.Autor || ' (código ' || l.IdLibro || ')' AS Descripcion " &
            "FROM Libros l " &
            "WHERE NOT EXISTS (SELECT 1 FROM Prestamos p " &
            "                  WHERE p.IdLibro = l.IdLibro AND p.FechaDevolucion IS NULL) " &
            "ORDER BY l.Titulo, l.Autor, l.IdLibro"
        Return EjecutarConsulta(sql)
    End Function

    ' Listado de préstamos. Primero los pendientes y después los más recientes.
    ' Las fechas se muestran como dd/mm/aaaa.
    Public Function ObtenerPrestamos(soloPendientes As Boolean) As DataTable
        Dim sql As String =
            "SELECT p.IdPrestamo, l.Titulo, p.NombreLector, " &
            "       strftime('%d/%m/%Y', p.FechaPrestamo) AS FechaPrestamo, " &
            "       COALESCE(strftime('%d/%m/%Y', p.FechaDevolucion), '') AS FechaDevolucion, " &
            "       CASE WHEN p.FechaDevolucion IS NULL THEN 'Pendiente' ELSE 'Devuelto' END AS Estado " &
            "FROM Prestamos p " &
            "INNER JOIN Libros l ON l.IdLibro = p.IdLibro " &
            "WHERE @soloPendientes = 0 OR p.FechaDevolucion IS NULL " &
            "ORDER BY p.FechaDevolucion IS NOT NULL, p.IdPrestamo DESC"

        Dim valorFiltro As Integer = If(soloPendientes, 1, 0)
        Return EjecutarConsulta(sql, Parametro("@soloPendientes", valorFiltro))
    End Function

    Public Function LibroTienePrestamoPendiente(idLibro As Integer) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM Prestamos WHERE IdLibro = @idLibro AND FechaDevolucion IS NULL"
        Return Convert.ToInt32(EjecutarEscalar(sql, Parametro("@idLibro", idLibro))) > 0
    End Function

    ' Registra el préstamo con la fecha actual. La devolución queda en NULL.
    Public Sub RegistrarPrestamo(idLibro As Integer, nombreLector As String)
        Dim sql As String =
            "INSERT INTO Prestamos (IdLibro, NombreLector, FechaPrestamo, FechaDevolucion) " &
            "VALUES (@idLibro, @nombreLector, @fechaPrestamo, NULL)"
        EjecutarComando(sql, Parametro("@idLibro", idLibro),
                        Parametro("@nombreLector", nombreLector),
                        Parametro("@fechaPrestamo", FechaActual()))
    End Sub

    ' Indica si el préstamo ya tiene fecha de devolución.
    Public Function PrestamoYaDevuelto(idPrestamo As Integer) As Boolean
        Dim sql As String = "SELECT FechaDevolucion FROM Prestamos WHERE IdPrestamo = @idPrestamo"
        Dim resultado As Object = EjecutarEscalar(sql, Parametro("@idPrestamo", idPrestamo))

        If resultado Is Nothing Then
            Throw New InvalidOperationException("El préstamo seleccionado no existe en la base de datos.")
        End If

        Return Not IsDBNull(resultado)
    End Function

    ' Registra la devolución con la fecha actual. La condición
    ' "FechaDevolucion IS NULL" evita devolver dos veces el mismo préstamo.
    ' Devuelve la cantidad de filas actualizadas (0 si ya estaba devuelto).
    Public Function RegistrarDevolucion(idPrestamo As Integer) As Integer
        Dim sql As String =
            "UPDATE Prestamos SET FechaDevolucion = @fechaDevolucion " &
            "WHERE IdPrestamo = @idPrestamo AND FechaDevolucion IS NULL"
        Return EjecutarComando(sql, Parametro("@fechaDevolucion", FechaActual()),
                               Parametro("@idPrestamo", idPrestamo))
    End Function

End Module
