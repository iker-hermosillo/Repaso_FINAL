Public Class Form1
    ' aparecer texto al presionar botón y cambiar color de fuente y fondo
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Label1.Text = "Click en el botón"
        Label1.ForeColor = Color.Red
        Label1.BackColor = Color.Purple
    End Sub
    ' al picar el label aparece el texto
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Label1.Text = "Click en el label"
        Label1.ForeColor = Color.Green
        Label1.BackColor = Color.Red
    End Sub
    ' desaparecer y mostrar elementos
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Label1.Visible = True Then
            Label1.Visible = False
            Button1.Visible = False
        ElseIf Label1.Visible = False Then
            Label1.Visible = True
            Button1.Visible = True
        End If
    End Sub
End Class
