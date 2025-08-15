using System;
namespace SIPA.Models
{
	public class ContenidoEmail
	{
		public ContenidoEmail()
		{
		}

        public ContenidoEmail(string para, string contenido)
        {
			this.para = para;
			this.contenido = contenido;
        }
		public string para { get; set; }
		public string contenido { get; set; }
	}
}

