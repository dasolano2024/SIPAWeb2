using System;
namespace SIPA.Utilities
{
	public class EnumEmail
	{
        public enum EmailsPlantillas
        {

            [EnumLabel("<p> Nos complace informarle que el proveedor <strong> {0} </strong> ha actualizado, adjuntado y procesado su cotización para la solicitud de insumos <strong> {1} </strong> </p>")]
            CotizacionProcesada,
            [EnumLabel("<p>El QUEDAN GENERADO AUTOMATICAMENTE ESTA PENDIENTE DE VALIDAR del proveedor <strong> {0} - {1} </strong> ya que ha adjuntado la factura <strong> {2} </strong> de la orden <strong> {3} </strong> de la empresa <strong> {4} </strong> " +
                        "ya que presenta incosistencias.</p>")]
            NOGeneracionDeQuedan,
            [EnumLabel("<p>El proveedor <strong> {0} - {1} </strong> ha adjuntado la factura <strong> {2} </strong> de la orden <strong> {3} </strong> de la empresa <strong> {4} </strong>  y se proceso exitosamente.</p>")]
            QuedanGeneradoExitosamente,
        }

        public enum EmailsAsuntoPlantillas
        {

            [EnumLabel("Cotización procesada")]
            CotizacionProcesada,
            [EnumLabel("QUEDAN AUTOMÁTICO A VALIDAR")]
            NOGeneracionDeQuedan,
            [EnumLabel("QUEDAN AUTOMÁTICO GENERADO EXITOSAMENTE")]
            QuedanGeneradoExitosamente
        }

        public enum EmailContactanos{
                
            [EnumLabel("<p>Estimado(a) <p>Por este medio se le comunica que ha recibido un mensaje del modulo Contactanos, con la siguiente Información</p>")]
            plantillaPredefinida,   

        }

        public enum EmailConfig
        {
            [EnumLabel("excelautomotriz")]
            plantillaPredefinida,
        }

        public enum EmailOTPType
        {
            [EnumLabel("email")]
            Email,
        }

        public enum x
        {
            Cotizaciones = 1,
            OrdenCompra = 2,
            Facturacion = 3,
            ConsultasPago = 4
        }
    }
}

