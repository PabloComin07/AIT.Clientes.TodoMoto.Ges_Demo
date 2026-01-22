using AIT.Base.Entidades;
using AIT.Base.Presentacion.WIN;
using AIT.Common.Entidades.Comprobantes;
using AIT.Ventas.Entidades;
using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN
{
    public class ImpresionTicket : AIT.Base.Presentacion.WIN.IImpresion_Ventas
    {
        void IImpresion_Ventas.Imprimir_Canje_Puntos_Clientes()
        {
            throw new NotImplementedException();
        }

        void IImpresion_Ventas.Imprimir_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, enmModoImpresion eModoImpresionComprobante)
        {
            Imprimir_Comprobante(frmPadre, Comprobante, Confecciono, Transporte, Telefono, TextoOpcional, imprimirCodigoAlfa, eModoImpresionComprobante);
        }

        public virtual void Imprimir_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, AIT.Base.Entidades.enmModoImpresion eModoImpresionComprobante = Base.Entidades.enmModoImpresion.A4_Completa)
        {
            CrystalDecisions.CrystalReports.Engine.ReportDocument presup;
            ComprobanteVenta CompVta = null;
            AIT.Ventas.Impresion.Reportes.frmOpcionesDeImpresion frm = null;
            bool imprimirMembrete = true;
            try
            {
                if (Comprobante != null)
                {
                    CompVta = (ComprobanteVenta)Comprobante;
                    //frm = new frmOpcionesDeImpresion();
                    //frm.ShowDialog(frmPadre);
                    //if (frm.Ok)
                    //{
                    //    if (TextoOpcional.Trim().Length == 0)
                    //    {
                    //        TextoOpcional = frm.TextoOpcional;
                    //    }
                    //    if (Transporte.Trim().Length == 0)
                    //    {
                    //        Transporte = frm.Transporte;
                    //    }
                    //    if (Telefono.Trim().Length == 0)
                    //    {
                    //        Telefono = frm.TextoTelefono;
                    //    }
                    //    if (Confecciono.Trim().Length == 0)
                    //    {
                    //        Confecciono = frm.Confecciono;
                    //    }
                    //    imprimirMembrete = frm.ImprimeMembrete;
                    //}
                    presup = GenerarReporteComprobante(CompVta);
                    if (presup != null)
                    {
                        UI_WIN.ImprimirReporte(frmPadre, presup, 1);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }


        void IImpresion_Ventas.Imprimir_ListadoClientes()
        {
            throw new NotImplementedException();
        }

        void IImpresion_Ventas.Imprimir_ResumenDeCuentas()
        {
            throw new NotImplementedException();
        }

        ReportDocument IImpresion_Ventas.ObtenerReporte_Comprobante(object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, enmModoImpresion eModoImpresionComprobante)
        {
            return GenerarReporteComprobante((ComprobanteVenta)Comprobante);
        }
        public CrystalDecisions.CrystalReports.Engine.ReportDocument GenerarReporteComprobante(ComprobanteVenta Comprobante)
        {
            string tituloRep = "";
            CrystalDecisions.CrystalReports.Engine.ReportDocument reporte = null;
            try
            {
                if (Comprobante != null)
                {
                    if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Presupuesto)
                    {
                        tituloRep = "Presupuesto";
                    }
                    else if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.CotizacionCredito || Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaCredito)
                    {
                        tituloRep = "Cotización - NC";
                    }
                    else if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.CotizacionDebito || Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaDebito)
                    {
                        tituloRep = "Cotización - ND";
                    }
                    else if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Factura)
                    {
                        tituloRep = "Cotización";
                        Comprobante.compGral.codigoTipoComprobante = (int)enmTiposComprobantes.Cotizacion;
                    }
                    else if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaCredito)
                    {
                        tituloRep = "Devolución";
                        Comprobante.compGral.codigoTipoComprobante = (int)enmTiposComprobantes.CotizacionCredito;
                    }
                    else if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaDebito)
                    {
                        tituloRep = "Cotización";
                        Comprobante.compGral.codigoTipoComprobante = (int)enmTiposComprobantes.CotizacionDebito;
                    }
                    else
                    {
                        tituloRep = "Cotización";
                        Comprobante.compGral.codigoTipoComprobante = (int)enmTiposComprobantes.Cotizacion;
                    }

                    reporte = AIT.Ventas.Impresion.Reportes.CompElectronicos.ImpresionComprobante.ObtenerReporteComprobante(Comprobante);//, AIT.Base.Entidades.enmModoImpresion.Ticket_Ancho_80);
                    
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            return reporte;
        }
        ReportDocument IImpresion_Ventas.ObtenerReporte_ResumenDeCuentas()
        {
            throw new NotImplementedException();
        }

        void IImpresion_Ventas.VistaPrevia_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, enmModoImpresion eModoImpresionComprobante)
        {
            VistaPrevia_Comprobante(frmPadre, Comprobante, Confecciono, Transporte, Telefono, TextoOpcional, imprimirCodigoAlfa, eModoImpresionComprobante);
        }
        public virtual void VistaPrevia_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, AIT.Base.Entidades.enmModoImpresion eModoImpresionComprobante = Base.Entidades.enmModoImpresion.A4_Completa)
        {
            CrystalDecisions.CrystalReports.Engine.ReportDocument presup;
            ComprobanteVenta CompVta = null;
            AIT.Ventas.Impresion.Reportes.frmOpcionesDeImpresion frm = null;
            bool imprimirMembrete = true;
            try
            {
                if (Comprobante != null)
                {
                    CompVta = (ComprobanteVenta)Comprobante;
                    //frm = new frmOpcionesDeImpresion();
                    //frm.ShowDialog(frmPadre);
                    //if (frm.Ok)
                    //{
                    //    if (TextoOpcional.Trim().Length == 0)
                    //    {
                    //        TextoOpcional = frm.TextoOpcional;
                    //    }
                    //    if (Transporte.Trim().Length == 0)
                    //    {
                    //        Transporte = frm.Transporte;
                    //    }
                    //    if (Telefono.Trim().Length == 0)
                    //    {
                    //        Telefono = frm.TextoTelefono;
                    //    }
                    //    if (Confecciono.Trim().Length == 0)
                    //    {
                    //        Confecciono = frm.Confecciono;
                    //    }
                    //    imprimirMembrete = frm.ImprimeMembrete;
                    //}
                    presup = GenerarReporteComprobante(CompVta);
                    if (presup != null)
                    {
                        UI_WIN.VistaPreviaImpresion(frmPadre, presup);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        void IImpresion_Ventas.VistaPrevia_ListadoClientes()
        {
            throw new NotImplementedException();
        }

        void IImpresion_Ventas.VistaPrevia_ResumenDeCuentas()
        {
            throw new NotImplementedException();
        }

        void IImpresion_Ventas.Imprimir_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, int tipoCodigoArticuloAImprimir, bool imprimirMembrete, enmModoImpresion eModoImpresionComprobante)
        {
            throw new NotImplementedException();
        }

        ReportDocument IImpresion_Ventas.ObtenerReporte_Comprobante(object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, int tipoCodigoArticuloAImprimir, bool imprimirMembrete, enmModoImpresion eModoImpresionComprobante)
        {
            throw new NotImplementedException();
        }

        void IImpresion_Ventas.VistaPrevia_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, int tipoCodigoArticuloAImprimir, bool imprimirMembrete, enmModoImpresion eModoImpresionComprobante)
        {
            throw new NotImplementedException();
        }
    }
}
