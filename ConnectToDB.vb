Imports System.Data.SQLite
Imports System.IO

Public Class ConnectToDB

    Private Shared ReadOnly DbPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "library.db")
    Public Shared ReadOnly ConnectionString As String = "Data Source=" & DbPath & ";Version=3;"

    Dim sqliteConnection As New SQLiteConnection(ConnectionString)
    Dim sqliteCommand As SQLiteCommand
    Dim sqliteReader As SQLiteDataReader

    Public Shared Sub InitializeDatabase()
        Using conn As New SQLiteConnection(ConnectionString)
            conn.Open()

            ' Create tables
            Dim sql As String =
                "CREATE TABLE IF NOT EXISTS users (" &
                "    s_id TEXT PRIMARY KEY," &
                "    password TEXT," &
                "    first_name TEXT," &
                "    Last_name TEXT," &
                "    email_id TEXT," &
                "    plan_id INTEGER DEFAULT 0," &
                "    user_type TEXT" &
                ");" &
                "CREATE TABLE IF NOT EXISTS books (" &
                "    bookId INTEGER PRIMARY KEY AUTOINCREMENT," &
                "    book_name TEXT," &
                "    publisher TEXT," &
                "    copies INTEGER," &
                "    dept TEXT" &
                ");" &
                "CREATE TABLE IF NOT EXISTS borrow (" &
                "    s_id TEXT," &
                "    book_id INTEGER," &
                "    borrow_date TEXT," &
                "    return_date TEXT," &
                "    flag INTEGER DEFAULT 0," &
                "    notificartion TEXT DEFAULT ''" &
                ");" &
                "CREATE TABLE IF NOT EXISTS plan (" &
                "    plan_id INTEGER PRIMARY KEY," &
                "    count INTEGER" &
                ");" &
                "INSERT OR IGNORE INTO plan(plan_id, count) VALUES(1, 2);" &
                "INSERT OR IGNORE INTO plan(plan_id, count) VALUES(2, 5);" &
                "INSERT OR IGNORE INTO plan(plan_id, count) VALUES(3, 10);" &
                "INSERT OR IGNORE INTO plan(plan_id, count) VALUES(4, 1);"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.ExecuteNonQuery()
            End Using

            ' Seed books if table is empty
            Using checkCmd As New SQLiteCommand("SELECT COUNT(*) FROM books;", conn)
                Dim bookCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If bookCount = 0 Then
                    Dim seedSql As String =
                        "INSERT INTO books (book_name, publisher, copies, dept) VALUES" &
                        "('Clean Code', 'Prentice Hall', 5, 'Computer Science')," &
                        "('The Pragmatic Programmer', 'Addison-Wesley', 4, 'Computer Science')," &
                        "('Introduction to Algorithms', 'MIT Press', 6, 'Computer Science')," &
                        "('Design Patterns', 'Addison-Wesley', 3, 'Computer Science')," &
                        "('You Don''t Know JS', 'O''Reilly', 5, 'Computer Science')," &
                        "('Calculus: Early Transcendentals', 'Cengage', 8, 'Mathematics')," &
                        "('Linear Algebra and Its Applications', 'Pearson', 6, 'Mathematics')," &
                        "('Discrete Mathematics', 'McGraw-Hill', 7, 'Mathematics')," &
                        "('Probability and Statistics', 'Pearson', 5, 'Mathematics')," &
                        "('A Brief History of Time', 'Bantam Books', 4, 'Physics')," &
                        "('University Physics', 'Pearson', 6, 'Physics')," &
                        "('Quantum Mechanics', 'Cambridge', 3, 'Physics')," &
                        "('Organic Chemistry', 'Wiley', 5, 'Chemistry')," &
                        "('General Chemistry', 'Cengage', 7, 'Chemistry')," &
                        "('Biochemistry', 'W.H. Freeman', 4, 'Chemistry')," &
                        "('Campbell Biology', 'Pearson', 6, 'Biology')," &
                        "('Molecular Biology of the Cell', 'Garland', 3, 'Biology')," &
                        "('The Great Gatsby', 'Scribner', 8, 'Literature')," &
                        "('To Kill a Mockingbird', 'Harper Collins', 7, 'Literature')," &
                        "('1984', 'Secker & Warburg', 6, 'Literature');"
                    Using seedCmd As New SQLiteCommand(seedSql, conn)
                        seedCmd.ExecuteNonQuery()
                    End Using
                End If
            End Using
        End Using
    End Sub

    Public Sub Connect()
        Try
            If sqliteConnection.State = System.Data.ConnectionState.Closed Then
                sqliteConnection.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("DB Connection failed: " & ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function ExecuteQuery(query As String) As Object
        If String.IsNullOrWhiteSpace(query) Then Return 0
        sqliteCommand = New SQLiteCommand(query, sqliteConnection)
        Try
            Dim lq As String = query.ToLower().Trim()
            If lq.StartsWith("select") Then
                sqliteReader = sqliteCommand.ExecuteReader()
                Return sqliteReader
            Else
                Dim value As Integer = sqliteCommand.ExecuteNonQuery()
                Return value
            End If
        Catch ex As Exception
            MessageBox.Show("Query error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    Public Sub DisConnect()
        Try
            If sqliteConnection.State = System.Data.ConnectionState.Open Then
                sqliteConnection.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("DB failed to close: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
