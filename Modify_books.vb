Public Class Modify_books
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim connect As New ConnectToDB
        Dim count As Integer = 0
        Dim query As String = ""
        Dim flag As Boolean = True
        Dim err As String = ""

        If String.IsNullOrWhiteSpace(txtBookName.Text) Then
            flag = False
            err &= vbNewLine & "Enter the book name"
        End If

        If String.IsNullOrWhiteSpace(txtDept.Text) Then
            flag = False
            err &= vbNewLine & "Enter the Department"
        End If

        If String.IsNullOrWhiteSpace(txtPublisher.Text) Then
            flag = False
            err &= vbNewLine & "Enter the Publisher"
        End If

        Dim copies As Integer = 0
        If String.IsNullOrWhiteSpace(txtCopies.Text) Then
            flag = False
            err &= vbNewLine & "Enter the number of copies available"
        ElseIf Not Integer.TryParse(txtCopies.Text.Trim(), copies) Then
            flag = False
            err &= vbNewLine & "Copies must be a whole number"
        End If

        If flag Then
            connect.Connect()
            Dim action As String = btnSubmit.Text.ToLower().Trim()

            If action = "submit" Then
                query = "INSERT INTO books (book_name, publisher, copies, dept) VALUES ('" &
                        txtBookName.Text.Trim() & "','" &
                        txtPublisher.Text.Trim() & "'," &
                        copies & ",'" &
                        txtDept.Text.Trim() & "')"
            ElseIf action = "update" Then
                query = "UPDATE books SET book_name='" & txtBookName.Text.Trim() &
                        "', publisher='" & txtPublisher.Text.Trim() &
                        "', copies=" & copies &
                        ", dept='" & txtDept.Text.Trim() &
                        "' WHERE bookId=" & txtBookId.Text.Trim() & ";"
            Else
                MessageBox.Show("Unknown action. Please reopen this form.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                connect.DisConnect()
                Exit Sub
            End If

            count = connect.ExecuteQuery(query)
            If count <> 1 Then
                MessageBox.Show("Failed to save book details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show(txtBookName.Text & " saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connect.DisConnect()
                Me.Close()
                Staff_Home_Page.RefreshData()
            End If
        Else
            MessageBox.Show(err.TrimStart(vbNewLine), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
End Class
