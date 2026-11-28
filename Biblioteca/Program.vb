' Punto de entrada de la aplicación.
' Antes de abrir el menú se verifica que la base exista y se pueda abrir.
Module Program

    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        If Not ExisteBase() Then
            MessageBox.Show("No se encontró la base de datos en " & RUTA_BASE & "." & vbCrLf & vbCrLf &
                            "Cree la carpeta C:\data y copie en ella el archivo biblioteca.db " &
                            "que viene en la entrega (carpeta BaseDeDatos).",
                            "Biblioteca", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            ProbarConexion()
        Catch ex As Exception
            MostrarError("No se pudo conectar con la base de datos.", ex)
            Return
        End Try

        Application.Run(New FrmPrincipal())
    End Sub

End Module
