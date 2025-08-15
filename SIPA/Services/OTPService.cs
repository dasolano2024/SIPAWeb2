using System;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using SIPA.Models.Seguridad;

namespace SIPA.Services
{
	public class OTPService
	{
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _memoryCache;

        public OTPService(IConfiguration configuration, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _memoryCache = memoryCache;
        }

        public async Task<bool> EnviarOTP(string channel, string pais, string to)
        {

            string url = _configuration["UrlApiMessage"] + "api/VerificationOTP"; ;
            try
            {
       
                var Utilidades = new Utilities.Utilidad(_configuration, _memoryCache);
                GeneracionOTP otp = new GeneracionOTP();
                otp.Channel = channel;
                otp.Pais = pais;
                otp.To = to;
                var jsonRequest = JsonSerializer.Serialize(otp);


                string tokenApiMessage = DataLibrary.GenerarTokenApiMessage(
                 tokenApi: DataLibrary.GenerarTokenApiMessage(
                     tokenApi: Utilidades.ObtenerTokenBase(),
                     endpointUrl: url
                        ),
                endpointUrl: url
                    );

                var response = await DataLibrary.PostAsync(
                    tipoModelo: new GeneracionOTPResponse(),
                    endpoint: url,

                    modeloJson: jsonRequest,
                    TokenSesion: Utilidades.ObtenerTokenExcelOnline(url),
                    100,
                    true,
                    "TokenApp"
                );
                if (response.Status == "ok")
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> ValidarOTP(string code, string pais, string to)
        {
            try
            {

                string url = _configuration["UrlApiMessage"] + "api/VerificationCheckOTP";

         
                var Utilidades = new Utilities.Utilidad(_configuration, _memoryCache);
                ValidacionOTP otp = new ValidacionOTP();
                otp.Code = code;
                otp.Pais = pais;
                otp.To = to;
                var jsonRequest = JsonSerializer.Serialize(otp);

                string tokenApiMessage = DataLibrary.GenerarTokenApiMessage(
                                                tokenApi: DataLibrary.GenerarTokenApiMessage(
                                                    tokenApi: Utilidades.ObtenerTokenBase(),
                                                    endpointUrl: url
                                                    ),
                                            endpointUrl: url
                                        );

                var response = await DataLibrary.PostAsync(
                    tipoModelo: new GeneracionOTPResponse(),
                    endpoint: url,
                    modeloJson: jsonRequest,
                    TokenSesion: Utilidades.ObtenerTokenExcelOnline(url),
                    100,
                    true,
                    "TokenApp"
                );

                if (response.Data == "approved")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}

