using AIT.Base.Presentacion.WIN;
using AIT.Stock.Presentacion.WIN;
using AIT.Ventas.Presentacion.WIN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        protected List<frmComprobanteVenta.eColG> columnasGrilla;
        protected List<frmBuscarArticuloParaCompraVenta.enmColumna> listaColEnBusq;
        protected List<frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda> listaOPBusq;
        private void button1_Click(object sender, EventArgs e)
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmComprobante frm = null;
            frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.CotizacionVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
            
            UI_WIN.MostrarFormulario(this.MdiParent, frm, enmEstadosForms.Agregando, null, true);
            frm.lblTitulo.Text = "Nota de Venta";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.listaOPBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda>();
            this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.Articulo);
            this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.CodigoAlfaNumerico);
            this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.ListaPrecio);

            this.listaColEnBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna>();
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.CodigoAlfaNumerico);
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Articulo);
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Existencia);
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.PrecioVentaConIva);

            this.columnasGrilla = new List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG>();
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.CodigoAlfa);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Descripcion);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Cantidad);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioSinIva);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioConIva);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PorcentajeDescuento);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalSinIva);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalConIva);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmListadoComprobantes frm = null;
            frm = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmListadoComprobantes();
            frm.listaColEnBusq = this.listaColEnBusq;
            frm.listaOPBusq = this.listaOPBusq;
            frm.columnasGrilla = this.columnasGrilla;
            UI_WIN.MostrarFormulario(this.MdiParent, frm, enmEstadosForms.SinEstado, null, true);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //UI_WIN_Stock.ListadoMovimientosStock(this.MdiParent, true);
            AIT.Stock.Presentacion.WIN.frmMovimientosDeStock frm = new frmMovimientosDeStock();
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AIT.Stock.Presentacion.WIN.UI_WIN_Stock.Nuevo_Remito_Ventas(this.MdiParent, true, null);
            //AIT.Stock.Presentacion.WIN.frmRemito frm = new frmRemito();
            //frm.esRemitoVenta = true;
            //frm.MdiParent = this.MdiParent;
            //frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AIT.Stock.Presentacion.WIN.UI_WIN_Stock.ListadoRemitos_Ventas(this.MdiParent, true);
        }
    }
}
