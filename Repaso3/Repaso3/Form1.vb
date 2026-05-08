Public Class Form1
    'variable fuera porque es general
    Dim contador = 0

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' contador += 1
        contador = contador + 1
        cuenta.Text = contador
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'boton de reset
        contador = 0
        cuenta.Text = contador
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        contador = contador + 2
        cuenta.Text = contador
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        contador = contador + 3
        cuenta.Text = contador
    End Sub
End Class
