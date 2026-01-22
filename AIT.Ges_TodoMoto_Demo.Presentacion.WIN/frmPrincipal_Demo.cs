using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AIT.Base.Presentacion.WIN;

namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN
{
    public partial class frmPrincipal_Demo : AIT.Gestion.Presentacion.WIN.frmPrincipal_Demo  
    {
        public frmPrincipal_Demo()
        {
            InitializeComponent();
            //AIT.Base.Entidades.Negocio.modoImpresionComprobantes = AIT.Base.Entidades.enmModoImpresion.A4_Completa;
            //AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos = true;
            //this.nbiNueva_NotaPedido.Visible = false;
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator19", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuInformacion_De_Productos", false);

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            //CargarAlmacenes();
            //CargarModulos();

            ////this.menuPrincipal.Items["menuCompras"].Visible = false;
            ////this.menuPrincipal.Items["menuFinanzas"].Visible = false;
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "menuCompras", true);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "menuFinanzas", true);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "menuContable", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "menuServicios", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAjustesDePrecios", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator7", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuListasPrecios", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator14", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuABMConceptos", true);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuABMSubConceptos", true);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuRegistroDeSubConceptos", true);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "sep2", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAdminModelos", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuListadoIngresos_Egresos", false);

            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaFactura_Det_Compras", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaNotaDebito_Det_Compras", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaNotaCredito_Det_Compras", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaLiqCompra_Det_Compras", false);
            //UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaEntregaDeValores", false); 

            ////UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuStockProductos", false);
            ////UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuMovimientosStock", false);
            ////UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAjusteStock", false);
            ////UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAjusteStock", false);

            //this.nbg_Compras.Visible = true;
            //this.nbgCaja.Visible = false;
            //this.tspBarraHerramientas.Visible = false;

            //this.listaOPBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda>();
            //this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.Articulo);
            //this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.CodigoAlfaNumerico);
            //this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.ListaPrecio);

            //this.listaColEnBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna>();
            //this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.CodigoAlfaNumerico);
            //this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Articulo);
            //this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Existencia);
            //this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.PrecioVentaConIva);

            //this.columnasGrilla = new List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG>();
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.CodigoAlfa);
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Descripcion);
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Cantidad);
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioSinIva);
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioConIva);
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PorcentajeDescuento);
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalSinIva);
            //this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalConIva);

            //AIT.Base.Presentacion.WIN.EntornoImpresion.Impresion_Ventas = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Impresion();
            //AIT.Common.Entidades.Config.ConfigPOS.codigoAlmacen_Depostio = 1;

            //AIT.Base.Entidades.Negocio.DatosEmpresa = new Base.Entidades.CGral.DatosEmpresa();

            ////Form1 frm = new Form1();
            ////frm.MdiParent = this;
            ////frm.Show();
            ////frm.Left = 200;

            //AIT.Common.Entidades.Config.ConfigPOS.facturacionElectronica = false;
        }

        private void CargarAlmacenes()
        {
            AIT.Base.Entidades.Admin.Almacen almacen;
            List<AIT.Stock.Entidades.Almacen> almacenesStock = null;

            almacenesStock = AIT.Stock.Presentacion.Procesos.POAlmacenes.ObtenerListaAlmacenes();

            foreach (AIT.Stock.Entidades.Almacen item in almacenesStock)
            {
                AIT.Base.Entidades.Negocio.sucursalActual.almacenes = new List<AIT.Base.Entidades.Admin.Almacen>();
                almacen = new AIT.Base.Entidades.Admin.Almacen();
                almacen.codigoAlmacen = item.CodigoAlmacen;
                almacen.esAlmacenXDefecto = item.esAlmacenXDefecto;
                almacen.nombreAlmacen = item.NombreAlmacen;
                AIT.Base.Entidades.Negocio.sucursalActual.almacenes.Add(almacen);
                if (almacen.esAlmacenXDefecto)
                {
                    AIT.Base.Entidades.Negocio.almacenDefault = almacen;
                }
            }
        }
        public override void ListadoComprobantesEmitidos()
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmListadoComprobantes frm = null;
            frm = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmListadoComprobantes();
            frm.listaColEnBusq = this.listaColEnBusq;
            frm.listaOPBusq = this.listaOPBusq;
            frm.columnasGrilla = this.columnasGrilla;
            UI_WIN.MostrarFormulario(this, frm, enmEstadosForms.SinEstado, null, true);
        }

        public override void Nuevo_Presupuesto()
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmComprobante frm = null;
            frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.Presupuesto, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
            
            UI_WIN.MostrarFormulario(this, frm, enmEstadosForms.Agregando, null, true);
            frm.chkEsComprobanteElectronico.Checked = false;
        }

        public override void Nueva_Nota_Pedido()
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmComprobante frm = null;
            frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.CotizacionVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
            UI_WIN.MostrarFormulario(this, frm, enmEstadosForms.Agregando, null, true);
            frm.chkEsComprobanteElectronico.Checked = false;
        }

        public override void Nueva_Nota_Credito()
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmComprobante frm = null;
            frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.NotaCreditoVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
            UI_WIN.MostrarFormulario(this, frm, enmEstadosForms.Agregando, null, true);
            frm.chkEsComprobanteElectronico.Checked = false;
        }

        public override void Nueva_Nota_Debito()
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmComprobante frm = null;
            frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.NotaDebitoVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
            UI_WIN.MostrarFormulario(this, frm, enmEstadosForms.Agregando, null, true);
            frm.chkEsComprobanteElectronico.Checked = false;
        }

        public override void Nueva_Factura()
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmComprobante frm = null;
            frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.FacturaVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
            
            UI_WIN.MostrarFormulario(this, frm, enmEstadosForms.Agregando, null, true);
            frm.chkEsComprobanteElectronico.Checked = false;
        }

        public override void ListadoDetalladoArticulos()
        {
            AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado frm = new Stock.Presentacion.WIN.frmListadoArticulos_Detallado();
            frm.TipoArticuloAMostrar = AIT.Stock.Entidades.enmTipoArticulo.Articulo_LP;
            List<AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art> listaColumnas=new List<AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art>();
            listaColumnas.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.Codigo);
            listaColumnas.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.CodigoAlfanumerico);
            listaColumnas.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.Descripcion);
            listaColumnas.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.Marca);
            listaColumnas.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.Rubro);
            listaColumnas.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.SubRubro);
            listaColumnas.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.PrecioUnitario);
            frm.ColumnasAMostrar = listaColumnas;
            frm.Editable = true;
            UI_WIN.MostrarFormulario(this, frm, true);
            //AIT.Stock.Presentacion.WIN.UI_WIN_Stock.ListadoDetalladoArticulos(this, true, AIT.Stock.Entidades.enmTipoArticulo.Articulo_LP, true, listaColumnas);
        }

        public override void ValoracionStock()
        {
            AIT.Stock.Presentacion.WIN.frmEstadisticas frm = new Stock.Presentacion.WIN.frmEstadisticas(Stock.Presentacion.WIN.frmEstadisticas.eTipoInfoAMostrar.VALORACION_DE_STOCK);
            frm.MdiParent = this;
            frm.mostrarCodigoAlfanumerico = true;
            frm.Show();
        }
    }
}
