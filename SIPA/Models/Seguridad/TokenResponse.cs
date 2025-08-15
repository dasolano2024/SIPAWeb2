using System;
namespace SIPA.Models.Seguridad
{
	public class TokenResponse
	{
        public string token { get; set; }
        public DateTime expires { get; set; }
    }
}

