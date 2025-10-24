<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMenuLimpiaTodo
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
        Me.ProductosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PedodosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InventarioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AyudaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NuevoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GuardarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalirToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RegistrarProductoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConsultarProductoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RegistrarClienteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VerClientesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NuevoPedidoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConsultarPedidosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VerStockToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ManualToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AcercaDeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btnInventario = New System.Windows.Forms.ToolStripButton()
        Me.btnPedidos = New System.Windows.Forms.ToolStripButton()
        Me.btnClientes = New System.Windows.Forms.ToolStripButton()
        Me.btnReportes = New System.Windows.Forms.ToolStripButton()
        Me.btnSalir = New System.Windows.Forms.ToolStripButton()
        Me.SalirToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConsultarInventarioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProcesarPedidoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientesFrecuentesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ArchivoToolStripMenuItem, Me.InventarioToolStripMenuItem, Me.PedodosToolStripMenuItem, Me.ClientesToolStripMenuItem, Me.ProductosToolStripMenuItem, Me.AyudaToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ArchivoToolStripMenuItem
        '
        Me.ArchivoToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NuevoToolStripMenuItem, Me.GuardarToolStripMenuItem, Me.SalirToolStripMenuItem, Me.SalirToolStripMenuItem1})
        Me.ArchivoToolStripMenuItem.Name = "ArchivoToolStripMenuItem"
        Me.ArchivoToolStripMenuItem.Size = New System.Drawing.Size(60, 20)
        Me.ArchivoToolStripMenuItem.Text = "Archivo"
        '
        'ProductosToolStripMenuItem
        '
        Me.ProductosToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RegistrarProductoToolStripMenuItem, Me.ConsultarProductoToolStripMenuItem, Me.ClientesFrecuentesToolStripMenuItem})
        Me.ProductosToolStripMenuItem.Name = "ProductosToolStripMenuItem"
        Me.ProductosToolStripMenuItem.Size = New System.Drawing.Size(65, 20)
        Me.ProductosToolStripMenuItem.Text = "Reportes"
        '
        'ClientesToolStripMenuItem
        '
        Me.ClientesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RegistrarClienteToolStripMenuItem, Me.VerClientesToolStripMenuItem})
        Me.ClientesToolStripMenuItem.Name = "ClientesToolStripMenuItem"
        Me.ClientesToolStripMenuItem.Size = New System.Drawing.Size(61, 20)
        Me.ClientesToolStripMenuItem.Text = "Clientes"
        '
        'PedodosToolStripMenuItem
        '
        Me.PedodosToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NuevoPedidoToolStripMenuItem, Me.ConsultarPedidosToolStripMenuItem, Me.ProcesarPedidoToolStripMenuItem})
        Me.PedodosToolStripMenuItem.Name = "PedodosToolStripMenuItem"
        Me.PedodosToolStripMenuItem.Size = New System.Drawing.Size(61, 20)
        Me.PedodosToolStripMenuItem.Text = "Pedidos"
        '
        'InventarioToolStripMenuItem
        '
        Me.InventarioToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerStockToolStripMenuItem, Me.ReportesToolStripMenuItem, Me.ConsultarInventarioToolStripMenuItem})
        Me.InventarioToolStripMenuItem.Name = "InventarioToolStripMenuItem"
        Me.InventarioToolStripMenuItem.Size = New System.Drawing.Size(72, 20)
        Me.InventarioToolStripMenuItem.Text = "Inventario"
        '
        'AyudaToolStripMenuItem
        '
        Me.AyudaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ManualToolStripMenuItem, Me.AcercaDeToolStripMenuItem})
        Me.AyudaToolStripMenuItem.Name = "AyudaToolStripMenuItem"
        Me.AyudaToolStripMenuItem.Size = New System.Drawing.Size(53, 20)
        Me.AyudaToolStripMenuItem.Text = "Ayuda"
        '
        'NuevoToolStripMenuItem
        '
        Me.NuevoToolStripMenuItem.Name = "NuevoToolStripMenuItem"
        Me.NuevoToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.NuevoToolStripMenuItem.Text = "Nuevo Pedido"
        '
        'GuardarToolStripMenuItem
        '
        Me.GuardarToolStripMenuItem.Name = "GuardarToolStripMenuItem"
        Me.GuardarToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.GuardarToolStripMenuItem.Text = "Guardar Pedido"
        '
        'SalirToolStripMenuItem
        '
        Me.SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        Me.SalirToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.SalirToolStripMenuItem.Text = "Cerrar Sesiíon"
        '
        'RegistrarProductoToolStripMenuItem
        '
        Me.RegistrarProductoToolStripMenuItem.Name = "RegistrarProductoToolStripMenuItem"
        Me.RegistrarProductoToolStripMenuItem.Size = New System.Drawing.Size(204, 22)
        Me.RegistrarProductoToolStripMenuItem.Text = "Ventas del Día"
        '
        'ConsultarProductoToolStripMenuItem
        '
        Me.ConsultarProductoToolStripMenuItem.Name = "ConsultarProductoToolStripMenuItem"
        Me.ConsultarProductoToolStripMenuItem.Size = New System.Drawing.Size(204, 22)
        Me.ConsultarProductoToolStripMenuItem.Text = "Productos más Vendidos"
        '
        'RegistrarClienteToolStripMenuItem
        '
        Me.RegistrarClienteToolStripMenuItem.Name = "RegistrarClienteToolStripMenuItem"
        Me.RegistrarClienteToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.RegistrarClienteToolStripMenuItem.Text = "Registrar cliente"
        '
        'VerClientesToolStripMenuItem
        '
        Me.VerClientesToolStripMenuItem.Name = "VerClientesToolStripMenuItem"
        Me.VerClientesToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.VerClientesToolStripMenuItem.Text = "Consultar Cliente"
        '
        'NuevoPedidoToolStripMenuItem
        '
        Me.NuevoPedidoToolStripMenuItem.Name = "NuevoPedidoToolStripMenuItem"
        Me.NuevoPedidoToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.NuevoPedidoToolStripMenuItem.Text = "Registrar Pedido"
        '
        'ConsultarPedidosToolStripMenuItem
        '
        Me.ConsultarPedidosToolStripMenuItem.Name = "ConsultarPedidosToolStripMenuItem"
        Me.ConsultarPedidosToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ConsultarPedidosToolStripMenuItem.Text = "Consultar pedido"
        '
        'VerStockToolStripMenuItem
        '
        Me.VerStockToolStripMenuItem.Name = "VerStockToolStripMenuItem"
        Me.VerStockToolStripMenuItem.Size = New System.Drawing.Size(181, 22)
        Me.VerStockToolStripMenuItem.Text = "Registrar Producto"
        '
        'ReportesToolStripMenuItem
        '
        Me.ReportesToolStripMenuItem.Name = "ReportesToolStripMenuItem"
        Me.ReportesToolStripMenuItem.Size = New System.Drawing.Size(181, 22)
        Me.ReportesToolStripMenuItem.Text = "Actualizar Stock"
        '
        'ManualToolStripMenuItem
        '
        Me.ManualToolStripMenuItem.Name = "ManualToolStripMenuItem"
        Me.ManualToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ManualToolStripMenuItem.Text = "Manual del Sistema"
        '
        'AcercaDeToolStripMenuItem
        '
        Me.AcercaDeToolStripMenuItem.Name = "AcercaDeToolStripMenuItem"
        Me.AcercaDeToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.AcercaDeToolStripMenuItem.Text = "Acerca de"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnInventario, Me.btnPedidos, Me.btnClientes, Me.btnReportes, Me.btnSalir})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 24)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(800, 25)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btnInventario
        '
        Me.btnInventario.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnInventario.Image = Global.LimpiaTodoMenu.My.Resources.Resources.servicios
        Me.btnInventario.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnInventario.Name = "btnInventario"
        Me.btnInventario.Size = New System.Drawing.Size(23, 22)
        Me.btnInventario.Text = "Inventario"
        '
        'btnPedidos
        '
        Me.btnPedidos.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnPedidos.Image = Global.LimpiaTodoMenu.My.Resources.Resources.agregar
        Me.btnPedidos.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPedidos.Name = "btnPedidos"
        Me.btnPedidos.Size = New System.Drawing.Size(23, 22)
        Me.btnPedidos.Text = "Pedidos"
        '
        'btnClientes
        '
        Me.btnClientes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnClientes.Image = Global.LimpiaTodoMenu.My.Resources.Resources.consultar
        Me.btnClientes.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClientes.Name = "btnClientes"
        Me.btnClientes.Size = New System.Drawing.Size(23, 22)
        Me.btnClientes.Text = "Clientes"
        '
        'btnReportes
        '
        Me.btnReportes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnReportes.Image = Global.LimpiaTodoMenu.My.Resources.Resources.facturacion
        Me.btnReportes.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnReportes.Name = "btnReportes"
        Me.btnReportes.Size = New System.Drawing.Size(23, 22)
        Me.btnReportes.Text = "Reportes"
        '
        'btnSalir
        '
        Me.btnSalir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalir.Image = Global.LimpiaTodoMenu.My.Resources.Resources.salida
        Me.btnSalir.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(23, 22)
        Me.btnSalir.Text = "Salir"
        '
        'SalirToolStripMenuItem1
        '
        Me.SalirToolStripMenuItem1.Name = "SalirToolStripMenuItem1"
        Me.SalirToolStripMenuItem1.Size = New System.Drawing.Size(180, 22)
        Me.SalirToolStripMenuItem1.Text = "Salir"
        '
        'ConsultarInventarioToolStripMenuItem
        '
        Me.ConsultarInventarioToolStripMenuItem.Name = "ConsultarInventarioToolStripMenuItem"
        Me.ConsultarInventarioToolStripMenuItem.Size = New System.Drawing.Size(181, 22)
        Me.ConsultarInventarioToolStripMenuItem.Text = "Consultar Inventario"
        '
        'ProcesarPedidoToolStripMenuItem
        '
        Me.ProcesarPedidoToolStripMenuItem.Name = "ProcesarPedidoToolStripMenuItem"
        Me.ProcesarPedidoToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ProcesarPedidoToolStripMenuItem.Text = "Procesar pedido"
        '
        'ClientesFrecuentesToolStripMenuItem
        '
        Me.ClientesFrecuentesToolStripMenuItem.Name = "ClientesFrecuentesToolStripMenuItem"
        Me.ClientesFrecuentesToolStripMenuItem.Size = New System.Drawing.Size(204, 22)
        Me.ClientesFrecuentesToolStripMenuItem.Text = "Clientes Frecuentes"
        '
        'FrmMenuLimpiaTodo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.Name = "FrmMenuLimpiaTodo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema LIMPIA TODO"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ArchivoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NuevoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GuardarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalirToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProductosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistrarProductoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConsultarProductoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClientesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistrarClienteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VerClientesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PedodosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NuevoPedidoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConsultarPedidosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InventarioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VerStockToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AyudaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ManualToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AcercaDeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents btnInventario As ToolStripButton
    Friend WithEvents btnPedidos As ToolStripButton
    Friend WithEvents btnClientes As ToolStripButton
    Friend WithEvents btnReportes As ToolStripButton
    Friend WithEvents btnSalir As ToolStripButton
    Friend WithEvents SalirToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ConsultarInventarioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProcesarPedidoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClientesFrecuentesToolStripMenuItem As ToolStripMenuItem
End Class
