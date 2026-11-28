' Consultas y operaciones sobre la tabla Libros.
Module ModLibros

    ' Devuelve los libros con su estado (Disponible / Prestado).
    ' Si textoBuscado tiene contenido, filtra por título o autor.
    Public Function ObtenerLibros(textoBuscado As String) As DataTable
        Dim texto As String = LimpiarTexto(textoBuscado)

        ' Se escapan los comodines de LIKE para buscar el texto tal cual se escribió.
        Dim patron As String = "%" & texto.Replace("\", "\\").Replace("%", "\%").Replace("_", "\_") & "%"

        Dim sql As String =
            "SELECT l.IdLibro, l.Titulo, l.Autor, " &
            "       CASE WHEN EXISTS (SELECT 1 FROM Prestamos p " &
            "                         WHERE p.IdLibro = l.IdLibro AND p.FechaDevolucion IS NULL) " &
            "            THEN 'Prestado' ELSE 'Disponible' END AS Estado " &
            "FROM Libros l " &
            "WHERE @texto = '' " &
            "   OR l.Titulo LIKE @patron ESCAPE '\' " &
            "   OR l.Autor LIKE @patron ESCAPE '\' " &
            "ORDER BY l.Titulo, l.Autor, l.IdLibro"

        Return EjecutarConsulta(sql, Parametro("@texto", texto), Parametro("@patron", patron))
    End Function

    Public Sub AgregarLibro(titulo As String, autor As String)
        Dim sql As String = "INSERT INTO Libros (Titulo, Autor) VALUES (@titulo, @autor)"
        EjecutarComando(sql, Parametro("@titulo", titulo), Parametro("@autor", autor))
    End Sub

    ' Devuelve la cantidad de filas modificadas (0 si el libro ya no existe).
    Public Function ModificarLibro(idLibro As Integer, titulo As String, autor As String) As Integer
        Dim sql As String = "UPDATE Libros SET Titulo = @titulo, Autor = @autor WHERE IdLibro = @idLibro"
        Return EjecutarComando(sql, Parametro("@titulo", titulo), Parametro("@autor", autor),
                               Parametro("@idLibro", idLibro))
    End Function

    ' Cantidad de préstamos registrados del libro (pendientes y devueltos).
    Public Function ContarPrestamosDelLibro(idLibro As Integer) As Integer
        Dim sql As String = "SELECT COUNT(*) FROM Prestamos WHERE IdLibro = @idLibro"
        Return Convert.ToInt32(EjecutarEscalar(sql, Parametro("@idLibro", idLibro)))
    End Function

    ' Devuelve la cantidad de filas eliminadas (0 si el libro ya no existe).
    Public Function EliminarLibro(idLibro As Integer) As Integer
        Dim sql As String = "DELETE FROM Libros WHERE IdLibro = @idLibro"
        Return EjecutarComando(sql, Parametro("@idLibro", idLibro))
    End Function

End Module
