<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Staff_Home_Page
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnBooks = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbDept = New System.Windows.Forms.ComboBox()
        Me.btnBookDept = New System.Windows.Forms.Button()
        Me.btnBookIss = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnAddBook = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbBooks = New System.Windows.Forms.ComboBox()
        Me.btnUpdateBook = New System.Windows.Forms.Button()
        Me.btnNotify = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pnlHeader.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' --- Header ---
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Controls.Add(Me.btnLogout)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(520, 70)
        Me.pnlHeader.TabIndex = 0

        Me.lblTitle.AutoSize = False
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(15, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(320, 70)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Staff Dashboard"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft

        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(192, 57, 43)
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(405, 18)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(95, 34)
        Me.btnLogout.TabIndex = 1
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False

        ' --- Reports Panel ---
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.btnBooks)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.btnBookIss)
        Me.Panel1.Location = New System.Drawing.Point(20, 90)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(230, 290)
        Me.Panel1.TabIndex = 1

        Me.Label2.AutoSize = False
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label2.Location = New System.Drawing.Point(15, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(195, 24)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Reports"

        Me.btnBooks.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
        Me.btnBooks.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBooks.FlatAppearance.BorderSize = 0
        Me.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBooks.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnBooks.ForeColor = System.Drawing.Color.White
        Me.btnBooks.Location = New System.Drawing.Point(15, 45)
        Me.btnBooks.Name = "btnBooks"
        Me.btnBooks.Size = New System.Drawing.Size(195, 36)
        Me.btnBooks.TabIndex = 1
        Me.btnBooks.Text = "Books Report"
        Me.btnBooks.UseVisualStyleBackColor = False

        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.cbDept)
        Me.Panel2.Controls.Add(Me.btnBookDept)
        Me.Panel2.Location = New System.Drawing.Point(15, 95)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(195, 115)
        Me.Panel2.TabIndex = 2

        Me.Label1.AutoSize = False
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label1.Location = New System.Drawing.Point(8, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(175, 18)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Filter by Department"

        Me.cbDept.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.cbDept.FormattingEnabled = True
        Me.cbDept.Location = New System.Drawing.Point(8, 32)
        Me.cbDept.Name = "cbDept"
        Me.cbDept.Size = New System.Drawing.Size(175, 23)
        Me.cbDept.TabIndex = 1

        Me.btnBookDept.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
        Me.btnBookDept.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBookDept.FlatAppearance.BorderSize = 0
        Me.btnBookDept.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBookDept.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.btnBookDept.ForeColor = System.Drawing.Color.White
        Me.btnBookDept.Location = New System.Drawing.Point(8, 64)
        Me.btnBookDept.Name = "btnBookDept"
        Me.btnBookDept.Size = New System.Drawing.Size(175, 36)
        Me.btnBookDept.TabIndex = 2
        Me.btnBookDept.Text = "Report by Department"
        Me.btnBookDept.UseVisualStyleBackColor = False

        Me.btnBookIss.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
        Me.btnBookIss.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBookIss.FlatAppearance.BorderSize = 0
        Me.btnBookIss.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBookIss.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnBookIss.ForeColor = System.Drawing.Color.White
        Me.btnBookIss.Location = New System.Drawing.Point(15, 228)
        Me.btnBookIss.Name = "btnBookIss"
        Me.btnBookIss.Size = New System.Drawing.Size(195, 36)
        Me.btnBookIss.TabIndex = 3
        Me.btnBookIss.Text = "Issued Books"
        Me.btnBookIss.UseVisualStyleBackColor = False

        ' --- Staff Actions Panel ---
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.btnAddBook)
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Controls.Add(Me.btnNotify)
        Me.Panel3.Location = New System.Drawing.Point(270, 90)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(230, 290)
        Me.Panel3.TabIndex = 2

        Me.Label3.AutoSize = False
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label3.Location = New System.Drawing.Point(15, 12)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(195, 24)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Manage Books"

        Me.btnAddBook.BackColor = System.Drawing.Color.FromArgb(39, 174, 96)
        Me.btnAddBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddBook.FlatAppearance.BorderSize = 0
        Me.btnAddBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddBook.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnAddBook.ForeColor = System.Drawing.Color.White
        Me.btnAddBook.Location = New System.Drawing.Point(15, 45)
        Me.btnAddBook.Name = "btnAddBook"
        Me.btnAddBook.Size = New System.Drawing.Size(195, 36)
        Me.btnAddBook.TabIndex = 1
        Me.btnAddBook.Text = "Add New Book"
        Me.btnAddBook.UseVisualStyleBackColor = False

        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label4)
        Me.Panel4.Controls.Add(Me.cbBooks)
        Me.Panel4.Controls.Add(Me.btnUpdateBook)
        Me.Panel4.Location = New System.Drawing.Point(15, 95)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(195, 115)
        Me.Panel4.TabIndex = 2

        Me.Label4.AutoSize = False
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.Label4.Location = New System.Drawing.Point(8, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(175, 18)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Select Book"

        Me.cbBooks.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.cbBooks.FormattingEnabled = True
        Me.cbBooks.Location = New System.Drawing.Point(8, 32)
        Me.cbBooks.Name = "cbBooks"
        Me.cbBooks.Size = New System.Drawing.Size(175, 23)
        Me.cbBooks.TabIndex = 1

        Me.btnUpdateBook.BackColor = System.Drawing.Color.FromArgb(243, 156, 18)
        Me.btnUpdateBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdateBook.FlatAppearance.BorderSize = 0
        Me.btnUpdateBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdateBook.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.btnUpdateBook.ForeColor = System.Drawing.Color.White
        Me.btnUpdateBook.Location = New System.Drawing.Point(8, 64)
        Me.btnUpdateBook.Name = "btnUpdateBook"
        Me.btnUpdateBook.Size = New System.Drawing.Size(175, 36)
        Me.btnUpdateBook.TabIndex = 2
        Me.btnUpdateBook.Text = "Update Book"
        Me.btnUpdateBook.UseVisualStyleBackColor = False

        Me.btnNotify.BackColor = System.Drawing.Color.FromArgb(192, 57, 43)
        Me.btnNotify.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNotify.FlatAppearance.BorderSize = 0
        Me.btnNotify.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNotify.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnNotify.ForeColor = System.Drawing.Color.White
        Me.btnNotify.Location = New System.Drawing.Point(15, 228)
        Me.btnNotify.Name = "btnNotify"
        Me.btnNotify.Size = New System.Drawing.Size(195, 36)
        Me.btnNotify.TabIndex = 3
        Me.btnNotify.Text = "Notify Student"
        Me.btnNotify.UseVisualStyleBackColor = False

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
        Me.ClientSize = New System.Drawing.Size(520, 405)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Staff_Home_Page"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Staff Dashboard — Library Management"

        Me.pnlHeader.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnBooks As Button
    Friend WithEvents btnBookDept As Button
    Friend WithEvents cbDept As ComboBox
    Friend WithEvents btnBookIss As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents btnNotify As Button
    Friend WithEvents btnAddBook As Button
    Friend WithEvents btnUpdateBook As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents cbBooks As ComboBox
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
End Class
