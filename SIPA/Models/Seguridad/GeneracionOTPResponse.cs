using System;
namespace SIPA.Models.Seguridad
{
	public class GeneracionOTPResponse
	{
        public GeneracionOTPResponse()
        {
        }

        public string Status { get; set; }
        public string Message { get; set; }
        public string Data { get; set; }
    }
}

