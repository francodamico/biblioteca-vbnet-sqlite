' Formulario de libros: alta, listado con estado, búsqueda,
' modificación y baja de libros.
Public Class FrmLibros

    ' Datos del libro elegido en la grilla (0 = ninguno seleccionado).
    Private idLibroSeleccionado As Integer = 0
    Private tituloSeleccionado As String = ""

    Private Sub FrmLibros_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarLibros()
    End Sub

    Private Sub FrmLibros_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' Al mostrarse, la grilla marca la primera fila; se quita para que
        ' el usuario elija el libro de forma explícita.
        QuitarSeleccionGrilla()
        txtTitulo.Focus()
    End Sub

    ' ---------------- Listado ----------------

    ' Recarga la grilla respetando el texto de búsqueda actual.
    Private Sub CargarLibros()
        Try
            dgvLibros.DataSource = ObtenerLibros(txtBuscar.Text)
            ConfigurarGrilla()
            QuitarSeleccionGrilla()
        Catch ex As Exception
            MostrarError("No se pudo cargar el listado de libros.", ex)
        End Try
    End Sub

    Private Sub ConfigurarGrilla()
        If dgvLibros.Columns.Count = 0 Then Return

        With dgvLibros.Columns("IdLibro")
            .HeaderText = "Código"
            .Width = 70
        End With
        With dgvLibros.Columns("Titulo")
            .HeaderText = "Título"
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With
        With dgvLibros.Columns("Autor")
            .HeaderText = "Autor"
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With
        With dgvLibros.Columns("Estado")
            .HeaderText = "Estado"
            .Width = 100
        End With
    End Sub

    Private Sub QuitarSeleccionGrilla()
        dgvLibros.ClearSelection()
        dgvLibros.CurrentCell = Nothing
    End Sub

    ' Los libros prestados se muestran en rojo.
    Private Sub dgvLibros_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvLibros.CellFormatting
        If e.RowIndex < 0 OrElse dgvLibros.Columns(e.ColumnIndex).Name <> "Estado" Then Return
        If Convert.ToString(e.Value) = "Prestado" Then
            e.CellStyle.ForeColor = Color.DarkRed
            e.CellStyle.SelectionForeColor = Color.MistyRose
        Else
            e.CellStyle.ForeColor = Color.DarkGreen
        End If
    End Sub

    ' ---------------- Selección ----------------

    Private Sub dgvLibros_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLibros.CellClick
        If e.RowIndex < 0 Then Return
        MostrarLibroSeleccionado(dgvLibros.Rows(e.RowIndex))
    End Sub

    ' Permite elegir también con las flechas del teclado.
    Private Sub dgvLibros_SelectionChanged(sender As Object, e As EventArgs) Handles dgvLibros.SelectionChanged
        If Not dgvLibros.Focused OrElse dgvLibros.SelectedRows.Count = 0 Then Return
        MostrarLibroSeleccionado(dgvLibros.SelectedRows(0))
    End Sub

    Private Sub MostrarLibroSeleccionado(fila As DataGridViewRow)
        idLibroSeleccionado = Convert.ToInt32(fila.Cells("IdLibro").Value)
        tituloSeleccionado = Convert.ToString(fila.Cells("Titulo").Value)
        txtTitulo.Text = tituloSeleccionado
        txtAutor.Text = Convert.ToString(fila.Cells("Autor").Value)
        lblSeleccion.Text = "Libro seleccionado: código " & idLibroSeleccionado.ToString() &
                            " (" & Convert.ToString(fila.Cells("Estado").Value) & ")"
    End Sub

    Private Sub LimpiarCampos()
        idLibroSeleccionado = 0
        tituloSeleccionado = ""
        txtTitulo.Clear()
        txtAutor.Clear()
        lblSeleccion.Text = "Ningún libro seleccionado."
        QuitarSeleccionGrilla()
        txtTitulo.Focus()
    End Sub

    Private Function HayLibroSeleccionado(accion As String) As Boolean
        If idLibroSeleccionado = 0 Then
            MessageBox.Show("Primero seleccione un libro de la lista para " & accion & ".",
                            "Libros", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End If
        Return True
    End Function

    ' Valida que título y autor no estén vacíos ni tengan solo espacios.
    Private Function DatosValidos() As Boolean
        If LimpiarTexto(txtTitulo.Text) = "" Then
            MessageBox.Show("Ingrese el título del libro.", "Dato obligatorio",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTitulo.Focus()
            Return False
        End If

        If LimpiarTexto(txtAutor.Text) = "" Then
            MessageBox.Show("Ingrese el autor del libro.", "Dato obligatorio",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAutor.Focus()
            Return False
        End If

        Return True
    End Function

    ' ---------------- Operaciones ----------------

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If Not DatosValidos() Then Return

        Try
            AgregarLibro(LimpiarTexto(txtTitulo.Text), LimpiarTexto(txtAutor.Text))
            MessageBox.Show("Libro registrado correctamente.", "Libros",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarCampos()
            CargarLibros()
        Catch ex As Exception
            MostrarError("No se pudo registrar el libro.", ex)
        End Try
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If Not HayLibroSeleccionado("modificarlo") Then Return
        If Not DatosValidos() Then Return

        Try
            Dim filas As Integer = ModificarLibro(idLibroSeleccionado, LimpiarTexto(txtTitulo.Text), LimpiarTexto(txtAutor.Text))
            If filas = 0 Then
                MessageBox.Show("El libro seleccionado ya no existe en la base de datos.", "Libros",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                MessageBox.Show("Libro modificado correctamente.", "Libros",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            LimpiarCampos()
            CargarLibros()
        Catch ex As Exception
            MostrarError("No se pudo modificar el libro.", ex)
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If Not HayLibroSeleccionado("eliminarlo") Then Return

        Try
            ' Un libro con préstamos (aunque estén devueltos) no se borra,
            ' porque los préstamos se conservan como historial.
            If ContarPrestamosDelLibro(idLibroSeleccionado) > 0 Then
                MessageBox.Show("No se puede eliminar el libro """ & tituloSeleccionado & """ porque tiene préstamos registrados." &
                                vbCrLf & "Los préstamos se conservan como historial.",
                                "Libros", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim respuesta As DialogResult =
                MessageBox.Show("¿Está seguro de que desea eliminar el libro """ & tituloSeleccionado & """?",
                                "Confirmar eliminación", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            If respuesta <> DialogResult.Yes Then Return

            If EliminarLibro(idLibroSeleccionado) = 0 Then
                MessageBox.Show("El libro seleccionado ya no existe en la base de datos.", "Libros",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                MessageBox.Show("Libro eliminado correctamente.", "Libros",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            LimpiarCampos()
            CargarLibros()
        Catch ex As Exception
            MostrarError("No se pudo eliminar el libro.", ex)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
    End Sub

    ' ---------------- Búsqueda ----------------

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        LimpiarCampos()
        CargarLibros()
        If dgvLibros.Rows.Count = 0 Then
            MessageBox.Show("No se encontraron libros con ese título o autor.", "Buscar",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Enter en el cuadro de búsqueda equivale a presionar Buscar.
    Private Sub txtBuscar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscar.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnBuscar.PerformClick()
        End If
    End Sub

    Private Sub btnVerTodos_Click(sender As Object, e As EventArgs) Handles btnVerTodos.Click
        txtBuscar.Clear()
        LimpiarCampos()
        CargarLibros()
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

End Class
