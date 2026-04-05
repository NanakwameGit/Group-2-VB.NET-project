<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Home_Page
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
        Me.lbName = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.lblAppName = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbDept = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtBookName = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtReturn = New System.Windows.Forms.TextBox()
        Me.btnReturn = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dgBook = New System.Windows.Forms.DataGridView()
        Me.book_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.book_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pub = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.copies = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnBorrow = New System.Windows.Forms.Button()
        Me.pnlNotify = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.rcBox = New System.Windows.Forms.RichTextBox()
        Me.lbV = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pnlHeader.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.pnlNotify.SuspendLayout()
        CType(Me.dgBook, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' --- Header ---
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.pnlHeader.Controls.Add(Me.lblAppName)
        Me.pnlHeader.Controls.Add(Me.lbName)
        Me.pnlHeader.Controls.Add(Me.btnLogout)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(760, 70)
        Me.pnlHeader.TabIndex = 0

        Me.lblAppName.AutoSize = False
        Me.lblAppName.Font = New System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold)
        Me.lblAppName.ForeColor = System.Drawing.Color.White
        Me.lblAppName.Location = New System.Drawing.Point(15, 0)
        Me.lblAppName.Name = "lblAppName"
        Me.lblAppName.Size = New System.Drawing.Size(340, 70)
        Me.lblAppName.TabIndex = 0
        Me.lblAppName.Text = "Library Management"
        Me.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft

        Me.lbName.AutoSize = False
        Me.lbName.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.lbName.ForeColor = System.Drawing.Color.FromArgb(180, 210, 240)
        Me.lbName.Location = New System.Drawing.Point(360, 0)
        Me.lbName.Name = "lbName"
        Me.lbName.Size = New System.Drawing.Size(270, 70)
        Me.lbName.TabIndex = 1
        Me.lbName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter

        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(192, 57, 43)
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(650, 18)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(95, 34)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False

        ' --- Search/Borrow Panel ---
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.cbDept)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtBookName)
        Me.Panel1.Controls.Add(Me.btnSearch)
        Me.Panel1.Location = New System.Drawing.Point(15, 90)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(370, 110)
        Me.Panel1.TabIndex = 1

        Me.Label5.AutoSize = False
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label5.Location = New System.Drawing.Point(12, 10)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(200, 22)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Search Books"

        Me.Label1.AutoSize = False
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.Label1.Location = New System.Drawing.Point(12, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(130, 18)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "By Department"

        Me.cbDept.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.cbDept.FormattingEnabled = True
        Me.cbDept.Location = New System.Drawing.Point(150, 37)
        Me.cbDept.Name = "cbDept"
        Me.cbDept.Size = New System.Drawing.Size(130, 23)
        Me.cbDept.TabIndex = 2

        Me.Label2.AutoSize = False
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.Label2.Location = New System.Drawing.Point(12, 74)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(130, 18)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "By Book Name"

        Me.txtBookName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBookName.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.txtBookName.Location = New System.Drawing.Point(150, 72)
        Me.txtBookName.Name = "txtBookName"
        Me.txtBookName.Size = New System.Drawing.Size(130, 23)
        Me.txtBookName.TabIndex = 4

        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
        Me.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(290, 70)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(68, 28)
        Me.btnSearch.TabIndex = 5
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False

        ' --- Return Panel ---
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.txtReturn)
        Me.Panel2.Controls.Add(Me.btnReturn)
        Me.Panel2.Location = New System.Drawing.Point(400, 90)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(345, 110)
        Me.Panel2.TabIndex = 2

        Me.Label6.AutoSize = False
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label6.Location = New System.Drawing.Point(12, 10)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(200, 22)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Return a Book"

        Me.Label7.AutoSize = False
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.Label7.Location = New System.Drawing.Point(12, 50)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(100, 18)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Book Number"

        Me.txtReturn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReturn.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.txtReturn.Location = New System.Drawing.Point(120, 48)
        Me.txtReturn.Name = "txtReturn"
        Me.txtReturn.Size = New System.Drawing.Size(130, 23)
        Me.txtReturn.TabIndex = 2

        Me.btnReturn.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
        Me.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReturn.FlatAppearance.BorderSize = 0
        Me.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReturn.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        Me.btnReturn.ForeColor = System.Drawing.Color.White
        Me.btnReturn.Location = New System.Drawing.Point(120, 78)
        Me.btnReturn.Name = "btnReturn"
        Me.btnReturn.Size = New System.Drawing.Size(130, 28)
        Me.btnReturn.TabIndex = 3
        Me.btnReturn.Text = "Return Book"
        Me.btnReturn.UseVisualStyleBackColor = False

        ' --- Books Grid Panel ---
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.dgBook)
        Me.Panel3.Controls.Add(Me.btnBorrow)
        Me.Panel3.Location = New System.Drawing.Point(15, 218)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(370, 290)
        Me.Panel3.TabIndex = 3

        Me.Label3.AutoSize = False
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label3.Location = New System.Drawing.Point(12, 10)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(200, 22)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Available Books"

        Me.dgBook.AllowUserToAddRows = False
        Me.dgBook.AllowUserToDeleteRows = False
        Me.dgBook.BackgroundColor = System.Drawing.Color.White
        Me.dgBook.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgBook.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.book_id, Me.book_name, Me.pub, Me.copies})
        Me.dgBook.Location = New System.Drawing.Point(10, 38)
        Me.dgBook.MultiSelect = False
        Me.dgBook.Name = "dgBook"
        Me.dgBook.ReadOnly = True
        Me.dgBook.RowHeadersVisible = False
        Me.dgBook.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgBook.Size = New System.Drawing.Size(348, 200)
        Me.dgBook.TabIndex = 1
        Me.dgBook.Font = New System.Drawing.Font("Segoe UI", 9)

        Me.book_id.HeaderText = "Book Id"
        Me.book_id.Name = "book_id"
        Me.book_id.ReadOnly = True
        Me.book_id.Width = 60

        Me.book_name.HeaderText = "Book Name"
        Me.book_name.Name = "book_name"
        Me.book_name.ReadOnly = True
        Me.book_name.Width = 150

        Me.pub.HeaderText = "Publisher"
        Me.pub.Name = "pub"
        Me.pub.ReadOnly = True
        Me.pub.Width = 100

        Me.copies.HeaderText = "Copies"
        Me.copies.Name = "copies"
        Me.copies.ReadOnly = True
        Me.copies.Visible = False

        Me.btnBorrow.BackColor = System.Drawing.Color.FromArgb(39, 174, 96)
        Me.btnBorrow.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBorrow.FlatAppearance.BorderSize = 0
        Me.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBorrow.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.btnBorrow.ForeColor = System.Drawing.Color.White
        Me.btnBorrow.Location = New System.Drawing.Point(10, 248)
        Me.btnBorrow.Name = "btnBorrow"
        Me.btnBorrow.Size = New System.Drawing.Size(348, 36)
        Me.btnBorrow.TabIndex = 2
        Me.btnBorrow.Text = "Borrow Selected Book"
        Me.btnBorrow.UseVisualStyleBackColor = False

        ' --- Notifications Panel ---
        Me.pnlNotify.BackColor = System.Drawing.Color.White
        Me.pnlNotify.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlNotify.Controls.Add(Me.Label4)
        Me.pnlNotify.Controls.Add(Me.rcBox)
        Me.pnlNotify.Location = New System.Drawing.Point(400, 218)
        Me.pnlNotify.Name = "pnlNotify"
        Me.pnlNotify.Size = New System.Drawing.Size(345, 290)
        Me.pnlNotify.TabIndex = 4

        Me.Label4.AutoSize = False
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label4.Location = New System.Drawing.Point(12, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(200, 22)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Notifications"

        Me.rcBox.BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        Me.rcBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rcBox.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.rcBox.Location = New System.Drawing.Point(10, 38)
        Me.rcBox.Name = "rcBox"
        Me.rcBox.ReadOnly = True
        Me.rcBox.Size = New System.Drawing.Size(323, 240)
        Me.rcBox.TabIndex = 1
        Me.rcBox.Text = ""

        ' Hidden controls
        Me.lbV.AutoSize = True
        Me.lbV.Location = New System.Drawing.Point(0, 0)
        Me.lbV.Name = "lbV"
        Me.lbV.Size = New System.Drawing.Size(0, 13)
        Me.lbV.TabIndex = 99
        Me.lbV.Visible = False

        Me.PictureBox1.Image = Nothing
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1, 1)
        Me.PictureBox1.TabIndex = 98
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False

        ' --- Form ---
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(236, 240, 241)
        Me.ClientSize = New System.Drawing.Size(760, 525)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.pnlNotify)
        Me.Controls.Add(Me.lbV)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Home_Page"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Student Home — Library Management"

        Me.pnlHeader.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.pnlNotify.ResumeLayout(False)
        CType(Me.dgBook, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtBookName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cbDept As ComboBox
    Friend WithEvents dgBook As DataGridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnBorrow As Button
    Friend WithEvents rcBox As RichTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtReturn As TextBox
    Friend WithEvents btnReturn As Button
    Friend WithEvents lbV As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents book_id As DataGridViewTextBoxColumn
    Friend WithEvents book_name As DataGridViewTextBoxColumn
    Friend WithEvents pub As DataGridViewTextBoxColumn
    Friend WithEvents copies As DataGridViewTextBoxColumn
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lbName As Label
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblAppName As Label
    Friend WithEvents pnlNotify As Panel
End Class
