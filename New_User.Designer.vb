<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class New_User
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.cbRole = New System.Windows.Forms.ComboBox()
        Me.txtSId = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPasswd = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtCPasswd = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtFirst = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtLast = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.cbPlan = New System.Windows.Forms.ComboBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' --- Header ---
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.pnlHeader.Controls.Add(Me.lblHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(560, 80)
        Me.pnlHeader.TabIndex = 0

        Me.lblHeader.AutoSize = False
        Me.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHeader.Font = New System.Drawing.Font("Segoe UI", 15, System.Drawing.FontStyle.Bold)
        Me.lblHeader.ForeColor = System.Drawing.Color.White
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Text = "Create Account"
        Me.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblHeader.TabIndex = 0

        ' --- Left Panel: Account Details ---
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.lblRole)
        Me.Panel1.Controls.Add(Me.cbRole)
        Me.Panel1.Controls.Add(Me.txtSId)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtPasswd)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtCPasswd)
        Me.Panel1.Location = New System.Drawing.Point(20, 100)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(250, 310)
        Me.Panel1.TabIndex = 1

        Me.Label1.AutoSize = False
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label1.Location = New System.Drawing.Point(15, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(215, 22)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Account Details"

        Me.Label7.AutoSize = False
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label7.Location = New System.Drawing.Point(15, 52)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(215, 18)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "User ID"

        Me.txtSId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSId.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtSId.Location = New System.Drawing.Point(15, 73)
        Me.txtSId.Name = "txtSId"
        Me.txtSId.Size = New System.Drawing.Size(215, 28)
        Me.txtSId.TabIndex = 2

        Me.Label2.AutoSize = False
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label2.Location = New System.Drawing.Point(15, 118)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(215, 18)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Password"

        Me.txtPasswd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPasswd.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtPasswd.Location = New System.Drawing.Point(15, 139)
        Me.txtPasswd.Name = "txtPasswd"
        Me.txtPasswd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPasswd.Size = New System.Drawing.Size(215, 28)
        Me.txtPasswd.TabIndex = 4

        Me.Label3.AutoSize = False
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label3.Location = New System.Drawing.Point(15, 184)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(215, 18)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Confirm Password"

        Me.txtCPasswd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCPasswd.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtCPasswd.Location = New System.Drawing.Point(15, 205)
        Me.txtCPasswd.Name = "txtCPasswd"
        Me.txtCPasswd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtCPasswd.Size = New System.Drawing.Size(215, 28)
        Me.txtCPasswd.TabIndex = 6

        Me.lblRole.AutoSize = False
        Me.lblRole.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.lblRole.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.lblRole.Location = New System.Drawing.Point(15, 248)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(215, 18)
        Me.lblRole.TabIndex = 7
        Me.lblRole.Text = "Account Type"

        Me.cbRole.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.cbRole.FormattingEnabled = True
        Me.cbRole.Items.AddRange(New Object() {"Member", "Staff"})
        Me.cbRole.Location = New System.Drawing.Point(15, 268)
        Me.cbRole.Name = "cbRole"
        Me.cbRole.Size = New System.Drawing.Size(215, 23)
        Me.cbRole.TabIndex = 8

        ' --- Right Panel: Personal Details ---
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtFirst)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.txtLast)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtEmail)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.cbPlan)
        Me.Panel2.Location = New System.Drawing.Point(290, 100)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(250, 300)
        Me.Panel2.TabIndex = 2

        Me.Label9.AutoSize = False
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label9.Location = New System.Drawing.Point(15, 15)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(215, 22)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Personal Details"

        Me.Label4.AutoSize = False
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label4.Location = New System.Drawing.Point(15, 52)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(215, 18)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "First Name"

        Me.txtFirst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFirst.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtFirst.Location = New System.Drawing.Point(15, 73)
        Me.txtFirst.Name = "txtFirst"
        Me.txtFirst.Size = New System.Drawing.Size(215, 28)
        Me.txtFirst.TabIndex = 2

        Me.Label5.AutoSize = False
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label5.Location = New System.Drawing.Point(15, 118)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(215, 18)
        Me.Label5.TabIndex = 3
        Me.Label5.Text = "Last Name"

        Me.txtLast.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLast.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtLast.Location = New System.Drawing.Point(15, 139)
        Me.txtLast.Name = "txtLast"
        Me.txtLast.Size = New System.Drawing.Size(215, 28)
        Me.txtLast.TabIndex = 4

        Me.Label6.AutoSize = False
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label6.Location = New System.Drawing.Point(15, 184)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(215, 18)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Email Address"

        Me.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.txtEmail.Location = New System.Drawing.Point(15, 205)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(215, 28)
        Me.txtEmail.TabIndex = 6

        Me.Label8.AutoSize = False
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label8.Location = New System.Drawing.Point(15, 249)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(215, 18)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "Membership Plan"

        Me.cbPlan.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.cbPlan.FormattingEnabled = True
        Me.cbPlan.Items.AddRange(New Object() {"Silver", "Gold", "Platinum", "Normal"})
        Me.cbPlan.Location = New System.Drawing.Point(15, 270)
        Me.cbPlan.Name = "cbPlan"
        Me.cbPlan.Size = New System.Drawing.Size(215, 23)
        Me.cbPlan.TabIndex = 8

        ' --- Buttons ---
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(39, 174, 96)
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(390, 420)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(150, 38)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "Submit"
        Me.Button1.UseVisualStyleBackColor = False

        Me.Button2.BackColor = System.Drawing.Color.FromArgb(236, 240, 241)
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Button2.Location = New System.Drawing.Point(220, 420)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(150, 38)
        Me.Button2.TabIndex = 10
        Me.Button2.Text = "Clear"
        Me.Button2.UseVisualStyleBackColor = False

        Me.btnClose.BackColor = System.Drawing.Color.FromArgb(192, 57, 43)
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(50, 420)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(150, 38)
        Me.btnClose.TabIndex = 11
        Me.btnClose.Text = "Cancel"
        Me.btnClose.UseVisualStyleBackColor = False

        ' PictureBox hidden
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
        Me.ClientSize = New System.Drawing.Size(560, 480)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "New_User"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create Account — Library Management"

        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents txtLast As TextBox
    Friend WithEvents txtPasswd As TextBox
    Friend WithEvents txtCPasswd As TextBox
    Friend WithEvents txtFirst As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSId As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents cbPlan As ComboBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents cbRole As ComboBox
End Class
