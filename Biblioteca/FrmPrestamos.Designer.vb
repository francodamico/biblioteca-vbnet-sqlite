<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPrestamos
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.grpNuevo = New System.Windows.Forms.GroupBox()
        Me.lblAyudaLector = New System.Windows.Forms.Label()
        Me.lblFechaHoy = New System.Windows.Forms.Label()
        Me.btnPrestar = New System.Windows.Forms.Button()
        Me.txtLector = New System.Windows.Forms.TextBox()
        Me.lblLector = New System.Windows.Forms.Label()
        Me.cboLibros = New System.Windows.Forms.ComboBox()
        Me.lblLibro = New System.Windows.Forms.Label()
        Me.grpFiltro = New System.Windows.Forms.GroupBox()
        Me.rbPendientes = New System.Windows.Forms.RadioButton()
        Me.rbTodos = New System.Windows.Forms.RadioButton()
        Me.lblSeleccion = New System.Windows.Forms.Label()
        Me.btnDevolver = New System.Windows.Forms.Button()
        Me.dgvPrestamos = New System.Windows.Forms.DataGridView()
        Me.btnCerrar = New System.Windows.Forms.Button()
        Me.grpNuevo.SuspendLayout()
        Me.grpFiltro.SuspendLayout()
        CType(Me.dgvPrestamos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpNuevo
        '
        Me.grpNuevo.Controls.Add(Me.lblAyudaLector)
        Me.grpNuevo.Controls.Add(Me.lblFechaHoy)
        Me.grpNuevo.Controls.Add(Me.btnPrestar)
        Me.grpNuevo.Controls.Add(Me.txtLector)
        Me.grpNuevo.Controls.Add(Me.lblLector)
        Me.grpNuevo.Controls.Add(Me.cboLibros)
        Me.grpNuevo.Controls.Add(Me.lblLibro)
        Me.grpNuevo.Location = New System.Drawing.Point(12, 12)
        Me.grpNuevo.Name = "grpNuevo"
        Me.grpNuevo.Size = New System.Drawing.Size(796, 110)
        Me.grpNuevo.TabIndex = 0
        Me.grpNuevo.TabStop = False
        Me.grpNuevo.Text = "Nuevo préstamo"
        '
        'lblAyudaLector
        '
        Me.lblAyudaLector.AutoSize = True
        Me.lblAyudaLector.ForeColor = System.Drawing.Color.DimGray
        Me.lblAyudaLector.Location = New System.Drawing.Point(127, 86)
        Me.lblAyudaLector.Name = "lblAyudaLector"
        Me.lblAyudaLector.Size = New System.Drawing.Size(200, 13)
        Me.lblAyudaLector.TabIndex = 6
        Me.lblAyudaLector.Text = "Ingrese nombre y apellido de quien lo retira."
        '
        'lblFechaHoy
        '
        Me.lblFechaHoy.AutoSize = True
        Me.lblFechaHoy.Location = New System.Drawing.Point(590, 64)
        Me.lblFechaHoy.Name = "lblFechaHoy"
        Me.lblFechaHoy.Size = New System.Drawing.Size(40, 13)
        Me.lblFechaHoy.TabIndex = 5
        Me.lblFechaHoy.Text = "Fecha:"
        '
        'btnPrestar
        '
        Me.btnPrestar.Location = New System.Drawing.Point(590, 24)
        Me.btnPrestar.Name = "btnPrestar"
        Me.btnPrestar.Size = New System.Drawing.Size(190, 30)
        Me.btnPrestar.TabIndex = 4
        Me.btnPrestar.Text = "Registrar préstamo"
        Me.btnPrestar.UseVisualStyleBackColor = True
        '
        'txtLector
        '
        Me.txtLector.Location = New System.Drawing.Point(130, 61)
        Me.txtLector.MaxLength = 150
        Me.txtLector.Name = "txtLector"
        Me.txtLector.Size = New System.Drawing.Size(440, 20)
        Me.txtLector.TabIndex = 3
        '
        'lblLector
        '
        Me.lblLector.AutoSize = True
        Me.lblLector.Location = New System.Drawing.Point(16, 64)
        Me.lblLector.Name = "lblLector"
        Me.lblLector.Size = New System.Drawing.Size(97, 13)
        Me.lblLector.TabIndex = 2
        Me.lblLector.Text = "Nombre del lector:"
        '
        'cboLibros
        '
        Me.cboLibros.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLibros.FormattingEnabled = True
        Me.cboLibros.Location = New System.Drawing.Point(130, 27)
        Me.cboLibros.Name = "cboLibros"
        Me.cboLibros.Size = New System.Drawing.Size(440, 21)
        Me.cboLibros.TabIndex = 1
        '
        'lblLibro
        '
        Me.lblLibro.AutoSize = True
        Me.lblLibro.Location = New System.Drawing.Point(16, 30)
        Me.lblLibro.Name = "lblLibro"
        Me.lblLibro.Size = New System.Drawing.Size(86, 13)
        Me.lblLibro.TabIndex = 0
        Me.lblLibro.Text = "Libro disponible:"
        '
        'grpFiltro
        '
        Me.grpFiltro.Controls.Add(Me.rbPendientes)
        Me.grpFiltro.Controls.Add(Me.rbTodos)
        Me.grpFiltro.Location = New System.Drawing.Point(12, 128)
        Me.grpFiltro.Name = "grpFiltro"
        Me.grpFiltro.Size = New System.Drawing.Size(320, 50)
        Me.grpFiltro.TabIndex = 1
        Me.grpFiltro.TabStop = False
        Me.grpFiltro.Text = "Mostrar"
        '
        'rbPendientes
        '
        Me.rbPendientes.AutoSize = True
        Me.rbPendientes.Location = New System.Drawing.Point(170, 21)
        Me.rbPendientes.Name = "rbPendientes"
        Me.rbPendientes.Size = New System.Drawing.Size(102, 17)
        Me.rbPendientes.TabIndex = 1
        Me.rbPendientes.Text = "Solo pendientes"
        Me.rbPendientes.UseVisualStyleBackColor = True
        '
        'rbTodos
        '
        Me.rbTodos.AutoSize = True
        Me.rbTodos.Checked = True
        Me.rbTodos.Location = New System.Drawing.Point(16, 21)
        Me.rbTodos.Name = "rbTodos"
        Me.rbTodos.Size = New System.Drawing.Size(118, 17)
        Me.rbTodos.TabIndex = 0
        Me.rbTodos.TabStop = True
        Me.rbTodos.Text = "Todos los préstamos"
        Me.rbTodos.UseVisualStyleBackColor = True
        '
        'lblSeleccion
        '
        Me.lblSeleccion.AutoSize = True
        Me.lblSeleccion.ForeColor = System.Drawing.Color.DimGray
        Me.lblSeleccion.Location = New System.Drawing.Point(345, 150)
        Me.lblSeleccion.Name = "lblSeleccion"
        Me.lblSeleccion.Size = New System.Drawing.Size(160, 13)
        Me.lblSeleccion.TabIndex = 2
        Me.lblSeleccion.Text = "Ningún préstamo seleccionado."
        '
        'btnDevolver
        '
        Me.btnDevolver.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDevolver.Location = New System.Drawing.Point(608, 138)
        Me.btnDevolver.Name = "btnDevolver"
        Me.btnDevolver.Size = New System.Drawing.Size(200, 34)
        Me.btnDevolver.TabIndex = 3
        Me.btnDevolver.Text = "Registrar devolución"
        Me.btnDevolver.UseVisualStyleBackColor = True
        '
        'dgvPrestamos
        '
        Me.dgvPrestamos.AllowUserToAddRows = False
        Me.dgvPrestamos.AllowUserToDeleteRows = False
        Me.dgvPrestamos.AllowUserToResizeRows = False
        Me.dgvPrestamos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPrestamos.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvPrestamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPrestamos.Location = New System.Drawing.Point(12, 188)
        Me.dgvPrestamos.MultiSelect = False
        Me.dgvPrestamos.Name = "dgvPrestamos"
        Me.dgvPrestamos.ReadOnly = True
        Me.dgvPrestamos.RowHeadersVisible = False
        Me.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPrestamos.Size = New System.Drawing.Size(796, 322)
        Me.dgvPrestamos.TabIndex = 4
        '
        'btnCerrar
        '
        Me.btnCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCerrar.Location = New System.Drawing.Point(708, 520)
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Size = New System.Drawing.Size(100, 28)
        Me.btnCerrar.TabIndex = 5
        Me.btnCerrar.Text = "Cerrar"
        Me.btnCerrar.UseVisualStyleBackColor = True
        '
        'FrmPrestamos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(820, 560)
        Me.Controls.Add(Me.btnCerrar)
        Me.Controls.Add(Me.dgvPrestamos)
        Me.Controls.Add(Me.btnDevolver)
        Me.Controls.Add(Me.lblSeleccion)
        Me.Controls.Add(Me.grpFiltro)
        Me.Controls.Add(Me.grpNuevo)
        Me.MinimumSize = New System.Drawing.Size(836, 599)
        Me.Name = "FrmPrestamos"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Préstamos y devoluciones"
        Me.grpNuevo.ResumeLayout(False)
        Me.grpNuevo.PerformLayout()
        Me.grpFiltro.ResumeLayout(False)
        Me.grpFiltro.PerformLayout()
        CType(Me.dgvPrestamos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents grpNuevo As GroupBox
    Friend WithEvents lblAyudaLector As Label
    Friend WithEvents lblFechaHoy As Label
    Friend WithEvents btnPrestar As Button
    Friend WithEvents txtLector As TextBox
    Friend WithEvents lblLector As Label
    Friend WithEvents cboLibros As ComboBox
    Friend WithEvents lblLibro As Label
    Friend WithEvents grpFiltro As GroupBox
    Friend WithEvents rbPendientes As RadioButton
    Friend WithEvents rbTodos As RadioButton
    Friend WithEvents lblSeleccion As Label
    Friend WithEvents btnDevolver As Button
    Friend WithEvents dgvPrestamos As DataGridView
    Friend WithEvents btnCerrar As Button
End Class
