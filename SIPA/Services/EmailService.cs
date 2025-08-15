using System;
using System.Net.Mail;
using Microsoft.Extensions.Caching.Memory;
using SIPA.Models;
using SIPA.Models.Seguridad;
using Attachment = SIPA.Models.Seguridad.Attachment;
using Newtonsoft.Json;


namespace SIPA.Services
{
	public class EmailService
	{

		private readonly IConfiguration _configuration;
        private readonly IMemoryCache _memoryCache;

        public EmailService(IConfiguration configuration, IMemoryCache memoryCache) {
			_configuration = configuration;
            _memoryCache = memoryCache;

        }

        public async Task<bool> EnviarEmail(string pais, string subject, string para, ContenidoEmail jsonParametrosMailgun, string plantilla, string? cc, string? bcc, List<Models.Seguridad.Attachment> attachments = null)
        {
            try
            {
                string url = _configuration["UrlApiMessage"];
                SendEmail email = new SendEmail();
                var Utilidades = new Utilities.Utilidad(_configuration, _memoryCache);

                email.to = para;
                email.from = Utilidades.OTPRemitenteEmail(pais);
                email.subject = subject;
                email.cc = cc;
                email.bcc = bcc;
                email.Aplicacion = _configuration["CodAplicacion"]; 
                email.Attachments = attachments ?? new List<Attachment>();
                email.Pais = pais;
                email.TIPO_ENVIO = 1;
                email.PlantillaMailgun = plantilla;
                email.JsonParametrosMailgun = JsonConvert.SerializeObject(jsonParametrosMailgun);

                string tokenExcelOnline = DataLibrary.GenerarTokenApiMessage(
                                          tokenApi: DataLibrary.GenerarTokenApiMessage(
                                                      tokenApi: Utilidades.ObtenerTokenBase(),
                                                      endpointUrl: url
                                                    ),
                                          endpointUrl: url
                                        );
                string Consultando = JsonConvert.SerializeObject(email);

                bool response = await DataLibrary.PostAsync(
                            endpoint: url,
                            modeloJson: Consultando,
                            TokenSesion: Utilidades.ObtenerTokenExcelOnline(url),
                            timeOut: 100
                        );

                return response;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    }
}

