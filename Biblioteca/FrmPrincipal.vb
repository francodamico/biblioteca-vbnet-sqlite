' Menú principal: da acceso a los dos formularios de la aplicación.
Public Class FrmPrincipal

    Private Sub btnLibros_Click(sender As Object, e As EventArgs) Handles btnLibros.Click
        Using frm As New FrmLibros()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnPrestamos_Click(sender As Object, e As EventArgs) Handles btnPrestamos.Click
        Using frm As New FrmPrestamos()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

End Class
