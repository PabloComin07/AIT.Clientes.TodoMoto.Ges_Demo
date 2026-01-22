using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AIT.Base.Presentacion.WIN;
using AIT.Common.Entidades.Comprobantes;
using AIT.Ventas.Impresion.Reportes;
using AIT.Ventas.Entidades;
using AIT.Base.Entidades;
using CrystalDecisions.CrystalReports.Engine;

namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN
{
    public class Impresion : AIT.Base.Presentacion.WIN.IImpresion_Ventas 
    {
        void IImpresion_Ventas.Imprimir_Canje_Puntos_Clientes()
        { }

        CrystalDecisions.CrystalReports.Engine.ReportDocument IImpresion_Ventas.ObtenerReporte_ResumenDeCuentas()
        {
            return null;
        }

        CrystalDecisions.CrystalReports.Engine.ReportDocument IImpresion_Ventas.ObtenerReporte_Comprobante(object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, AIT.Base.Entidades.enmModoImpresion eModoImpresionComprobante = Base.Entidades.enmModoImpresion.A4_Completa)
        {
            return null;
        }

        void IImpresion_Ventas.Imprimir_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, AIT.Base.Entidades.enmModoImpresion eModoImpresionComprobante = Base.Entidades.enmModoImpresion.A4_Completa)
        {
            CrystalDecisions.CrystalReports.Engine.ReportDocument presup;
            //rptCotizacion_A4 cotiz_A4 = null;
            //rptCotizacion_OyD cotiz_AyO = null;
            //rptFaNcNd_A_PreImpreso_OyD comprobanteA;
            //rptFaNcNd_B_PreImpreso_OyD comprobanteB;
            ComprobanteVenta CompVta = null;
            AIT.Ventas.Impresion.Reportes.frmOpcionesDeImpresion frm = null;
            bool imprimirMembrete = true;
            try
            {
                if (Comprobante != null)
                {
                    CompVta = (ComprobanteVenta)Comprobante;
                    //if (CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Presupuesto)
                    //{
                        frm = new frmOpcionesDeImpresion();
                        frm.ShowDialog(frmPadre);
                        if (frm.Ok)
                        {
                            if (TextoOpcional.Trim().Length == 0)
                            {
                                TextoOpcional = frm.TextoOpcional;
                            }
                            if (Transporte.Trim().Length == 0)
                            {
                                Transporte = frm.Transporte;
                            }
                            if (Telefono.Trim().Length == 0)
                            {
                                Telefono = frm.TextoTelefono;
                            }
                            if (Confecciono.Trim().Length == 0)
                            {
                                Confecciono = frm.Confecciono;
                            }
                            imprimirMembrete = frm.ImprimeMembrete;
                        }
                        presup = GenerarReportePresupuesto(CompVta, imprimirMembrete, Confecciono, Transporte, Telefono, TextoOpcional, imprimirCodigoAlfa);
                        if (presup != null)
                        {
                            UI_WIN.ImprimirReporte(frmPadre, presup, 1);
                        }
                    //}
                    //else if (CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Cotizacion || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.CotizacionCredito || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.CotizacionDebito)
                    //{
                    //    frm = new frmOpcionesDeImpresion();
                    //    frm.ShowDialog(frmPadre);
                    //    if (frm.Ok)
                    //    {
                    //        if (TextoOpcional.Trim().Length == 0)
                    //        {
                    //            TextoOpcional = frm.TextoOpcional;
                    //        }
                    //        if (Transporte.Trim().Length == 0)
                    //        {
                    //            Transporte = frm.Transporte;
                    //        }
                    //        if (Telefono.Trim().Length == 0)
                    //        {
                    //            Telefono = frm.TextoTelefono;
                    //        }
                    //        if (Confecciono.Trim().Length == 0)
                    //        {
                    //            Confecciono = frm.Confecciono;
                    //        }
                    //        imprimirMembrete = frm.ImprimeMembrete;
                    //    }
                    //    if (CompVta.listaItems.Count > 15)
                    //    {
                    //        cotiz_A4 = GenerarReporte_Cotizacion_A4(CompVta, imprimirMembrete, Confecciono, Transporte, Telefono, TextoOpcional);
                    //        if (cotiz_A4 != null)
                    //        {
                    //            UI_WIN.ImprimirReporte(frmPadre, cotiz_A4, 1);
                    //        }
                    //    }
                    //    else
                    //    {
                    //        cotiz_AyO = GenerarReporte_Cotizacion_OYD (CompVta, imprimirMembrete, Confecciono, Transporte, Telefono, TextoOpcional);
                    //        if (cotiz_AyO != null)
                    //        {
                    //            UI_WIN.ImprimirReporte(frmPadre, cotiz_AyO, 1);
                    //        }
                    //    }
                        
                    //}
                    //else if (CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Factura || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaCredito || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaDebito)
                    //{
                    //    if (CompVta.compGral.Letra.ToString() == "A")
                    //    {
                    //        comprobanteA = GenerarReporteComprobante_A(CompVta, true, Confecciono, Transporte, Telefono, TextoOpcional);
                    //        if (comprobanteA != null)
                    //        {
                    //            UI_WIN.ImprimirReporte(frmPadre, comprobanteA, 1);
                    //        }
                    //    }
                    //    else
                    //    {
                    //        comprobanteB = GenerarReporteComprobante_B(CompVta, true, Confecciono, Transporte, Telefono, TextoOpcional);
                    //        if (comprobanteB != null)
                    //        {
                    //            UI_WIN.ImprimirReporte(frmPadre, comprobanteB, 1);
                    //        }
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        void IImpresion_Ventas.VistaPrevia_Comprobante(Form frmPadre, object Comprobante, string Confecciono, string Transporte, string Telefono, string TextoOpcional, bool imprimirCodigoAlfa, AIT.Base.Entidades.enmModoImpresion eModoImpresionComprobante = Base.Entidades.enmModoImpresion.A4_Completa)
        {
            CrystalDecisions.CrystalReports.Engine.ReportDocument presup;
            //rptFaNcNd_A_PreImpreso_OyD comprobanteA;
            //rptFaNcNd_B_PreImpreso_OyD comprobanteB;
            ComprobanteVenta CompVta = null;
            AIT.Ventas.Impresion.Reportes.frmOpcionesDeImpresion frm = null;
            bool imprimirMembrete = true;
            try
            {
                if (Comprobante != null)
                {
                    CompVta = (ComprobanteVenta)Comprobante;
                    
                        //if (CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Presupuesto)
                        //{
                            frm = new frmOpcionesDeImpresion();
                            frm.ShowDialog(frmPadre);
                            if (frm.Ok)
                            {
                                if (TextoOpcional.Trim().Length == 0)
                                {
                                    TextoOpcional = frm.TextoOpcional;
                                }
                                if (Transporte.Trim().Length == 0)
                                {
                                    Transporte = frm.Transporte;
                                }
                                if (Telefono.Trim().Length == 0)
                                {
                                    Telefono = frm.TextoTelefono;
                                }
                                if (Confecciono.Trim().Length == 0)
                                {
                                    Confecciono = frm.Confecciono;
                                }
                                imprimirMembrete = frm.ImprimeMembrete;
                            }
                            presup = GenerarReportePresupuesto(CompVta, imprimirMembrete, Confecciono, Transporte, Telefono, TextoOpcional, imprimirCodigoAlfa);
                            if (presup != null)
                            {
                                UI_WIN.VistaPreviaImpresion(frmPadre, presup);
                            }
                        //}
                        //else if (CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Cotizacion || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.CotizacionCredito || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.CotizacionDebito)
                        //{
                        //    frm = new frmOpcionesDeImpresion();
                        //    frm.ShowDialog(frmPadre);
                        //    if (frm.Ok)
                        //    {
                        //        if (TextoOpcional.Trim().Length == 0)
                        //        {
                        //            TextoOpcional = frm.TextoOpcional;
                        //        }
                        //        if (Transporte.Trim().Length == 0)
                        //        {
                        //            Transporte = frm.Transporte;
                        //        }
                        //        if (Telefono.Trim().Length == 0)
                        //        {
                        //            Telefono = frm.TextoTelefono;
                        //        }
                        //        if (Confecciono.Trim().Length == 0)
                        //        {
                        //            Confecciono = frm.Confecciono;
                        //        }
                        //        imprimirMembrete = frm.ImprimeMembrete;
                        //    }
                        //    presup = GenerarReportePresupuesto(CompVta, imprimirMembrete, Confecciono, Transporte, Telefono, TextoOpcional, imprimirCodigoAlfa);
                        //    if (presup != null)
                        //    {
                        //        UI_WIN.VistaPreviaImpresion(frmPadre, presup);
                        //    }
                        //}
                        //else if (CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Factura || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaCredito || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaDebito)
                        //{
                        //    if (CompVta.compGral.Letra.ToString() == "A")
                        //    {
                        //        comprobanteA = GenerarReporteComprobante_A(CompVta, imprimirMembrete, Confecciono, Transporte, Telefono, TextoOpcional);
                        //        if (comprobanteA != null)
                        //        {
                        //            UI_WIN.VistaPreviaImpresion(frmPadre, comprobanteA);
                        //        }
                        //    }
                        //    else
                        //    {
                        //        comprobanteB = GenerarReporteComprobante_B(CompVta, imprimirMembrete, Confecciono, Transporte, Telefono, TextoOpcional);
                        //        if (comprobanteB != null)
                        //        {
                        //            UI_WIN.VistaPreviaImpresion(frmPadre, comprobanteB);
                        //        }
                        //    }
                        //}
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message , "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public CrystalDecisions.CrystalReports.Engine.ReportDocument GenerarReportePresupuesto(ComprobanteVenta Comprobante, bool imprimirMembrete, string confecciono, string transporte, string vendedor, string cantBultos, bool imprimirCodigoAlfa)
        {
            string tituloRep = "";
            //AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.rptPresupuesto reporte = null;
            CrystalDecisions.CrystalReports.Engine.ReportDocument reporte = null;
            try
            {
                AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.Impresion_Presupuesto impresionComp;
                int cantLineas = 0;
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
                    }
                    else if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaCredito)
                    {
                        tituloRep = "Nota Crédito";
                    }
                    else if (Comprobante.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaDebito)
                    {
                        tituloRep = "Nota Débito";
                    }
                    else
                    {
                        tituloRep = "Cotización";
                    }
                    reporte = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.rptPresupuesto();
                    impresionComp = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.Impresion_Presupuesto(tituloRep, 250, 0, 250, 0, Comprobante, imprimirCodigoAlfa);
                    cantLineas = AIT.Base.Entidades.Negocio.CantLineasComprobantes_B();
                    if (Comprobante.compGral.Letra == 'A')
                    {
                        cantLineas = AIT.Base.Entidades.Negocio.CantLineasComprobantes_A();
                    }

                    reporte = impresionComp.ObtenerPresupuesto(cantLineas, imprimirMembrete, confecciono, transporte, vendedor, cantBultos);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            return reporte;
        }

        public rptFaNcNd_B_PreImpreso_OyD GenerarReporteComprobante_B(ComprobanteVenta Comprobante, bool imprimirMembrete, string confecciono, string transporte, string vendedor, string cantBultos)
        {
            rptFaNcNd_B_PreImpreso_OyD reporte = null;
            try
            {
                Impresion_FaNcNd impresionComp;

                if (Comprobante != null)
                {
                    reporte = new rptFaNcNd_B_PreImpreso_OyD();
                    impresionComp = new Impresion_FaNcNd(360, 0, 100, 0, Comprobante, false);
                    reporte = impresionComp.ObtenerReporte_B_PreImpreso_OyD(AIT.Base.Entidades.Negocio.CantLineasComprobantes_A());
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            return reporte;
        }

        public rptFaNcNd_A_PreImpreso_OyD GenerarReporteComprobante_A(ComprobanteVenta Comprobante, bool imprimirMembrete, string confecciono, string transporte, string telefono, string textoOpcional)
        {
            rptFaNcNd_A_PreImpreso_OyD reporte = null;
            try
            {
                Impresion_FaNcNd impresionComp;

                if (Comprobante != null)
                {
                    
                    reporte = new rptFaNcNd_A_PreImpreso_OyD();
                    impresionComp = new Impresion_FaNcNd(360, 0, 100, 0, Comprobante, false);
                    reporte = impresionComp.ObtenerReporte_A_PreImpreso_OyD(AIT.Base.Entidades.Negocio.CantLineasComprobantes_A());
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            return reporte;
        }

        public rptCotizacion_A4 GenerarReporte_Cotizacion_A4(ComprobanteVenta Comprobante, bool imprimirMembrete, string confecciono, string transporte, string telefono, string textoOpcional)
        {
            rptCotizacion_A4 reporte = null;
            try
            {
                Impresion_Cotizacion impresionComp;

                if (Comprobante != null)
                {

                    reporte = new rptCotizacion_A4();
                    impresionComp = new Impresion_Cotizacion(360, 0, 100, 0, Comprobante, false);
                    reporte = impresionComp.ObtenerCotizacion_A4(AIT.Base.Entidades.Negocio.CantLineasComprobantes_A());
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            return reporte;
        }

        public rptCotizacion_OyD GenerarReporte_Cotizacion_OYD(ComprobanteVenta Comprobante, bool imprimirMembrete, string confecciono, string transporte, string telefono, string textoOpcional)
        {
            rptCotizacion_OyD reporte = null;
            try
            {
                Impresion_Cotizacion impresionComp;

                if (Comprobante != null)
                {
                    reporte = new rptCotizacion_OyD();
                    impresionComp = new Impresion_Cotizacion(360, 0, 100, 0, Comprobante, false);
                    reporte = impresionComp.ObtenerCotizacion_OYD(15, "Nota Pedido");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            return reporte;
        }

        void IImpresion_Ventas.Imprimir_ResumenDeCuentas()
        {
        
        }

        void IImpresion_Ventas.VistaPrevia_ResumenDeCuentas()
        { 
        
        }

        void IImpresion_Ventas.Imprimir_ListadoClientes()
        { 
        
        }

        void IImpresion_Ventas.VistaPrevia_ListadoClientes()
        { 
        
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
