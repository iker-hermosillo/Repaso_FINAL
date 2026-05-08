Public Class Form1
    'boton acción
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num = num1.Text
        ' VAL toma el valor numerico de lo que esté escrito en la text box
        Dim entero = Val(num)
        Dim operacion = entero * 2
        Label2.Text = operacion.ToString()
    End Sub
    ' si la DIM esta dentro de un boton solo aplica para ese
    Private Sub btnSuma_Click(sender As Object, e As EventArgs) Handles btnSuma.Click
        'para suma se crean las variables y establecen igualdads
        Dim numero1 = Val(num1.Text)
        Dim numero2 = Val(num2.Text)
        Dim resultado = numero1 + numero2
        Label2.Text = resultado
    End Sub

    Private Sub btnResta_Click(sender As Object, e As EventArgs) Handles btnResta.Click
        ' otra forma de hacer la operación
        Label2.Text = Val(num1.Text) - Val(num2.Text)
    End Sub

    Private Sub btnMultiplicacion_Click(sender As Object, e As EventArgs) Handles btnMultiplicacion.Click
        'multiplicación
        Label2.Text = Val(num1.Text) * Val(num2.Text)
    End Sub

    Private Sub btnDivision_Click(sender As Object, e As EventArgs) Handles btnDivision.Click
        'división
        If Val(num2.Text) = 0 Then
            Label2.Text = "Error"
        Else
            Label2.Text = Val(num1.Text) / Val(num2.Text)
        End If
    End Sub
End Class
