using System;
namespace SIPA.Models.Seguridad
{
	public class Conection
	{
        /// <summary>
        /// Codigo de conexion
        /// </summary>
        public string ConectionCode { set; get; }
        /// <summary>
        /// Procedimiento Almacenado
        /// </summary>
        public string Procedure { set; get; }
        /// <summary>
        /// Parametros
        /// </summary>
        public string[] Parameters { set; get; }
    }
}

