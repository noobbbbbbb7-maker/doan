Public Class Formmain
    Public Sub LoadUserControl(ctrl As UserControl)
        PanelMain.Controls.Clear()
        ctrl.Dock = DockStyle.Fill
        PanelMain.Controls.Add(ctrl)
    End Sub
    Private Sub QuảnLýHọcSinhToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảnLýHọcSinhToolStripMenuItem.Click
        LoadUserControl(New ucQLHocSinh())
    End Sub
    Private Sub QuảnLýLớpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảnLýLớpToolStripMenuItem.Click
        LoadUserControl(New ucQuanLyLop())
    End Sub
    Private Sub QuảnLýĐiểmToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảnLýĐiểmToolStripMenuItem.Click
        LoadUserControl(New ucNhapDiem())
    End Sub
    Private Sub QuảnLýKhenThưởngKỉLuậtToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảnLýKhenThưởngKỉLuậtToolStripMenuItem.Click
        LoadUserControl(New ucKTKL())
    End Sub
    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub BáoCáoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BáoCáoToolStripMenuItem.Click
        LoadUserControl(New ucBaoCao())
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub



End Class