using System;
namespace SIPA.Models.Seguridad
{
	public class ValidacionOTP
	{
        public ValidacionOTP()
        {
        }

        public ValidacionOTP(string to, string code, string pais)
        {
            To = to;
            Code = code;
            Pais = pais;
        }

        public string To { get; set; }
        public string Code { get; set; }
        public string Pais { get; set; }
    }
}

