<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login_Page
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSId = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPasswd = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' --- Header Panel ---
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(440, 90)
        Me.Panel1.TabIndex = 0

        Me.Label4.AutoSize = False
        Me.Label4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Name = "Label4"
        Me.Label4.Text = "Library Management System"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label4.TabIndex = 0

        ' --- Card Panel ---
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.txtSId)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.txtPasswd)
        Me.Panel2.Controls.Add(Me.Button1)
        Me.Panel2.Controls.Add(Me.Button2)
        Me.Panel2.Location = New System.Drawing.Point(40, 115)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(360, 330)
        Me.Panel2.TabIndex = 1

        Me.Label5.AutoSize = False
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 15, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label5.Location = New System.Drawing.Point(20, 18)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(315, 30)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Sign In"

        Me.Label3.AutoSize = False
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(120, 130, 140)
        Me.Label3.Location = New System.Drawing.Point(20, 50)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(315, 18)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Enter your credentials to continue"

        Me.Label1.AutoSize = False
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label1.Location = New System.Drawing.Point(20, 90)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(315, 18)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "User ID"

        Me.txtSId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSId.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtSId.Location = New System.Drawing.Point(20, 111)
        Me.txtSId.Name = "txtSId"
        Me.txtSId.Size = New System.Drawing.Size(315, 28)
        Me.txtSId.TabIndex = 3

        Me.Label2.AutoSize = False
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label2.Location = New System.Drawing.Point(20, 155)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(315, 18)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Password"

        Me.txtPasswd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPasswd.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtPasswd.Location = New System.Drawing.Point(20, 176)
        Me.txtPasswd.Name = "txtPasswd"
        Me.txtPasswd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPasswd.Size = New System.Drawing.Size(315, 28)
        Me.txtPasswd.TabIndex = 5

        Me.Button1.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(20, 225)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(315, 40)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "Sign In"
        Me.Button1.UseVisualStyleBackColor = False

        Me.Button2.BackColor = System.Drawing.Color.FromArgb(236, 240, 241)
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Button2.Location = New System.Drawing.Point(20, 278)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(315, 36)
        Me.Button2.TabIndex = 7
        Me.Button2.Text = "Create New Account"
        Me.Button2.UseVisualStyleBackColor = False

        Me.PictureBox1.Image = Nothing
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1, 1)
        Me.PictureBox1.TabIndex = 99
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False

        ' --- Form ---
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(236, 240, 241)
        Me.ClientSize = New System.Drawing.Size(440, 490)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Login_Page"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Library Management System"

        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtSId As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPasswd As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
End Class
