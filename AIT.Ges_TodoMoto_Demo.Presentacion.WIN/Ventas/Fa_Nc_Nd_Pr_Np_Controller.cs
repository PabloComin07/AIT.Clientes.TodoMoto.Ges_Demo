using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AIT.Ventas.Entidades;
using AIT.Common.Entidades.Comprobantes;


namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas
{
    public static class Fa_Nc_Nd_Pr_Np_Controller
    {
        public static frmComprobante GetInstance(enmEntidades_Ventas tipoComprobante, List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda> listaOPBusq, List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna> listaColEnBusq, List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG> columnasGrilla)
        {
            frmComprobante frm = new frmComprobante();
            frm.Entidad = (int)tipoComprobante;
            switch (tipoComprobante)
            {
               case enmEntidades_Ventas.FacturaVenta:
                    frm._tipoComprobante = enmTiposComprobantes.Factura;
                    break;
               case enmEntidades_Ventas.NotaCreditoVenta:
                    frm._tipoComprobante = enmTiposComprobantes.NotaCredito;
                    break;
               case enmEntidades_Ventas.NotaDebitoVenta:
                    frm._tipoComprobante = enmTiposComprobantes.NotaDebito;
                    break;
               case enmEntidades_Ventas.CotizacionVenta:
                    frm._tipoComprobante = enmTiposComprobantes.Cotizacion;
                    break;
               case enmEntidades_Ventas.Presupuesto:
                    frm._tipoComprobante = enmTiposComprobantes.Presupuesto;
                    break;
                default:
                    break;
            }

            frm.chkEsComprobanteElectronico.Checked = false;

            frm.buscarArticulosXCodigoAlfa = true;
            frm.imprimirCodigoAlfa = true;
            frm._esComprobanteVenta = true;


            frm.ColumnasAMostrarEnBusquedaArticulos = listaColEnBusq;
            frm.OpcionesDeBusquedaArticulos = listaOPBusq;
            frm.columnasAMostrarEnGrilla = columnasGrilla;

            //frm.OpcionesDeBusquedaArticulos = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda>();
            //frm.OpcionesDeBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.Articulo);
            //frm.OpcionesDeBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.CodigoAlfaNumerico);
            //frm.OpcionesDeBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.ListaPrecio);
            //frm.ColumnasAMostrarEnBusquedaArticulos = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna>();
            //frm.ColumnasAMostrarEnBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.CodigoAlfaNumerico);
            //frm.ColumnasAMostrarEnBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Articulo);
            //frm.ColumnasAMostrarEnBusquedaArticulos.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.PrecioVentaConIva);

            //frm.columnasAMostrarEnGrilla = new List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG>();
            //frm.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Codigo);
            //frm.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Descripcion);
            //frm.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Cantidad);
            //frm.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PorcentajeDescuento);
            //frm.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioConIva);
            //frm.columnasAMostrarEnGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalConIva);

            return frm;
        }
    }
}
