<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Formmain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.QuảnLýToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýHọcSinhToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýLớpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýĐiểmToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýKhenThưởngKỉLuậtToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PanelMain = New System.Windows.Forms.Panel()
        Me.ThốngKêToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BáoCáoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.QuảnLýToolStripMenuItem, Me.ThốngKêToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(991, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'QuảnLýToolStripMenuItem
        '
        Me.QuảnLýToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.QuảnLýHọcSinhToolStripMenuItem, Me.QuảnLýLớpToolStripMenuItem, Me.QuảnLýĐiểmToolStripMenuItem, Me.QuảnLýKhenThưởngKỉLuậtToolStripMenuItem})
        Me.QuảnLýToolStripMenuItem.Name = "QuảnLýToolStripMenuItem"
        Me.QuảnLýToolStripMenuItem.Size = New System.Drawing.Size(62, 20)
        Me.QuảnLýToolStripMenuItem.Text = "Quản Lý"
        '
        'QuảnLýHọcSinhToolStripMenuItem
        '
        Me.QuảnLýHọcSinhToolStripMenuItem.Name = "QuảnLýHọcSinhToolStripMenuItem"
        Me.QuảnLýHọcSinhToolStripMenuItem.Size = New System.Drawing.Size(236, 22)
        Me.QuảnLýHọcSinhToolStripMenuItem.Text = "Quản Lý Học Sinh"
        '
        'QuảnLýLớpToolStripMenuItem
        '
        Me.QuảnLýLớpToolStripMenuItem.Name = "QuảnLýLớpToolStripMenuItem"
        Me.QuảnLýLớpToolStripMenuItem.Size = New System.Drawing.Size(236, 22)
        Me.QuảnLýLớpToolStripMenuItem.Text = "Quản Lý Lớp"
        '
        'QuảnLýĐiểmToolStripMenuItem
        '
        Me.QuảnLýĐiểmToolStripMenuItem.Name = "QuảnLýĐiểmToolStripMenuItem"
        Me.QuảnLýĐiểmToolStripMenuItem.Size = New System.Drawing.Size(236, 22)
        Me.QuảnLýĐiểmToolStripMenuItem.Text = "Quản Lý Điểm"
        '
        'QuảnLýKhenThưởngKỉLuậtToolStripMenuItem
        '
        Me.QuảnLýKhenThưởngKỉLuậtToolStripMenuItem.Name = "QuảnLýKhenThưởngKỉLuậtToolStripMenuItem"
        Me.QuảnLýKhenThưởngKỉLuậtToolStripMenuItem.Size = New System.Drawing.Size(236, 22)
        Me.QuảnLýKhenThưởngKỉLuậtToolStripMenuItem.Text = "Quản Lý Khen Thưởng- Kỉ Luật"
        '
        'PanelMain
        '
        Me.PanelMain.Location = New System.Drawing.Point(0, 27)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Size = New System.Drawing.Size(991, 495)
        Me.PanelMain.TabIndex = 1
        '
        'ThốngKêToolStripMenuItem
        '
        Me.ThốngKêToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BáoCáoToolStripMenuItem})
        Me.ThốngKêToolStripMenuItem.Name = "ThốngKêToolStripMenuItem"
        Me.ThốngKêToolStripMenuItem.Size = New System.Drawing.Size(70, 20)
        Me.ThốngKêToolStripMenuItem.Text = "Thống Kê"
        '
        'BáoCáoToolStripMenuItem
        '
        Me.BáoCáoToolStripMenuItem.Name = "BáoCáoToolStripMenuItem"
        Me.BáoCáoToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.BáoCáoToolStripMenuItem.Text = "Báo Cáo"
        '
        'Formmain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(991, 518)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Formmain"
        Me.Text = "Formmain"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents QuảnLýToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuảnLýHọcSinhToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PanelMain As Panel
    Friend WithEvents QuảnLýLớpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuảnLýĐiểmToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuảnLýKhenThưởngKỉLuậtToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThốngKêToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BáoCáoToolStripMenuItem As ToolStripMenuItem
End Class
