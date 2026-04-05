Public Class New_User

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim connect As New ConnectToDB
        Dim errorMsg As String = ""
        Dim flag As Boolean = True

        If String.IsNullOrWhiteSpace(txtFirst.Text.ToString) Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Enter the First name"
        End If

        If String.IsNullOrWhiteSpace(txtLast.Text.ToString) Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Enter the Last name"
        End If

        If String.IsNullOrWhiteSpace(txtEmail.Text.ToString) Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Enter the Email id"
        ElseIf txtEmail.Text.Contains("@") = False Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Enter a valid email address"
        End If

        If String.IsNullOrWhiteSpace(txtPasswd.Text.ToString) Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Enter the Password"
        ElseIf String.Compare(txtPasswd.Text.ToString, txtCPasswd.Text.ToString) <> 0 Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Password and confirm password should be same"
        End If

        If String.IsNullOrWhiteSpace(txtSId.Text.ToString) Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Enter your User ID"
        End If

        If String.IsNullOrWhiteSpace(cbRole.Text) Then
            flag = False
            errorMsg = errorMsg & vbNewLine & "Select the account type"
        End If

        If cbRole.Text = "Member" Then
            If String.IsNullOrWhiteSpace(cbPlan.Text.ToString) Then
                flag = False
                errorMsg = errorMsg & vbNewLine & "Select the plan"
            End If
        End If

        If flag Then
            connect.Connect()

            Dim query As String = "select count(*) as c from users where s_id='" & txtSId.Text.ToString & "' and password='" & txtPasswd.Text.ToString & "';"
            Dim result As System.Data.SQLite.SQLiteDataReader

            result = connect.ExecuteQuery(query)
            result.Read()
            Dim c As Integer = result("c")
            If c <> 1 Then
                Dim temp As String = ""
                Dim count As Integer = 0

                If cbRole.Text = "Staff" Then
                    temp = "Staff"
                Else
                    temp = "Student"
                    count = cbPlan.SelectedIndex + 1
                End If

                query = "insert into users values ('" & txtSId.Text.ToString & "','" & txtPasswd.Text.ToString & "', '" & txtFirst.Text.ToString & "', '" & txtLast.Text.ToString & "', '" & txtEmail.Text.ToString & "', " & count & ",'" & temp & "');"
                Dim value As Integer = connect.ExecuteQuery(query)
                If value <> 1 Then
                    MessageBox.Show("Issues while inserting values into DB", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                connect.DisConnect()
                Me.Close()
                Login_Page.Show()
            Else
                MessageBox.Show("User already registered", "warning message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Login_Page.Show()
            End If
        Else
            MessageBox.Show(errorMsg, "warning message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        txtSId.Clear()
        txtPasswd.Clear()
        txtCPasswd.Clear()
        txtEmail.Clear()
        txtFirst.Clear()
        txtLast.Clear()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
        Login_Page.Show()
    End Sub

    Private Sub cbRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbRole.SelectedIndexChanged
        If cbRole.Text = "Staff" Then
            Label8.Hide()
            cbPlan.Hide()
        Else
            Label8.Show()
            cbPlan.Show()
        End If
    End Sub
End Class
