using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AIT.Base.Presentacion.WIN;
using AIT.Base.Framework;
using AIT.Base.Entidades.CGral;
using AIT.Ventas.Entidades;
using AIT.Stock.Entidades;
//using AIT.Gestion.Entidades.Compras;
using AIT.Common.Entidades.CGral;
using AIT.Ventas.Presentacion.Procesos;
using AIT.Common.Presentacion.WIN.CGral;
//using AIT.Gestion.Presentacion.Procesos.CGral;
using AIT.Ventas.Impresion.Reportes;
using AIT.Common.Entidades.Comprobantes;

namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas
{
    public partial class frmComprobante : AIT.Ventas.Presentacion.WIN.frmComprobanteVenta
    {
        public frmComprobante()
        {
            InitializeComponent();
            AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos = true;
            this._poClientes = new AIT.Common.Presentacion.Procesos.Ventas.POClientes();
            listaP = _POListaPrecios.ObtenerTodasListaPrecios();
            EntornoImpresion.Impresion_Ventas = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Impresion();
            this.chkEsComprobanteElectronico.Checked = false;
        }

        public bool esMDIChild = true;
        int codigoTC = 0;
        char letra;
        AIT.Common.Presentacion.Procesos.Ventas.POClientes _poClientes = null;
        List<AIT.Common.Entidades.Ventas.ListaPrecios> listaP = null;
        AIT.Common.Presentacion.Procesos.Ventas.POListaPrecios _POListaPrecios = new AIT.Common.Presentacion.Procesos.Ventas.POListaPrecios();

        private void frmComprobante_Load(object sender, EventArgs e)
        {
            //this.OpcionesDeBusquedaArticulos = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda>();
            //this.OpcionesDeBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.Articulo);
            //this.OpcionesDeBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.CodigoAlfaNumerico);
            //this.OpcionesDeBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.ListaPrecio);

            //this.ColumnasAMostrarEnBusquedaArticulos = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna>();
            //this.ColumnasAMostrarEnBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.CodigoAlfaNumerico);
            //this.ColumnasAMostrarEnBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Articulo);
            //this.ColumnasAMostrarEnBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Existencia);
            //this.ColumnasAMostrarEnBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.PrecioVentaConIva);

            //this.columnasAMostrarEnGrilla = new List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG>();
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Codigo);
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Descripcion);
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Cantidad);
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioSinIva);
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioConIva);
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PorcentajeDescuento);
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalSinIva);
            //this.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalConIva);
        }

        public override void Guardar()
        {
            base.Guardar();
        }

        private void SetearListasDePreciosCliente()
        {
            List<AIT.Common.Entidades.Ventas.ListaPrecios> listaAux = new List<AIT.Common.Entidades.Ventas.ListaPrecios>();

            if (this._CompVta != null && this._CompVta.Cliente != null)
            {
                if (this._CompVta.Cliente.codigoCliente == 0)
                {
                    foreach (AIT.Common.Entidades.Ventas.ListaPrecios item in listaP)
                    {
                        if (item.codigoListaPrecio != 3)
                        {
                            listaAux.Add(item);
                        }
                    }
                }
                else
                {
                    foreach (AIT.Common.Entidades.Ventas.ListaPrecios item in listaP)
                    {
                        if (this._CompVta.Cliente.listaPreciosXDefecto == null || item.codigoListaPrecio == this._CompVta.Cliente.listaPreciosXDefecto.codigoListaPrecio)
                        {
                            listaAux.Add(item);
                        }
                    }
                }
                this.cboListasPrecios.DataSource = listaAux;
                this.cboListasPrecios.SelectedIndex = 0;
            }
        }

        public override void BuscarPersona(int codigo)
        {
            base.BuscarPersona(codigo);
            SetearListasDePreciosCliente();
            //if (this._CompVta != null && this._CompVta.Cliente  != null && this._CompVta.Cliente.listaPreciosXDefecto != null)
            //{
            //    this.cboListasPrecios.SelectedIndex = this.cboListasPrecios.FindStringExact(this._CompVta.Cliente.listaPreciosXDefecto.NombreListaPrecio);
            //}
        }

        public override void ONcboListasPrecios_SelectedIndexChanged()
        {
            if (this.cboListasPrecios.SelectedItem != null)
            {
                switch (((AIT.Common.Entidades.Ventas.ListaPrecios)this.cboListasPrecios.SelectedItem).codigoListaPrecio)
                {
                    case 1: //Lista Contado Mostrador
                        this.lblListaDePreciosSeleccionada.BackColor = Color.FromArgb(255, 255, 192);
                        break;
                    case 2: //Lista Tarjeta Mostrador
                        this.lblListaDePreciosSeleccionada.BackColor = Color.LightGreen;
                        break;
                    case 3: //Lista Mayorista
                        this.lblListaDePreciosSeleccionada.BackColor = Color.LightPink;
                        break;
                    default:
                        break;
                }
            }
        }

        public override void MostrarDatosCliente(AIT.Common.Entidades.Ventas.Clientes cliente)
        {
            base.MostrarDatosCliente(cliente);
            if (cliente.listaPreciosXDefecto != null)
            {
                this.cboListasPrecios.SelectedIndex = this.cboListasPrecios.FindStringExact(cliente.listaPreciosXDefecto.NombreListaPrecio);
            }
        }

        protected override void FormatearGrilla(enmCategoriasFiscales categFiscal)
        {
            base.FormatearGrilla(categFiscal);
            this.dvgGrillaItems.Columns[(int)eColG.Codigo].Width = 100;
            this.dvgGrillaItems.Columns[(int)eColG.Descripcion].Width = 380;
            this.dvgGrillaItems.Columns[(int)eColG.PrecioUnitarioConIva].Width = 65;
            this.dvgGrillaItems.Columns[(int)eColG.PrecioUnitarioSinIva].Width = 65;
            this.dvgGrillaItems.Columns[(int)eColG.SubTotalConIva].Width = 65;
            this.dvgGrillaItems.Columns[(int)eColG.SubTotalSinIva].Width = 65;
            this.dvgGrillaItems.Columns[(int)eColG.SimboloUnidad].Visible = false;
            this.dvgGrillaItems.Columns[(int)eColG.Cantidad].Width = 40;
            this.dvgGrillaItems.Columns[(int)eColG.Cantidad].HeaderText = "Cant.";
        }

        public override void SetearEstadoForm(AIT.Base.Presentacion.WIN.enmEstadosForms Estado)
        {

            if (this.Estado != Estado)
            {
                base.SetearEstadoForm(Estado);

                if (Estado == AIT.Base.Presentacion.WIN.enmEstadosForms.Agregando)
                {
                    this._CompVta.Cliente = this._poClientes.ObtenerCliente(0);
                    MostrarDatosCliente(this._CompVta.Cliente);
                    this.txtRazonSocial.Focus();
                    this.txtRazonSocial.SelectAll();
                }
                SetearListasDePreciosCliente();
            }
        }

        public override void Imprimir()
        {
            //codigoTC = this._CompVta.compGral.codigoTipoComprobante;
            //letra = this._CompVta.compGral.Letra;
            //this.imprimirCodigoAlfa = true;
            //this._CompVta.compGral.codigoTipoComprobante = (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto;
            //this._CompVta.compGral.Letra = 'X';
            base.Imprimir();
            //this._CompVta.compGral.Letra = letra;
            //this._CompVta.compGral.codigoTipoComprobante = codigoTC;
        }

        public override void VistaPrevia()
        {
            //codigoTC = this._CompVta.compGral.codigoTipoComprobante;
            //letra = this._CompVta.compGral.Letra;
            //this.imprimirCodigoAlfa = true;
            //this._CompVta.compGral.codigoTipoComprobante = (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto;
            //this._CompVta.compGral.Letra = 'X';
            base.VistaPrevia();
            //this._CompVta.compGral.Letra = letra;
            //this._CompVta.compGral.codigoTipoComprobante = codigoTC;
        }



        //public rptPresupuesto GenerarReportePresupuesto(bool imprimirMembrete, string confecciono, string transporte, string telefono, string textoOpcional)
        //{
        //    rptPresupuesto reporte = null;
        //    ComprobanteVenta comp2 = new ComprobanteVenta((int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto);
        //    try
        //    {
        //        Impresion_Presupuesto impresionComp;
        //        int cantLineas = 0;
        //        if (this._CompVta != null)
        //        {
        //            if (this.Estado == enmEstadosForms.Agregando)
        //            {
        //                this.CargarPropiedades();
        //            }

        //            reporte = new rptPresupuesto();
        //            comp2.Cliente = this._CompVta.Cliente;
        //            comp2.compGral = this._CompVta.compGral;
        //            comp2.esVentaContado = this._CompVta.esVentaContado;
        //            comp2.FechaCarga = this._CompVta.FechaCarga;
        //            comp2.fechaVencimiento = this._CompVta.fechaVencimiento;
        //            comp2.listaImpuestos = this._CompVta.listaImpuestos;
        //            comp2.MontoDescuentoConIva = this._CompVta.MontoDescuentoConIva;
        //            comp2.MontoDescuentoSinIva = this._CompVta.MontoDescuentoSinIva;
        //            comp2.MontoFlete = this._CompVta.MontoFlete;
        //            comp2.MontoImpuestos = this._CompVta.MontoImpuestos;
        //            comp2.MontoImputadoPorNC = this._CompVta.MontoImputadoPorNC;
        //            comp2.MontoImputadoPorSAF = this._CompVta.MontoImputadoPorSAF;
        //            comp2.MontoTotal = this._CompVta.MontoTotal;
        //            comp2.MontoTotalIVA = this._CompVta.MontoTotalIVA;
        //            comp2.MontoTotalOtrosImp = this._CompVta.MontoTotalOtrosImp;
        //            comp2.compGral.NroRemito = this._CompVta.compGral.NroRemito;
        //            comp2.PorcentajeDescuento = this._CompVta.PorcentajeDescuento;
        //            comp2.PorcentajeFlete = this._CompVta.PorcentajeFlete;
        //            comp2.SaldoPendiente = this._CompVta.SaldoPendiente;
        //            comp2.SubTotal = this._CompVta.SubTotal;
        //            comp2.SubTotalNeto = this._CompVta.SubTotalNeto;
        //            comp2.listaItems = new List<ItemComprobanteVenta>();
        //            ItemComprobanteVenta item2;
        //            int pos = 0;
        //            foreach (ItemComprobanteVenta item in this._CompVta.listaItems)
        //            {
        //                item2 = new ItemComprobanteVenta();
        //                item2.AlicuotaIva = item.AlicuotaIva;
        //                item2.Cantidad = item.Cantidad;
        //                pos = item.CodigoAlfaNumerico.IndexOf("-");
        //                if (pos>0)
        //                {
        //                    item2.CodigoAlfaNumerico = item.CodigoAlfaNumerico.Substring(0, pos);
        //                }
        //                else
        //                {
        //                    item2.CodigoAlfaNumerico = item.CodigoAlfaNumerico;
        //                }
        //                item2.CodigoAlmacen = item.CodigoAlmacen;
        //                item2.CodigoArticulo = item.CodigoArticulo;
        //                item2.CodigoBarra = item.CodigoBarra;
        //                item2.CodigoImpuesto = item.CodigoImpuesto;
        //                item2.CodigoListaPrecio = item.CodigoListaPrecio;
        //                item2.CodigoUnidadMedida = item.CodigoUnidadMedida;
        //                item2.DescripcionArticulo = item.DescripcionArticulo;
        //                item2.MarcaArticulo = item.MarcaArticulo;
        //                item2.MargenListaPrecio  = item.MargenListaPrecio;
        //                item2.MontoDescuento = item.MontoDescuento;
        //                item2.MontoDescuentoSubTotal = item.MontoDescuentoSubTotal;
        //                item2.MontoIva = item.MontoIva;
        //                item2.MontoIvaSubTotal = item.MontoIvaSubTotal;
        //                item2.MontoRecargo = item.MontoRecargo;
        //                item2.nroItem = item.nroItem;
        //                item2.NroOriginal = item.NroOriginal;
        //                item2.PorcentajeDescuento = item.PorcentajeDescuento;
        //                item2.PorcentajeRecargo = item.PorcentajeRecargo;
        //                item2.PrecioCostoConIva = item.PrecioCostoConIva;
        //                item2.PrecioCostoSinIva = item.PrecioCostoSinIva;
        //                item2.PrecioUnitario = item.PrecioUnitario;
        //                item2.PrecioVentaConIva = item.PrecioVentaConIva;
        //                item2.PrecioVentaSinIva = item.PrecioVentaSinIva;
        //                item2.SimboloUnidadMedida = item.SimboloUnidadMedida;
        //                item2.SubTotal = item.SubTotal;
        //                item2.SubTotalSinIva = item.SubTotalSinIva;
        //                item2.Unidades = item.Unidades;
        //                comp2.listaItems.Add(item2);
        //            }
        //            impresionComp = new Impresion_Presupuesto(250, 0, 250, 0, comp2, this.imprimirCodigoAlfa);
        //            cantLineas = AIT.Base.Entidades.Negocio.CantLineasComprobantes_B();
        //            if (this._CompVta.compGral.Letra == 'A')
        //            {
        //                cantLineas = AIT.Base.Entidades.Negocio.CantLineasComprobantes_A();
        //            }

        //            reporte = impresionComp.ObtenerPresupuesto(cantLineas, imprimirMembrete, confecciono, transporte, telefono, textoOpcional);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ProcesarExcepcion(ex);
        //    }
        //    return reporte;
        //}

        public override void Facturar_Click(bool esMDIChild = true)
        {
            if (this._CompVta != null)
            {
                QuitarIVA_A_Items(this._CompVta);
                base.Facturar_Click(this.esMDIChild);
            }
        }

        private void QuitarIVA_A_Items(ComprobanteVenta compVta)
        {
            Impuesto imp = null;
            AIT.Ventas.LogicaNegocios.BLComprobanteVenta bLComprobanteVenta = null;
            if (compVta != null)
            {
                if (compVta.listaItems != null)
                {
                    foreach (ItemComprobanteVenta item in compVta.listaItems)
                    {
                        item.PrecioVentaConIva = item.PrecioVentaSinIva;
                        item.AlicuotaIva = 0;

                        imp = compVta.listaImpuestos.Where(i => i.CodigoImpuesto == item.CodigoImpuesto).FirstOrDefault();
                        if (imp != null)
                        {
                            imp.AlicuotaImpuesto = 0;
                            imp.CodigoImpuesto = (int)AIT.Common.Entidades.CGral.enmImpuestos.IVA_0;
                        }

                        item.CodigoImpuesto = (int)AIT.Common.Entidades.CGral.enmImpuestos.IVA_0;
                    }
                    bLComprobanteVenta = new AIT.Ventas.LogicaNegocios.BLComprobanteVenta();
                    //bLComprobanteVenta.Calcular_SubTotales_Comprobante_Pablo(compVta, compVta.PorcentajeDescuento, 0, compVta.PorcentajeRecargo, 0);
                    bLComprobanteVenta.Calcular_SubTotales_Comprobante_Pablo_2023(compVta, compVta.PorcentajeDescuento, 0, compVta.PorcentajeRecargo, 0);
                }
            }
        }
        public override void MostrarSubTotales(ComprobanteVenta compVta)
        {
            Impuesto imp = null;
            if (compVta != null)
            {
                if (this.cboListasPrecios.SelectedItem != null && ((AIT.Common.Entidades.Ventas.ListaPrecios)(this.cboListasPrecios.SelectedItem)).codigoListaPrecio == 3)
                {
                    QuitarIVA_A_Items(compVta);
                }
            }
            base.MostrarSubTotales(compVta);
        }

    }
}
