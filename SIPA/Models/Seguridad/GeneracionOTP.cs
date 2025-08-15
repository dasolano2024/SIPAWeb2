using System;
namespace SIPA.Models.Seguridad
{
	public class GeneracionOTP
	{
        public GeneracionOTP()
        {
            To = string.Empty;
            Channel = string.Empty;
            Pais = string.Empty;
        }
        public GeneracionOTP(string to, string channel, string pais)
        {
            To = to;
            Channel = channel;
            Pais = pais;
        }

        public string To { get; set; }
        public string Channel { get; set; }
        public string Pais { get; set; }
    }
}

