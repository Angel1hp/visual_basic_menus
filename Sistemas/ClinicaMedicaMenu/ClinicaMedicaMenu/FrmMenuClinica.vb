Public Class FrmMenuClinica
    Private Sub FrmMenuClinica_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PacientesToolStripMenuItem_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Abrir formulario para registrar paciente.", "Clínica Médica", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ArchivoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ArchivoToolStripMenuItem.Click

    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Application.Exit()

    End Sub
End Class
