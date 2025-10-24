<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMenuClinica
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ArchivoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NuevoRegistroDePacienteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GuardarRegistroToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CerrarSesiónToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalirToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PacientesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RegistrarPacienteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConsultarHistorialToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DerivarAHospitalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MédicosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RegistrarMédicoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConsultarMédicosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AsignarEspecialistaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ServiciosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RadiografiasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LaboratorioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CirugíaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FacturaciónToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FacturaciónClinicaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FacturaciponHospitalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VerEstadoDeCuentaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AyudaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ManualDeUsuarioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AcercaDeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btnNuevoPaciente = New System.Windows.Forms.ToolStripButton()
        Me.btnConsultar = New System.Windows.Forms.ToolStripButton()
        Me.BtnServicios = New System.Windows.Forms.ToolStripButton()
        Me.btnFacturacion = New System.Windows.Forms.ToolStripButton()
        Me.btnSalir = New System.Windows.Forms.ToolStripButton()
        Me.MenuStrip1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ArchivoToolStripMenuItem, Me.PacientesToolStripMenuItem, Me.MédicosToolStripMenuItem, Me.ServiciosToolStripMenuItem, Me.FacturaciónToolStripMenuItem, Me.AyudaToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ArchivoToolStripMenuItem
        '
        Me.ArchivoToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NuevoRegistroDePacienteToolStripMenuItem, Me.GuardarRegistroToolStripMenuItem, Me.CerrarSesiónToolStripMenuItem, Me.SalirToolStripMenuItem})
        Me.ArchivoToolStripMenuItem.Name = "ArchivoToolStripMenuItem"
        Me.ArchivoToolStripMenuItem.Size = New System.Drawing.Size(60, 20)
        Me.ArchivoToolStripMenuItem.Text = "Archivo"
        '
        'NuevoRegistroDePacienteToolStripMenuItem
        '
        Me.NuevoRegistroDePacienteToolStripMenuItem.Name = "NuevoRegistroDePacienteToolStripMenuItem"
        Me.NuevoRegistroDePacienteToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.NuevoRegistroDePacienteToolStripMenuItem.Text = "Nuevo Registro de Paciente"
        '
        'GuardarRegistroToolStripMenuItem
        '
        Me.GuardarRegistroToolStripMenuItem.Name = "GuardarRegistroToolStripMenuItem"
        Me.GuardarRegistroToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.GuardarRegistroToolStripMenuItem.Text = "Guardar Registro"
        '
        'CerrarSesiónToolStripMenuItem
        '
        Me.CerrarSesiónToolStripMenuItem.Name = "CerrarSesiónToolStripMenuItem"
        Me.CerrarSesiónToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.CerrarSesiónToolStripMenuItem.Text = "Cerrar Sesión"
        '
        'SalirToolStripMenuItem
        '
        Me.SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        Me.SalirToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.SalirToolStripMenuItem.Text = "Salir"
        '
        'PacientesToolStripMenuItem
        '
        Me.PacientesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RegistrarPacienteToolStripMenuItem, Me.ConsultarHistorialToolStripMenuItem, Me.DerivarAHospitalToolStripMenuItem})
        Me.PacientesToolStripMenuItem.Name = "PacientesToolStripMenuItem"
        Me.PacientesToolStripMenuItem.Size = New System.Drawing.Size(69, 20)
        Me.PacientesToolStripMenuItem.Text = "Pacientes"
        '
        'RegistrarPacienteToolStripMenuItem
        '
        Me.RegistrarPacienteToolStripMenuItem.Name = "RegistrarPacienteToolStripMenuItem"
        Me.RegistrarPacienteToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.RegistrarPacienteToolStripMenuItem.Text = "Registrar Paciente"
        '
        'ConsultarHistorialToolStripMenuItem
        '
        Me.ConsultarHistorialToolStripMenuItem.Name = "ConsultarHistorialToolStripMenuItem"
        Me.ConsultarHistorialToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.ConsultarHistorialToolStripMenuItem.Text = "Consultar Historial"
        '
        'DerivarAHospitalToolStripMenuItem
        '
        Me.DerivarAHospitalToolStripMenuItem.Name = "DerivarAHospitalToolStripMenuItem"
        Me.DerivarAHospitalToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.DerivarAHospitalToolStripMenuItem.Text = "Derivar a Hospital"
        '
        'MédicosToolStripMenuItem
        '
        Me.MédicosToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RegistrarMédicoToolStripMenuItem, Me.ConsultarMédicosToolStripMenuItem, Me.AsignarEspecialistaToolStripMenuItem})
        Me.MédicosToolStripMenuItem.Name = "MédicosToolStripMenuItem"
        Me.MédicosToolStripMenuItem.Size = New System.Drawing.Size(64, 20)
        Me.MédicosToolStripMenuItem.Text = "Médicos"
        '
        'RegistrarMédicoToolStripMenuItem
        '
        Me.RegistrarMédicoToolStripMenuItem.Name = "RegistrarMédicoToolStripMenuItem"
        Me.RegistrarMédicoToolStripMenuItem.Size = New System.Drawing.Size(177, 22)
        Me.RegistrarMédicoToolStripMenuItem.Text = "Registrar Médico"
        '
        'ConsultarMédicosToolStripMenuItem
        '
        Me.ConsultarMédicosToolStripMenuItem.Name = "ConsultarMédicosToolStripMenuItem"
        Me.ConsultarMédicosToolStripMenuItem.Size = New System.Drawing.Size(177, 22)
        Me.ConsultarMédicosToolStripMenuItem.Text = "Consultar Médicos"
        '
        'AsignarEspecialistaToolStripMenuItem
        '
        Me.AsignarEspecialistaToolStripMenuItem.Name = "AsignarEspecialistaToolStripMenuItem"
        Me.AsignarEspecialistaToolStripMenuItem.Size = New System.Drawing.Size(177, 22)
        Me.AsignarEspecialistaToolStripMenuItem.Text = "Asignar Especialista"
        '
        'ServiciosToolStripMenuItem
        '
        Me.ServiciosToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RadiografiasToolStripMenuItem, Me.LaboratorioToolStripMenuItem, Me.CirugíaToolStripMenuItem})
        Me.ServiciosToolStripMenuItem.Name = "ServiciosToolStripMenuItem"
        Me.ServiciosToolStripMenuItem.Size = New System.Drawing.Size(65, 20)
        Me.ServiciosToolStripMenuItem.Text = "Servicios"
        '
        'RadiografiasToolStripMenuItem
        '
        Me.RadiografiasToolStripMenuItem.Name = "RadiografiasToolStripMenuItem"
        Me.RadiografiasToolStripMenuItem.Size = New System.Drawing.Size(139, 22)
        Me.RadiografiasToolStripMenuItem.Text = "Radiografias"
        '
        'LaboratorioToolStripMenuItem
        '
        Me.LaboratorioToolStripMenuItem.Name = "LaboratorioToolStripMenuItem"
        Me.LaboratorioToolStripMenuItem.Size = New System.Drawing.Size(139, 22)
        Me.LaboratorioToolStripMenuItem.Text = "Laboratorio"
        '
        'CirugíaToolStripMenuItem
        '
        Me.CirugíaToolStripMenuItem.Name = "CirugíaToolStripMenuItem"
        Me.CirugíaToolStripMenuItem.Size = New System.Drawing.Size(139, 22)
        Me.CirugíaToolStripMenuItem.Text = "Cirugía"
        '
        'FacturaciónToolStripMenuItem
        '
        Me.FacturaciónToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FacturaciónClinicaToolStripMenuItem, Me.FacturaciponHospitalToolStripMenuItem, Me.VerEstadoDeCuentaToolStripMenuItem})
        Me.FacturaciónToolStripMenuItem.Name = "FacturaciónToolStripMenuItem"
        Me.FacturaciónToolStripMenuItem.Size = New System.Drawing.Size(81, 20)
        Me.FacturaciónToolStripMenuItem.Text = "Facturación"
        '
        'FacturaciónClinicaToolStripMenuItem
        '
        Me.FacturaciónClinicaToolStripMenuItem.Name = "FacturaciónClinicaToolStripMenuItem"
        Me.FacturaciónClinicaToolStripMenuItem.Size = New System.Drawing.Size(190, 22)
        Me.FacturaciónClinicaToolStripMenuItem.Text = "Facturación Clinica"
        '
        'FacturaciponHospitalToolStripMenuItem
        '
        Me.FacturaciponHospitalToolStripMenuItem.Name = "FacturaciponHospitalToolStripMenuItem"
        Me.FacturaciponHospitalToolStripMenuItem.Size = New System.Drawing.Size(190, 22)
        Me.FacturaciponHospitalToolStripMenuItem.Text = "Facturacipon Hospital"
        '
        'VerEstadoDeCuentaToolStripMenuItem
        '
        Me.VerEstadoDeCuentaToolStripMenuItem.Name = "VerEstadoDeCuentaToolStripMenuItem"
        Me.VerEstadoDeCuentaToolStripMenuItem.Size = New System.Drawing.Size(190, 22)
        Me.VerEstadoDeCuentaToolStripMenuItem.Text = "Ver estado de Cuenta"
        '
        'AyudaToolStripMenuItem
        '
        Me.AyudaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ManualDeUsuarioToolStripMenuItem, Me.AcercaDeToolStripMenuItem})
        Me.AyudaToolStripMenuItem.Name = "AyudaToolStripMenuItem"
        Me.AyudaToolStripMenuItem.Size = New System.Drawing.Size(53, 20)
        Me.AyudaToolStripMenuItem.Text = "Ayuda"
        '
        'ManualDeUsuarioToolStripMenuItem
        '
        Me.ManualDeUsuarioToolStripMenuItem.Name = "ManualDeUsuarioToolStripMenuItem"
        Me.ManualDeUsuarioToolStripMenuItem.Size = New System.Drawing.Size(173, 22)
        Me.ManualDeUsuarioToolStripMenuItem.Text = "Manual de Usuario"
        '
        'AcercaDeToolStripMenuItem
        '
        Me.AcercaDeToolStripMenuItem.Name = "AcercaDeToolStripMenuItem"
        Me.AcercaDeToolStripMenuItem.Size = New System.Drawing.Size(173, 22)
        Me.AcercaDeToolStripMenuItem.Text = "Acerca de"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnNuevoPaciente, Me.btnConsultar, Me.BtnServicios, Me.btnFacturacion, Me.btnSalir})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 24)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(800, 25)
        Me.ToolStrip1.TabIndex = 2
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btnNuevoPaciente
        '
        Me.btnNuevoPaciente.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnNuevoPaciente.Image = Global.ClinicaMedicaMenu.My.Resources.Resources.agregar
        Me.btnNuevoPaciente.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnNuevoPaciente.Name = "btnNuevoPaciente"
        Me.btnNuevoPaciente.Size = New System.Drawing.Size(23, 22)
        Me.btnNuevoPaciente.Text = "Nuevo Paciente"
        '
        'btnConsultar
        '
        Me.btnConsultar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnConsultar.Image = Global.ClinicaMedicaMenu.My.Resources.Resources.consultar
        Me.btnConsultar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnConsultar.Name = "btnConsultar"
        Me.btnConsultar.Size = New System.Drawing.Size(23, 22)
        Me.btnConsultar.Text = "Consultar Paciente"
        '
        'BtnServicios
        '
        Me.BtnServicios.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BtnServicios.Image = Global.ClinicaMedicaMenu.My.Resources.Resources.servicios
        Me.BtnServicios.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnServicios.Name = "BtnServicios"
        Me.BtnServicios.Size = New System.Drawing.Size(23, 22)
        Me.BtnServicios.Text = "Servicios"
        '
        'btnFacturacion
        '
        Me.btnFacturacion.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnFacturacion.Image = Global.ClinicaMedicaMenu.My.Resources.Resources.facturacion
        Me.btnFacturacion.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnFacturacion.Name = "btnFacturacion"
        Me.btnFacturacion.Size = New System.Drawing.Size(23, 22)
        Me.btnFacturacion.Text = "Facturacion"
        '
        'btnSalir
        '
        Me.btnSalir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalir.Image = Global.ClinicaMedicaMenu.My.Resources.Resources.salida
        Me.btnSalir.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(23, 22)
        Me.btnSalir.Text = "Salir"
        '
        'FrmMenuClinica
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "FrmMenuClinica"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Menús - Clínica Médica"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ArchivoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PacientesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MédicosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ServiciosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FacturaciónToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AyudaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NuevoRegistroDePacienteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GuardarRegistroToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CerrarSesiónToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalirToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistrarPacienteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConsultarHistorialToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DerivarAHospitalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistrarMédicoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConsultarMédicosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AsignarEspecialistaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RadiografiasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaboratorioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CirugíaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FacturaciónClinicaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FacturaciponHospitalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VerEstadoDeCuentaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ManualDeUsuarioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AcercaDeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents btnNuevoPaciente As ToolStripButton
    Friend WithEvents btnConsultar As ToolStripButton
    Friend WithEvents BtnServicios As ToolStripButton
    Friend WithEvents btnFacturacion As ToolStripButton
    Friend WithEvents btnSalir As ToolStripButton
End Class
