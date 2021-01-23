Public Class FirstWindow
    Private Sub FirstWindow_Load(ByVal sender_dat As Object, ByVal e As System.EventArgs) Handles Me.Load
        Version.Text = Main.Information(0)
        Copyright.Text = Main.Information(1)
    End Sub
End Class
