Public Class Form2
    Dim A As New Random()
    Dim B As String
    Dim Max As Integer = 100
    Dim Min As Integer = 1

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "第" + Str(Form1.time) + "次猜測"
        B = A.Next(1, 100)
        Label1.Text = Str(Min) + "到" + Str(Max) + "請猜一數"
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox1.Text.Length = 0 Then
            MsgBox("無輸入資料")
        End If
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If TextBox1.Text = "" Or TextBox1.Text.Length = 0 Then
                MsgBox("無輸入資料")
            Else
                If Int(TextBox1.Text) = Int(B) Then
                    MsgBox("答對,你在第" + Str(Form1.time) + "次猜對!")
                    Me.Close()
                    Form1.time = 1
                Else
                    If Int(TextBox1.Text) > Max Or Int(TextBox1.Text) < Min Then
                        MsgBox("超出範圍")
                    ElseIf Int(TextBox1.Text) > B Then
                        MsgBox("太大了!")
                        Max = TextBox1.Text
                        Label1.Text = Str(Min) + "到" + Str(Max) + "請猜一數"
                    ElseIf Int(TextBox1.Text) < B Then
                        MsgBox("太小了!")
                        Min = TextBox1.Text
                        Label1.Text = Str(Min) + "到" + Str(Max) + "請猜一數"
                    End If
                End If
            End If
            Form1.time += 1
            Me.Text = "第" + Str(Form1.time) + "次猜測"
        Catch ex As Exception
            MsgBox("只能輸入數字!")
        End Try
    End Sub
End Class