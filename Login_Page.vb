Public Class Login_Page
    Private Sub Login_Page_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConnectToDB.InitializeDatabase()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        New_User.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim connect As New ConnectToDB
        Dim err As String = ""
        Dim flag As Boolean = True

        If String.IsNullOrWhiteSpace(txtSId.Text.ToString) Then
            flag = False
            err = "Enter your User ID"
        End If

        If String.IsNullOrWhiteSpace(txtPasswd.Text.ToString) Then
            flag = False
            err = err & vbNewLine & "Enter the Password"
        End If

        If flag Then
            connect.Connect()
            Dim query As String = "select count(*) as c,plan_id,first_name,Last_name,user_type from users where s_id='" & txtSId.Text.ToString & "' and password='" & txtPasswd.Text.ToString & "';"
            Dim result As System.Data.SQLite.SQLiteDataReader

            result = connect.ExecuteQuery(query)
            result.Read()
            Dim count As Integer = result("c")

            If count <> 1 Then
                MessageBox.Show("User ID or Password is incorrect", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtSId.Clear()
                txtPasswd.Clear()
            Else
                Me.Hide()
                If result("user_type").ToString() = "Student" Then
                    Home_Page.Show()
                    Home_Page.lbV.Text = result("plan_id")
                    Home_Page.lbName.Text = "Welcome " & result("first_name") & " " & result("last_name")
                Else
                    Staff_Home_Page.Show()
                End If
            End If
        Else
            MessageBox.Show(err, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPasswd.Clear()
            txtSId.Clear()
        End If
        connect.DisConnect()
    End Sub
End Class