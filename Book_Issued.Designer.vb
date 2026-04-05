<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Book_Issued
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
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.pnlGrid = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgBooks = New System.Windows.Forms.DataGridView()
        Me.Student_Id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stud_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.email_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.bookId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.book_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pub = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.return_date = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlHeader.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.dgBooks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' --- Header ---
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.pnlHeader.Controls.Add(Me.lblHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(800, 70)
        Me.pnlHeader.TabIndex = 0

        Me.lblHeader.AutoSize = False
        Me.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHeader.Font = New System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold)
        Me.lblHeader.ForeColor = System.Drawing.Color.White
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Text = "Issued Books Report"
        Me.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblHeader.TabIndex = 0

        ' --- Grid Panel ---
        Me.pnlGrid.BackColor = System.Drawing.Color.White
        Me.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrid.Controls.Add(Me.Label1)
        Me.pnlGrid.Controls.Add(Me.dgBooks)
        Me.pnlGrid.Location = New System.Drawing.Point(15, 90)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Size = New System.Drawing.Size(770, 330)
        Me.pnlGrid.TabIndex = 1

        Me.Label1.AutoSize = False
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(26, 54, 93)
        Me.Label1.Location = New System.Drawing.Point(12, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(300, 22)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Currently Issued Books"

        Me.dgBooks.AllowUserToAddRows = False
        Me.dgBooks.AllowUserToDeleteRows = False
        Me.dgBooks.BackgroundColor = System.Drawing.Color.White
        Me.dgBooks.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgBooks.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Student_Id, Me.Stud_name, Me.email_id, Me.bookId, Me.book_name, Me.pub, Me.return_date})
        Me.dgBooks.Font = New System.Drawing.Font("Segoe UI", 9)
        Me.dgBooks.Location = New System.Drawing.Point(10, 38)
        Me.dgBooks.Name = "dgBooks"
        Me.dgBooks.ReadOnly = True
        Me.dgBooks.RowHeadersVisible = False
        Me.dgBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgBooks.Size = New System.Drawing.Size(748, 280)
        Me.dgBooks.TabIndex = 1

        Me.Student_Id.HeaderText = "User ID"
        Me.Student_Id.Name = "Student_Id"
        Me.Student_Id.ReadOnly = True
        Me.Student_Id.Width = 80

        Me.Stud_name.HeaderText = "Member Name"
        Me.Stud_name.Name = "Stud_name"
        Me.Stud_name.ReadOnly = True
        Me.Stud_name.Width = 130

        Me.email_id.HeaderText = "Email"
        Me.email_id.Name = "email_id"
        Me.email_id.ReadOnly = True
        Me.email_id.Width = 160

        Me.bookId.HeaderText = "Book Id"
        Me.bookId.Name = "bookId"
        Me.bookId.ReadOnly = True
        Me.bookId.Width = 70

        Me.book_name.HeaderText = "Book Name"
        Me.book_name.Name = "book_name"
        Me.book_name.ReadOnly = True
        Me.book_name.Width = 140

        Me.pub.HeaderText = "Publisher"
        Me.pub.Name = "pub"
        Me.pub.ReadOnly = True
        Me.pub.Width = 100

        Me.return_date.HeaderText = "Return Date"
        Me.return_date.Name = "return_date"
        Me.return_date.ReadOnly = True
        Me.return_date.Width = 100

        ' --- Buttons ---
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(605, 438)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(180, 38)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Print / Notify"
        Me.Button1.UseVisualStyleBackColor = False

        Me.Button2.BackColor = System.Drawing.Color.FromArgb(192, 57, 43)
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Segoe UI", 10)
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Location = New System.Drawing.Point(410, 438)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(180, 38)
        Me.Button2.TabIndex = 3
        Me.Button2.Text = "Close"
        Me.Button2.UseVisualStyleBackColor = False

        Me.PictureBox1.Image = Nothing
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1, 1)
        Me.PictureBox1.TabIndex = 99
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False

        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1, 1)
        Me.Panel1.TabIndex = 98
        Me.Panel1.Visible = False

        ' --- Form ---
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(236, 240, 241)
        Me.ClientSize = New System.Drawing.Size(800, 495)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlGrid)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Book_Issued"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Issued Books — Library Management"

        Me.pnlHeader.ResumeLayout(False)
        Me.pnlGrid.ResumeLayout(False)
        CType(Me.dgBooks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents dgBooks As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Student_Id As DataGridViewTextBoxColumn
    Friend WithEvents Stud_name As DataGridViewTextBoxColumn
    Friend WithEvents email_id As DataGridViewTextBoxColumn
    Friend WithEvents bookId As DataGridViewTextBoxColumn
    Friend WithEvents book_name As DataGridViewTextBoxColumn
    Friend WithEvents pub As DataGridViewTextBoxColumn
    Friend WithEvents return_date As DataGridViewTextBoxColumn
    Friend WithEvents Button2 As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents pnlGrid As Panel
End Class
