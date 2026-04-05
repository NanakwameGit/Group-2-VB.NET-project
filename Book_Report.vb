Public Class Book_Report
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim pd As New System.Drawing.Printing.PrintDocument()
        pd.DefaultPageSettings.Landscape = True
        AddHandler pd.PrintPage, Sub(s As Object, ev As System.Drawing.Printing.PrintPageEventArgs)
            Dim bmp As New System.Drawing.Bitmap(Me.Width, Me.Height)
            Me.DrawToBitmap(bmp, New System.Drawing.Rectangle(0, 0, Me.Width, Me.Height))
            ev.Graphics.DrawImage(bmp, 0, 0)
            bmp.Dispose()
        End Sub
        Dim dlg As New PrintDialog()
        dlg.Document = pd
        If dlg.ShowDialog() = DialogResult.OK Then
            pd.Print()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Staff_Home_Page.Close()
        Staff_Home_Page.Show()
    End Sub
End Class