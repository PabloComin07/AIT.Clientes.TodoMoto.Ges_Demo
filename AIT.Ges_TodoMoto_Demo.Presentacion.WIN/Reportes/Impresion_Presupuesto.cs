using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using AIT.Ventas.Entidades;
using AIT.Common.Entidades.CGral;
using AIT.Base.Framework;


namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes
{
    public class Impresion_Presupuesto
    {
        private ComprobanteVenta _compVenta;
        private CrystalDecisions.Shared.PageMargins _Margenes;
        private bool imprimirCodigoAlfanumerico = false;
        private string TituloTipoComprobante = "Presupuesto";

        public Impresion_Presupuesto(int MargenIzquierdo, int MargenDerecho, int MargenSuperior, int MargenInferior, ComprobanteVenta compVenta, bool imprimirCodigoAlfa)
        {
            _compVenta = compVenta;
            _Margenes = new CrystalDecisions.Shared.PageMargins(MargenIzquierdo, MargenSuperior, MargenDerecho, MargenInferior);
            imprimirCodigoAlfanumerico = imprimirCodigoAlfa;
        }

        public Impresion_Presupuesto(string tituloTipoComprobante, int MargenIzquierdo, int MargenDerecho, int MargenSuperior, int MargenInferior, ComprobanteVenta compVenta, bool imprimirCodigoAlfa)
        {
            _compVenta = compVenta;
            TituloTipoComprobante = tituloTipoComprobante;
            _Margenes = new CrystalDecisions.Shared.PageMargins(MargenIzquierdo, MargenSuperior, MargenDerecho, MargenInferior);
            imprimirCodigoAlfanumerico = imprimirCodigoAlfa;
        }

        public virtual CrystalDecisions.CrystalReports.Engine.ReportDocument ObtenerPresupuesto(int CantLineasComprobante, bool imprimirMembrete, string Confecciono, string Transporte, string telefono, string CantBultos)
        {
            AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.dsVentas ds = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.dsVentas();
            //AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.rptPresupuesto rp = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.rptPresupuesto();
            //AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.rptPresupuestoConIVA rpA = null;
            CrystalDecisions.CrystalReports.Engine.ReportDocument rp = null;
            string precioUnitario = "";
            AIT.Common.Presentacion.Procesos.CGral.PODatosEmpresa _PODatosEmpresa = null;
            try
            {
                AIT.Base.Entidades.Negocio.DatosEmpresa = new Base.Entidades.CGral.DatosEmpresa();
                if (this._compVenta.compGral.Letra.ToString().ToUpper() == "A" || (this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto && this._compVenta.Cliente.categoriaFiscal.CodigoCategoria == (int)enmCategoriasFiscales.ResponsableInscripto))
                {
                    rp = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.rptPresupuestoConIVA();
                }
                else
                {
                    rp = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Reportes.rptPresupuesto();                    
                }
                ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtTitulo"]).Text = TituloTipoComprobante;
                ((TextObject)rp.ReportDefinition.Sections[4].ReportObjects["txtCantBultos"]).Text = CantBultos;

                if (this._compVenta.Vendedor != null && this._compVenta.Vendedor.nombreVendedor != null)
                {
                    ((TextObject)rp.ReportDefinition.Sections[4].ReportObjects["txtVendedor"]).Text = this._compVenta.Vendedor.nombreVendedor;    
                }
                
                if (Confecciono.Trim().Length > 0)
                {
                    ((TextObject)rp.ReportDefinition.Sections[4].ReportObjects["txtConfecciono"]).Text = Confecciono;
                }
                if (Transporte.Trim().Length > 0)
                {
                    ((TextObject)rp.ReportDefinition.Sections[4].ReportObjects["txtTransporte"]).Text = Transporte;
                    if (telefono.Trim().Length > 0)
                    {
                        ((TextObject)rp.ReportDefinition.Sections[4].ReportObjects["txtTransporte"]).Text += "  Tel: " + telefono;
                    }
                }
                if (Transporte.Trim().Length == 0 && telefono.Trim().Length > 0)
                {
                    ((TextObject)rp.ReportDefinition.Sections[4].ReportObjects["txtTransporte"]).Text = telefono;
                }
                ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtNombreEmpresa"]).Text = "";
                ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtDireccion"]).Text = "";
                ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtActividadEmpresa"]).Text = "";
                ((PictureObject)rp.ReportDefinition.Sections[1].ReportObjects["picLogo"]).Height = 0;
                ((PictureObject)rp.ReportDefinition.Sections[1].ReportObjects["picLogo"]).Width = 0;
                if (imprimirMembrete)
                {
                    if (_PODatosEmpresa==null)
                    {
                        _PODatosEmpresa = new Common.Presentacion.Procesos.CGral.PODatosEmpresa();
                    }
                    AIT.Base.Entidades.Negocio.DatosEmpresa = _PODatosEmpresa.ObtenerDatosEmpresa(AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    ((PictureObject)rp.ReportDefinition.Sections[1].ReportObjects["picLogo"]).Height = 960;
                    ((PictureObject)rp.ReportDefinition.Sections[1].ReportObjects["picLogo"]).Width = 960;
                    ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtNombreEmpresa"]).Text = AIT.Base.Entidades.Negocio.DatosEmpresa.actividadEmpresa;
                    ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtDireccion"]).Text = "";// "Dir: " + AIT.Base.Entidades.Negocio.sucursalActual.domicilioSucursal;
                    //if (AIT.Base.Entidades.Negocio.sucursalActual.nombreLocalidadSucursal.Trim().Length > 0)
                    //{
                    //    ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtDireccion"]).Text += " - " + AIT.Base.Entidades.Negocio.sucursalActual.nombreLocalidadSucursal;
                    //}
                    //((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtDireccion"]).Text += Environment.NewLine + "  Tel: " + AIT.Base.Entidades.Negocio.sucursalActual.telefonoSucursal;
                    //((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtDireccion"]).Text += Environment.NewLine + "  Email: " + AIT.Base.Entidades.Negocio.sucursalActual.emailSucursal;
                    ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtActividadEmpresa"]).Text = AIT.Base.Entidades.Negocio.DatosEmpresa.telefonoEmpresa;
                    ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtDireccion"]).Text = AIT.Base.Entidades.Negocio.DatosEmpresa.emailEmpresa;
                }
                if (this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Factura || this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.NotaCredito || this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.NotaDebito)
                {
                    ((TextObject)rp.ReportDefinition.Sections[2].ReportObjects["txtSubTitulo"]).Text = "";
                }

                System.Data.DataRow fila;

                fila = ds.Tables["ComprobanteVenta"].NewRow();
                fila["idComp"] = this._compVenta.compGral.idComprobante;
                fila["RazonSocial"] = this._compVenta.Cliente.razonSocial + " ";
                if (this._compVenta.Cliente.domicilio.Direccion.Trim().Length == 0)
                {
                    fila["Direccion"] = "CALLE S/N";
                }
                else
                {
                    fila["Direccion"] = this._compVenta.Cliente.domicilio.Direccion;
                }
                if (this._compVenta.Cliente.domicilio.localidad.NombreLocalidad.Trim().Length == 0)
                {
                    fila["Localidad"] = "SIN ESP.";
                }
                else
                {
                    fila["Localidad"] = this._compVenta.Cliente.domicilio.localidad.NombreLocalidad;
                }
                if (this._compVenta.Cliente.domicilio.localidad.Provincia.AbreviacionProvincia.Trim().Length > 0)
                {
                    fila["Localidad"] += " (" + this._compVenta.Cliente.domicilio.localidad.Provincia.AbreviacionProvincia + ")";
                }
                fila["CategoriaFiscal"] = this._compVenta.Cliente.categoriaFiscal.AbreviacionCategoria + " ";
                fila["Cuit"] = this._compVenta.Cliente.nroCuit + " ";
                fila["Fecha"] = this._compVenta.compGral.FechaComprobante.ToShortDateString();
                if (this._compVenta.fechaVencimiento > DateTime.Parse("01/01/2015"))
                {
                    fila["FechaVto"] = this._compVenta.fechaVencimiento.ToShortDateString();        
                }
                fila["Letra"] = this._compVenta.compGral.Letra.ToString();
                //if (this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto)
                //{
                //    fila["Letra"] = "X";
                //}
                
                fila["PuntoVenta"] = string.Format("{0:D4}", this._compVenta.compGral.PuntoVenta);
                fila["NroComprobante"] = string.Format("{0:D8}", this._compVenta.compGral.NroComprobante);
                fila["TotalIva"] = this._compVenta.MontoTotalIVA.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                fila["TotalOtrosImpuestos"] = this._compVenta.MontoTotalOtrosImp.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                fila["Total"] = this._compVenta.MontoTotal.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                fila["PorcentajeDto"] = this._compVenta.PorcentajeDescuento.ToString("N2");
                decimal subTot = 0;
                //if (this._compVenta.compGral.Letra == 'A' || this._compVenta.compGral.Letra == 'a')
                //{
                //    fila["TotalNeto"] = (this._compVenta.SubTotalNeto - this._compVenta.MontoDescuentoSinIva + this._compVenta.MontoFlete).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                //}
                //else
                //{
                //    fila["TotalNeto"] = subTot.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);//(this._compVenta.SubTotalNeto + this._compVenta.MontoTotalIVA - this._compVenta.MontoDescuentoConIva).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);    
                //}
                foreach (var item in this._compVenta.listaItems)
                {
                    if (this._compVenta.compGral.Letra.ToString().ToUpper() == "A" || (this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto && this._compVenta.Cliente.categoriaFiscal.CodigoCategoria == (int)enmCategoriasFiscales.ResponsableInscripto))
                    {
                        subTot += FuncionesComunes.ConvertirValorADecimal(item.SubTotalSinIva, AIT.Base.Entidades.Negocio.CantidadDecimalesDetalle());
                    }
                    else
                    {
                        subTot += FuncionesComunes.ConvertirValorADecimal(item.SubTotal, AIT.Base.Entidades.Negocio.CantidadDecimalesDetalle());
                    }
                }
                fila["TotalNeto"] = subTot.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);

                fila["TotalDto"] = "$ 0,00";
                if (this._compVenta.PorcentajeDescuento > 0)
                {
                    fila["TotalDto"] = ((subTot * this._compVenta.PorcentajeDescuento / 100) * -1).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                    //if (this._compVenta.compGral.Letra.ToString().ToUpper() == "A" || (this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto))
                    //{
                    //    fila["TotalDto"] = (this._compVenta.MontoDescuentoSinIva * -1).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                    //}
                    //else
                    //{
                    //    fila["TotalDto"] = (this._compVenta.MontoDescuentoConIva * -1).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                    //}
                }
                
                
                fila["CondVenta"] = "Cuenta Corriente";
                if (this._compVenta.esVentaContado)
                {
                    fila["CondVenta"] = "Contado";
                }
                fila["MontoTotalComoTexto"] = "Son: " + FuncionesComunes.ConvertirMontoATexto(this._compVenta.MontoTotal, "Pesos").ToUpper();
                ds.Tables["ComprobanteVenta"].Rows.Add(fila);

                int cantLineas = 0;
                int idComp = 0;
                int nroItem = 0;
                decimal subTotal = 0;
                decimal cantidad = 0;

                
                //-----Cuento las lineas que no estan en blanco-----------
                int j = 0;
                foreach (ItemComprobanteVenta item in this._compVenta.listaItems)
                {
                    if (item.DescripcionArticulo.Trim().Length > 0)
                    {
                        j++;
                    }    
                }
                //------------------------------------------

                foreach (ItemComprobanteVenta item in this._compVenta.listaItems)
                {
                    if (item.DescripcionArticulo.Trim().Length > 0)
                    {
                        if (item.DescripcionArticulo == "**Escolta-07**")
                        {
                            item.DescripcionArticulo = "  ";
                        }
                        fila = ds.Tables["DetalleComprobante"].NewRow();
                        fila["idComp"] = this._compVenta.compGral.idComprobante;
                        idComp = this._compVenta.compGral.idComprobante;
                        fila["nroItem"] = nroItem;
                        cantidad = (FuncionesComunes.ConvertirValorADecimal(item.Cantidad, eLugaresDecimales.DosDecimales));
                        fila["Cantidad"] = (FuncionesComunes.ConvertirValorADecimal(item.Cantidad, eLugaresDecimales.DosDecimales)).ToString("N2");
                        if (FuncionesComunes.ConvertirValorADecimal(item.Cantidad, eLugaresDecimales.DosDecimales)== 0)
                        {
                            fila["Cantidad"] = " ";
                        }
                        if (AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos)
                        {
                            fila["Codigo"] = item.CodigoAlfaNumerico;
                        }
                        else
                        {
                            fila["Codigo"] = item.CodigoArticulo;
                        }
                        fila["Descripcion"] = item.DescripcionArticulo;
                        //if (this._compVenta.compGral.Letra == 'A')
                        //{
                        //    fila["PrecioUnitario"] = item.PrecioVentaSinIva.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                        //    if (item.PrecioVentaSinIva == 0)
                        //    {
                        //        fila["PrecioUnitario"] = " ";
                        //    }
                        //    subTotal = decimal.Parse(item.SubTotalSinIva);
                        //    fila["SubTotal"] = subTotal.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp); //subTotal.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                        //    if (subTotal == 0)
                        //    {
                        //        fila["SubTotal"] = " ";
                        //    }
                        //}
                        //else
                        //{
                            precioUnitario = FuncionesComunes.ConvertirValorADecimal(item.PrecioUnitario, AIT.Base.Entidades.Negocio.sucursalActual.CantidadDecimalesDetalle).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);//FuncionesComunes.ConvertirValorADecimal(item.PrecioUnitario, eLugaresDecimales.DosDecimales).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                            if (this._compVenta.compGral.Letra.ToString().ToUpper() == "A" || (this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto && this._compVenta.Cliente.categoriaFiscal.CodigoCategoria == (int)enmCategoriasFiscales.ResponsableInscripto))
                            {
                                precioUnitario = decimal.Round(item.PrecioVentaSinIva, AIT.Base.Entidades.Negocio.sucursalActual.CantidadDecimalesDetalle).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);//FuncionesComunes.ConvertirValorADecimal(item.PrecioUnitario, eLugaresDecimales.DosDecimales).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                            }
                            if (item.PrecioVentaConIva == 0)
                            {
                                precioUnitario = " ";
                            }
                    
                            fila["PrecioUnitario"] = precioUnitario;

                            subTotal = decimal.Parse(item.SubTotal);
                            if (this._compVenta.compGral.Letra.ToString().ToUpper() == "A" || (this._compVenta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Presupuesto && this._compVenta.Cliente.categoriaFiscal.CodigoCategoria == (int)enmCategoriasFiscales.ResponsableInscripto))
                            {
                                subTotal = decimal.Parse(item.SubTotalSinIva);
                            }
                            fila["SubTotal"] = subTotal.ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);//FuncionesComunes.ConvertirValorADecimal(item.SubTotal, eLugaresDecimales.DosDecimales).ToString(AIT.Base.Entidades.Negocio.sucursalActual.FormatoMoneda_CSharp);
                            if (subTotal == 0)
                            {
                                fila["SubTotal"] = " ";
                            }
                        //}


                        fila["PorcentajeIva"] = item.AlicuotaIva.ToString("N2");
                        if (item.AlicuotaIva == 0)
                        {
                            fila["PorcentajeIva"] = " ";
                        }
                        fila["PorcentajeDtoItem"] = item.PorcentajeDescuento;
                        if (FuncionesComunes.ConvertirValorADecimal(item.PorcentajeDescuento,eLugaresDecimales.DosDecimales) == 0)
                        {
                            fila["PorcentajeDtoItem"] = " ";
                        }

                        ds.Tables["DetalleComprobante"].Rows.Add(fila);
                        nroItem++;
                        cantLineas++;
                    }
                }

                int restoItems = 0;
                int vuelta = 0;
                int itemsXPag = 49;
                if (cantLineas<49)
                {
                    restoItems = itemsXPag - cantLineas;
                    while (restoItems > 0)
                    {
                        nroItem++;
                        fila = ds.Tables["DetalleComprobante"].NewRow();
                        fila["idComp"] = idComp;
                        fila["nroItem"] = nroItem;
                        fila["Cantidad"] = " ";
                        fila["Codigo"] = " ";
                        fila["Descripcion"] = "";
                        fila["PrecioUnitario"] = " ";
                        fila["PorcentajeIva"] = " ";
                        fila["PorcentajeDtoItem"] = " ";
                        fila["SubTotal"] = " ";

                        ds.Tables["DetalleComprobante"].Rows.Add(fila);
                        restoItems--;
                    }
                }
                else
                {
                    itemsXPag = 52;
                    restoItems = cantLineas;
                    while (restoItems > itemsXPag)
                    {
                        if (vuelta==0)
                        {
                            restoItems -= 49;    
                        }
                        else
                        {
                            restoItems -= 52;
                        }
                    }
                    while (restoItems <= itemsXPag)
                    {
                        nroItem++;
                        fila = ds.Tables["DetalleComprobante"].NewRow();
                        fila["idComp"] = idComp;
                        fila["nroItem"] = nroItem;
                        fila["Cantidad"] = " ";
                        fila["Codigo"] = " ";
                        fila["Descripcion"] = "";
                        fila["PrecioUnitario"] = " ";
                        fila["PorcentajeIva"] = " ";
                        fila["PorcentajeDtoItem"] = " ";
                        fila["SubTotal"] = " ";

                        ds.Tables["DetalleComprobante"].Rows.Add(fila);
                        restoItems++;
                    }
                }
                
                //if (restoItems<49)
                //{
                //    if (cantLineas < 49)//AIT.Base.Entidades.Negocio.CantLineasPresupuestos())
                //    {
                //        //for (int i = cantLineas; i <= AIT.Base.Entidades.Negocio.CantLineasPresupuestos(); i++)
                //        for (int i = cantLineas; i <= 49; i++)
                //        {
                //            nroItem++;
                //            fila = ds.Tables["DetalleComprobante"].NewRow();
                //            fila["idComp"] = idComp;
                //            fila["nroItem"] = nroItem;
                //            fila["Cantidad"] = " ";
                //            fila["Codigo"] = " ";
                //            fila["Descripcion"] = "";
                //            fila["PrecioUnitario"] = " ";
                //            fila["PorcentajeIva"] = " ";
                //            fila["PorcentajeDtoItem"] = " ";
                //            fila["SubTotal"] = " ";

                //            ds.Tables["DetalleComprobante"].Rows.Add(fila);
                //        }
                //    }
                //}
                
                rp.SetDataSource(ds);
                
                rp.PrintOptions.ApplyPageMargins(this._Margenes);
                return rp;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
    }
}
