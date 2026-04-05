Public Class Book_Issued
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If Button1.Text.ToString = "Notify" Then
            Dim name As String = dgBooks.Rows(dgBooks.CurrentCell.RowIndex).Cells(1).Value
            Dim id As String = dgBooks.Rows(dgBooks.CurrentCell.RowIndex).Cells(0).Value.ToString()
            Dim bookId As Integer = dgBooks.Rows(dgBooks.CurrentCell.RowIndex).Cells(3).Value
            Dim book_name As String = dgBooks.Rows(dgBooks.CurrentCell.RowIndex).Cells(4).Value
            Dim connect As New ConnectToDB
            Dim count As Integer = 0
            Dim query As String = ""
            Dim result As System.Data.SQLite.SQLiteDataReader

            connect.Connect()
            query = "select notificartion from borrow where book_id=" & bookId & " and s_id='" & id & "'"
            result = connect.ExecuteQuery(query)
            result.Read()
            Dim notify As String = result("notificartion")
            notify = notify & vbNewLine & "**** Return the " & book_name & " book ASAP..!!"

            query = "update borrow set notificartion='" & notify & "' where book_id=" & bookId & " and s_id='" & id & "';"
            count = connect.ExecuteQuery(query)
            If count <> 1 Then
                MessageBox.Show("Issues while inserting values into DB", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Notification has been sent to " & name)
            End If
        Else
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
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class