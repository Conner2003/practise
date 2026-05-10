Public Class Form1
    Public time As Integer = 1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form2.Show()
        Form2.BringToFront()
    End Sub
End Class
