using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AIT.Base.Presentacion.WIN;
using AIT.Common.Entidades.Comprobantes;

namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas
{
    public partial class frmListadoComprobantes : AIT.Ventas.Presentacion.WIN.frmListadoComprobantes 
    {
        public frmListadoComprobantes()
        {
            InitializeComponent();
        }

        private void frmListadoComprobantes_Load(object sender, EventArgs e)
        {
            this.btnFacturar.Visible = false;
        }

        

        public override void MostrarComrobante(int codigoTipoComprobate, int idComprobante)
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.frmComprobante frm = null;
            object objetoComp = null;
            switch (codigoTipoComprobate)
            {
                case (int)enmTiposComprobantes.Cotizacion:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.CotizacionVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
                    Mostrar_Formulario_Comprobante(frm, objetoComp);
                    frm.chkEsComprobanteElectronico.Checked = false;
                    break;
                case (int)enmTiposComprobantes.CotizacionCredito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.CotizacionNCreditoVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
                    Mostrar_Formulario_Comprobante(frm, objetoComp);
                    frm.chkEsComprobanteElectronico.Checked = false;
                    break;
                case (int)enmTiposComprobantes.CotizacionDebito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.CotizacionNDebitoVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
                    Mostrar_Formulario_Comprobante(frm, objetoComp);
                    frm.chkEsComprobanteElectronico.Checked = false;
                    break;
                case (int)enmTiposComprobantes.Factura:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.FacturaVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
                    Mostrar_Formulario_Comprobante(frm, objetoComp);
                    frm.chkEsComprobanteElectronico.Checked = false;
                    break;
                case (int)enmTiposComprobantes.NotaCredito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.NotaCreditoVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
                    Mostrar_Formulario_Comprobante(frm, objetoComp);
                    frm.chkEsComprobanteElectronico.Checked = false;
                    break;
                case (int)enmTiposComprobantes.NotaDebito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.NotaDebitoVenta, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
                    Mostrar_Formulario_Comprobante(frm, objetoComp);
                    frm.chkEsComprobanteElectronico.Checked = false;
                    break;
                case (int)enmTiposComprobantes.Presupuesto:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Ventas.Fa_Nc_Nd_Pr_Np_Controller.GetInstance(AIT.Ventas.Entidades.enmEntidades_Ventas.Presupuesto, this.listaOPBusq, this.listaColEnBusq, this.columnasGrilla);
                    Mostrar_Formulario_Comprobante(frm, objetoComp);
                    frm.chkEsComprobanteElectronico.Checked = false;
                    break;
                default:
                    base.MostrarComrobante(codigoTipoComprobate, idComprobante);
                    break;
            }
        }
    }
}
