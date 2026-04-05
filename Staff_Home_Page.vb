Public Class Staff_Home_Page

    Public Sub RefreshData()
        cbBooks.Items.Clear()
        cbDept.Items.Clear()
        Dim connect As New ConnectToDB
        connect.Connect()

        Dim result As System.Data.SQLite.SQLiteDataReader
        result = connect.ExecuteQuery("SELECT book_name FROM books")
        While result.Read
            cbBooks.Items.Add(result("book_name"))
        End While

        result = connect.ExecuteQuery("SELECT dept FROM books GROUP BY dept")
        While result.Read
            cbDept.Items.Add(result("dept"))
        End While

        connect.DisConnect()
    End Sub

    Private Sub Staff_Home_Page_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshData()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
        Login_Page.Show()
        Login_Page.txtSId.Clear()
        Login_Page.txtPasswd.Clear()
    End Sub

    Private Sub btnBooks_Click(sender As Object, e As EventArgs) Handles btnBooks.Click
        Book_Report.dgBooks.Rows.Clear()
        Dim connect As New ConnectToDB
        Dim result As System.Data.SQLite.SQLiteDataReader
        Dim i As Integer = 0

        connect.Connect()
        result = connect.ExecuteQuery("SELECT * FROM books;")
        While result.Read
            Book_Report.dgBooks.Rows.Add("", "", "", "", "")
            Book_Report.dgBooks.Rows(i).Cells(0).Value = result("bookId")
            Book_Report.dgBooks.Rows(i).Cells(1).Value = result("book_name")
            Book_Report.dgBooks.Rows(i).Cells(2).Value = result("publisher")
            Book_Report.dgBooks.Rows(i).Cells(3).Value = result("copies")
            Book_Report.dgBooks.Rows(i).Cells(4).Value = result("dept")
            i += 1
        End While
        connect.DisConnect()
        Book_Report.Show()
    End Sub

    Private Sub btnBookDept_Click(sender As Object, e As EventArgs) Handles btnBookDept.Click
        If cbDept.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a department first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Book_Report.dgBooks.Rows.Clear()
        Dim connect As New ConnectToDB
        Dim result As System.Data.SQLite.SQLiteDataReader
        Dim i As Integer = 0

        connect.Connect()
        result = connect.ExecuteQuery("SELECT * FROM books WHERE dept='" & cbDept.SelectedItem.ToString() & "'")
        While result.Read
            Book_Report.dgBooks.Rows.Add("", "", "", "", "")
            Book_Report.dgBooks.Rows(i).Cells(0).Value = result("bookId")
            Book_Report.dgBooks.Rows(i).Cells(1).Value = result("book_name")
            Book_Report.dgBooks.Rows(i).Cells(2).Value = result("publisher")
            Book_Report.dgBooks.Rows(i).Cells(3).Value = result("copies")
            Book_Report.dgBooks.Rows(i).Cells(4).Value = result("dept")
            i += 1
        End While
        connect.DisConnect()
        Book_Report.Show()
    End Sub

    Private Sub btnBookIss_Click(sender As Object, e As EventArgs) Handles btnBookIss.Click
        Book_Issued.dgBooks.Rows.Clear()
        Book_Issued.Button1.Text = "Print / Notify"
        Dim connect As New ConnectToDB
        Dim result As System.Data.SQLite.SQLiteDataReader
        Dim i As Integer = 0
        Dim query As String =
            "SELECT borrow.return_date, users.s_id, users.first_name, users.email_id, " &
            "books.bookId, books.book_name, books.publisher " &
            "FROM borrow " &
            "LEFT JOIN books ON books.bookId = borrow.book_id " &
            "LEFT JOIN users ON users.s_id = borrow.s_id " &
            "WHERE borrow.flag=0;"

        connect.Connect()
        result = connect.ExecuteQuery(query)
        While result.Read
            Book_Issued.dgBooks.Rows.Add("", "", "", "", "", "", "")
            Book_Issued.dgBooks.Rows(i).Cells(0).Value = result("s_id").ToString()
            Book_Issued.dgBooks.Rows(i).Cells(1).Value = result("first_name")
            Book_Issued.dgBooks.Rows(i).Cells(2).Value = result("email_id")
            Book_Issued.dgBooks.Rows(i).Cells(3).Value = result("bookId")
            Book_Issued.dgBooks.Rows(i).Cells(4).Value = result("book_name")
            Book_Issued.dgBooks.Rows(i).Cells(5).Value = result("publisher")
            Book_Issued.dgBooks.Rows(i).Cells(6).Value = result("return_date")
            i += 1
        End While
        connect.DisConnect()
        Book_Issued.Show()
    End Sub

    Private Sub btnNotify_Click(sender As Object, e As EventArgs) Handles btnNotify.Click
        Book_Issued.Button1.Text = "Notify"
        btnBookIss_Click(sender, e)
    End Sub

    Private Sub btnAddBook_Click(sender As Object, e As EventArgs) Handles btnAddBook.Click
        Modify_books.txtBookId.Text = "(auto)"
        Modify_books.txtBookName.Text = ""
        Modify_books.txtPublisher.Text = ""
        Modify_books.txtCopies.Text = ""
        Modify_books.txtDept.Text = ""
        Modify_books.btnSubmit.Text = "Submit"
        Modify_books.Show()
    End Sub

    Private Sub btnUpdateBook_Click(sender As Object, e As EventArgs) Handles btnUpdateBook.Click
        If cbBooks.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a book to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim connect As New ConnectToDB
        Dim result As System.Data.SQLite.SQLiteDataReader

        connect.Connect()
        result = connect.ExecuteQuery("SELECT * FROM books WHERE book_name='" & cbBooks.SelectedItem.ToString() & "'")
        If result.Read() Then
            Modify_books.txtBookId.Text = result("bookId").ToString()
            Modify_books.txtBookName.Text = result("book_name").ToString()
            Modify_books.txtPublisher.Text = result("publisher").ToString()
            Modify_books.txtCopies.Text = result("copies").ToString()
            Modify_books.txtDept.Text = result("dept").ToString()
            connect.DisConnect()
            Modify_books.btnSubmit.Text = "Update"
            Modify_books.Show()
        Else
            connect.DisConnect()
            MessageBox.Show("Book not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
End Class
