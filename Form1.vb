Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "Menu Items"
        Label2.Text = "Payment Mode"

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim s As Integer = 0
        Dim s1 As String
        If CheckBox1.Checked Then
            s = s + 399
        End If
        If CheckBox2.Checked Then
            s = s + 175
        End If
        If CheckBox3.Checked Then
            s = s + 80
        End If
        If CheckBox4.Checked Then
            s = s + 30
        End If
        If RadioButton1.Checked Then
            s1 = " By Cash"
        End If
        If RadioButton2.Checked Then
            s1 = " By Credit"
        End If
        If s <> 0 Then
            TextBox1.Text = "Your bill is Rs" & s & s1
        Else
            MessageBox.Show("You haven't selected any items")
        End If
    End Sub
End Class
