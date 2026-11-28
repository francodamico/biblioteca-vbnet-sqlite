' Formulario de préstamos y devoluciones: registra préstamos de libros
' disponibles, lista los préstamos (todos o solo pendientes) y registra
' la devolución de un préstamo pendiente.
Public Class FrmPrestamos

    ' Datos del préstamo elegido en la grilla (0 = ninguno seleccionado).
    Private idPrestamoSeleccionado As Integer = 0
    Private descripcionSeleccionada As String = ""

    ' Evita recargar mientras se arma el formulario (los RadioButton
    ' disparan CheckedChanged al inicializarse).
    Private formularioCargado As Boolean = False

    Private Sub FrmPrestamos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblFechaHoy.Text = "Fecha del préstamo: " & Date.Today.ToString("dd/MM/yyyy")
        CargarLibrosDisponibles()
        CargarPrestamos()
        formularioCargado = True
    End Sub

    Private Sub FrmPrestamos_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        QuitarSeleccionGrilla()
        cboLibros.Focus()
    End Sub

    ' ---------------- Carga de datos ----------------

    ' Llena el ComboBox solo con libros que no tienen préstamo pendiente.
    Private Sub CargarLibrosDisponibles()
        Try
            Dim tabla As DataTable = ObtenerLibrosDisponibles()
            cboLibros.DataSource = Nothing
            cboLibros.DisplayMember = "Descripcion"
            cboLibros.ValueMember = "IdLibro"
            cboLibros.DataSource = tabla
            cboLibros.SelectedIndex = -1

            btnPrestar.Enabled = tabla.Rows.Count > 0
            If tabla.Rows.Count = 0 Then
                lblAyudaLector.Text = "No hay libros disponibles para prestar."
            Else
                lblAyudaLector.Text = "Ingrese nombre y apellido de quien lo retira."
            End If
        Catch ex As Exception
            MostrarError("No se pudo cargar la lista de libros disponibles.", ex)
        End Try
    End Sub

    ' Recarga la grilla según el filtro elegido (todos o pendientes).
    Private Sub CargarPrestamos()
        Try
            dgvPrestamos.DataSource = ObtenerPrestamos(rbPendientes.Checked)
            ConfigurarGrilla()
        Catch ex As Exception
            MostrarError("No se pudo cargar el listado de préstamos.", ex)
        End Try
        LimpiarSeleccion()
    End Sub

    Private Sub ConfigurarGrilla()
        If dgvPrestamos.Columns.Count = 0 Then Return

        With dgvPrestamos.Columns("IdPrestamo")
            .HeaderText = "N°"
            .Width = 50
        End With
        With dgvPrestamos.Columns("Titulo")
            .HeaderText = "Libro"
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With
        With dgvPrestamos.Columns("NombreLector")
            .HeaderText = "Lector"
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With
        With dgvPrestamos.Columns("FechaPrestamo")
            .HeaderText = "Fecha préstamo"
            .Width = 100
        End With
        With dgvPrestamos.Columns("FechaDevolucion")
            .HeaderText = "Fecha devolución"
            .Width = 105
        End With
        With dgvPrestamos.Columns("Estado")
            .HeaderText = "Estado"
            .Width = 80
        End With
    End Sub

    Private Sub QuitarSeleccionGrilla()
        dgvPrestamos.ClearSelection()
        dgvPrestamos.CurrentCell = Nothing
    End Sub

    ' Los préstamos pendientes se resaltan en amarillo.
    Private Sub dgvPrestamos_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPrestamos.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim estado As String = Convert.ToString(dgvPrestamos.Rows(e.RowIndex).Cells("Estado").Value)
        If estado = "Pendiente" Then
            e.CellStyle.BackColor = Color.LightYellow
            If dgvPrestamos.Columns(e.ColumnIndex).Name = "Estado" Then
                e.CellStyle.ForeColor = Color.DarkRed
            End If
        End If
    End Sub

    ' ---------------- Selección ----------------

    Private Sub dgvPrestamos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPrestamos.CellClick
        If e.RowIndex < 0 Then Return
        MostrarPrestamoSeleccionado(dgvPrestamos.Rows(e.RowIndex))
    End Sub

    Private Sub dgvPrestamos_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPrestamos.SelectionChanged
        If Not dgvPrestamos.Focused OrElse dgvPrestamos.SelectedRows.Count = 0 Then Return
        MostrarPrestamoSeleccionado(dgvPrestamos.SelectedRows(0))
    End Sub

    Private Sub MostrarPrestamoSeleccionado(fila As DataGridViewRow)
        idPrestamoSeleccionado = Convert.ToInt32(fila.Cells("IdPrestamo").Value)
        descripcionSeleccionada = """" & Convert.ToString(fila.Cells("Titulo").Value) & """ prestado a " &
                                  Convert.ToString(fila.Cells("NombreLector").Value)
        lblSeleccion.Text = "Préstamo N° " & idPrestamoSeleccionado.ToString() & " (" &
                            Convert.ToString(fila.Cells("Estado").Value) & ")"
    End Sub

    Private Sub LimpiarSeleccion()
        idPrestamoSeleccionado = 0
        descripcionSeleccionada = ""
        lblSeleccion.Text = "Ningún préstamo seleccionado."
        QuitarSeleccionGrilla()
    End Sub

    ' ---------------- Préstamo ----------------

    Private Sub btnPrestar_Click(sender As Object, e As EventArgs) Handles btnPrestar.Click
        If cboLibros.SelectedIndex = -1 OrElse cboLibros.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un libro disponible.", "Dato obligatorio",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboLibros.Focus()
            Return
        End If

        Dim lector As String = LimpiarTexto(txtLector.Text)
        If lector = "" Then
            MessageBox.Show("Ingrese el nombre completo de la persona que retira el libro.", "Dato obligatorio",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLector.Focus()
            Return
        End If

        ' Nombre completo: al menos nombre y apellido.
        If Not lector.Contains(" ") Then
            MessageBox.Show("Ingrese nombre y apellido del lector.", "Dato incompleto",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLector.Focus()
            Return
        End If

        Dim idLibro As Integer = Convert.ToInt32(cboLibros.SelectedValue)

        Try
            ' Se vuelve a comprobar en la base por si el libro se prestó
            ' después de cargar la lista.
            If LibroTienePrestamoPendiente(idLibro) Then
                MessageBox.Show("El libro seleccionado ya tiene un préstamo pendiente de devolución.", "Préstamos",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                CargarLibrosDisponibles()
                CargarPrestamos()
                Return
            End If

            RegistrarPrestamo(idLibro, lector)
            MessageBox.Show("Préstamo registrado correctamente.", "Préstamos",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLector.Clear()
            CargarLibrosDisponibles()
            CargarPrestamos()
            cboLibros.Focus()
        Catch ex As Exception
            MostrarError("No se pudo registrar el préstamo.", ex)
            CargarLibrosDisponibles()
            CargarPrestamos()
        End Try
    End Sub

    ' ---------------- Devolución ----------------

    Private Sub btnDevolver_Click(sender As Object, e As EventArgs) Handles btnDevolver.Click
        If idPrestamoSeleccionado = 0 Then
            MessageBox.Show("Primero seleccione un préstamo pendiente de la lista.", "Devolución",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            If PrestamoYaDevuelto(idPrestamoSeleccionado) Then
                MessageBox.Show("Este préstamo ya fue devuelto. No se puede registrar la devolución nuevamente.",
                                "Devolución", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim respuesta As DialogResult =
                MessageBox.Show("¿Registrar la devolución de " & descripcionSeleccionada & "?",
                                "Confirmar devolución", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If respuesta <> DialogResult.Yes Then Return

            If RegistrarDevolucion(idPrestamoSeleccionado) = 0 Then
                MessageBox.Show("Este préstamo ya fue devuelto. No se puede registrar la devolución nuevamente.",
                                "Devolución", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                MessageBox.Show("Devolución registrada correctamente.", "Devolución",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            CargarLibrosDisponibles()
            CargarPrestamos()
        Catch ex As Exception
            MostrarError("No se pudo registrar la devolución.", ex)
            CargarPrestamos()
        End Try
    End Sub

    ' ---------------- Filtro y cierre ----------------

    Private Sub rbFiltro_CheckedChanged(sender As Object, e As EventArgs) Handles rbTodos.CheckedChanged, rbPendientes.CheckedChanged
        If Not formularioCargado Then Return
        If DirectCast(sender, RadioButton).Checked Then
            CargarPrestamos()
        End If
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

End Class
