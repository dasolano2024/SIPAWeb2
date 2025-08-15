using System;
using Newtonsoft.Json;

namespace SIPA.Models.Seguridad
{
	public class DataLibrary
	{
        public static string GenerarTokenExcelOnline(string tokenEol, string endpointUrl, string codaplicacion)
        {
            string token = $"{tokenEol}{DateTime.UtcNow.ToString("yyyyMMdd")}{endpointUrl.ToUpper()}{codaplicacion.ToUpper()}";

            return ClassLibrary.HashSha1(token);
        }

     
        public static string GenerarTokenApiMessage(string tokenApi, string endpointUrl)
        {
            string token = $"{tokenApi}{DateTime.UtcNow.ToString("yyyyMMdd")}{endpointUrl}";

            return ClassLibrary.HashSha1(token);
        }
        public static async Task<T> PostAsync<T>(T tipoModelo, string endpoint, string modeloJson, string TokenSesion, int timeOut = 100, bool devolverExcepcion = false, string tokenName = "TokenSesion")
        {

            T modeloRespuesta = default;
            var contenidoHttp = new StringContent(modeloJson, System.Text.Encoding.UTF8, "application/json");
            string respuesta = "";

            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (HttpClient client = new HttpClient(handler))
            {
                // Tiempo que el cliente Http tomará como máximo para completar la tarea.
                client.Timeout = TimeSpan.FromSeconds(timeOut);

                // Parametros en el header
                client.DefaultRequestHeaders.Add(
                    name: tokenName,
                    value: TokenSesion
                );


                using (var respuestaApi = await client.PostAsync(endpoint, contenidoHttp))
                {
                    // Llenar resultado sí la respuesta es status 200.
                    bool estatusOk = respuestaApi.StatusCode == System.Net.HttpStatusCode.OK;

                    if (estatusOk)
                    {
                        respuesta = await respuestaApi.Content.ReadAsStringAsync();
                        modeloRespuesta = JsonConvert.DeserializeObject<T>(respuesta);
                    }
                    else
                    {
                        if (devolverExcepcion is true)
                            throw new Exception(respuestaApi.Content.ReadAsStringAsync().Result);
                    }

                }
            }

            return modeloRespuesta;
        }
        public static async Task<byte[]> PostReporteAsync(string endpoint, string modeloJson, string TokenApp, int timeOut = 100, bool devolverExcepcion = false)
        {
            var contenidoHttp = new StringContent(modeloJson, System.Text.Encoding.UTF8, "application/json");
            byte[] respuesta = default;

            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (HttpClient client = new HttpClient(handler))
            {
                // Autorizacion
                //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("", "");
                //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("", "");

                // Tiempo que el cliente Http tomará como máximo para completar la tarea.
                client.Timeout = TimeSpan.FromSeconds(timeOut);

                // Parametros en el header
                client.DefaultRequestHeaders.Add(
                    name: "TokenApp",
                    value: TokenApp
                );


                using (var respuestaApi = await client.PostAsync(endpoint, contenidoHttp))
                {
                    // Llenar resultado sí la respuesta es status 200.
                    bool estatusOk = respuestaApi.StatusCode == System.Net.HttpStatusCode.OK || respuestaApi.StatusCode == System.Net.HttpStatusCode.NoContent;

                    if (estatusOk)
                    {
                        respuesta = await respuestaApi.Content.ReadAsByteArrayAsync();
                    }
                    else
                    {
                        // Se Elimina Control de Log 
                        /*
                            // Agregar log basado en la respuesta de la API.
                            AgregarLog(
                                codigoLog: LogEventos.ErrorInsertar,
                                mensaje: respuestaApi.RequestMessage.ToString(),
                                logger: logger
                            );
                        */
                        if (devolverExcepcion is true)
                            throw new Exception(respuestaApi.ReasonPhrase);
                    }

                }
            }

            return respuesta;
        }


        public static async Task<bool> PostAsync(string endpoint, string modeloJson, string TokenSesion, int timeOut = 100)
        {
            var contenidoHttp = new StringContent(modeloJson, System.Text.Encoding.UTF8, "application/json");

            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (HttpClient client = new HttpClient(handler))
            {

                // Tiempo que el cliente Http tomará como máximo para completar la tarea.
                client.Timeout = TimeSpan.FromSeconds(timeOut);

                // Parametros en el header
                client.DefaultRequestHeaders.Add(
                    name: "TokenApp",
                    value: TokenSesion
                );

                using (var respuestaApi = await client.PostAsync(endpoint, contenidoHttp))
                {
                    // Llenar resultado sí la respuesta es status 200.
                    bool estatusOk = respuestaApi.StatusCode == System.Net.HttpStatusCode.NoContent;

                    if (!estatusOk)
                    {
                        throw new Exception(respuestaApi.Content.ReadAsStringAsync().Result);
                    }

                }
            }

            return true;
        }

        public static async Task<byte[]> PostReporteTelerikAsync(string endpoint, string modeloJson, string TokenSesion, int timeOut = 100, bool devolverExcepcion = false)
        {
            var contenidoHttp = new StringContent(modeloJson, System.Text.Encoding.UTF8, "application/json");
            byte[] respuesta = default;

            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (HttpClient client = new HttpClient(handler))
            {
                // Autorizacion
                //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("", "");
                //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("", "");

                // Tiempo que el cliente Http tomará como máximo para completar la tarea.
                client.Timeout = TimeSpan.FromSeconds(timeOut);

                // Parametros en el header
                client.DefaultRequestHeaders.Add(
                     name: "TokenSesion",
                     value: TokenSesion
                 );


                using (var respuestaApi = await client.PostAsync(endpoint, contenidoHttp))
                {
                    // Llenar resultado sí la respuesta es status 200.
                    bool estatusOk = respuestaApi.StatusCode == System.Net.HttpStatusCode.OK || respuestaApi.StatusCode == System.Net.HttpStatusCode.NoContent;

                    if (estatusOk)
                    {
                        respuesta = await respuestaApi.Content.ReadAsByteArrayAsync();
                    }
                    else
                    {
                        // Se Elimina Control de Log 
                        /*
                            // Agregar log basado en la respuesta de la API.
                            AgregarLog(
                                codigoLog: LogEventos.ErrorInsertar,
                                mensaje: respuestaApi.RequestMessage.ToString(),
                                logger: logger
                            );
                        */
                        if (devolverExcepcion is true)
                            throw new Exception(respuestaApi.ReasonPhrase);
                    }

                }
            }

            return respuesta;
        }
        /// <summary>
        /// Permite obtener el Key de conexion de POMA para el pais correspondiente
        /// </summary>
        /// <param name="codPais"></param>
        /// <returns></returns>
        public static string GetConectionPoma(string codPais, bool productionMode)
        {
            string conectionKey = "";

            if (productionMode)
            {
                switch (codPais)
                {
                    case "PA":
                        conectionKey = "02CF4725-3BDB-4E1C-9BA9-3C03B9"; //Produccion
                        break;
                    case "HN":
                        conectionKey = "58D74480-3DC8-4F31-94AE-E93BE1"; //Produccion
                        break;
                    case "SV":
                        conectionKey = "B41E43BA-2A37-4D89-9FED-7989F3"; //Produccion
                        break;
                    case "CR":
                        conectionKey = "75E77CA2-CD26-4681-93AF-63433B"; //Produccion
                        break;
                    case "NI":
                        conectionKey = "E12AFC23-CB1D-4F37-839E-93AC3A"; //Produccion
                        break;
                    case "GT":
                        conectionKey = "15A6719F-034E-415F-BD52-88C665"; //Produccion
                        break;
                }
            }
            else  //QA
            {
                switch (codPais)
                {
                    case "PA":
                        conectionKey = "70E3CADE-2ED2-4659-A8E0-089511"; //QA
                        break;
                    case "HN":
                        conectionKey = "9347DE7F-913C-4503-AB71-DA1B30"; //QA
                        break;
                    case "SV":
                        conectionKey = "73C113C6-999F-4E97-9C87-4B5D00"; //QA
                        break;
                    case "CR":
                        conectionKey = ""; //QA
                        break;
                    case "NI":
                        conectionKey = "099DD797-B4FC-472D-85D2-4D271B"; //QA
                        break;
                    case "GT":
                        conectionKey = "6CA42F90-93C9-469A-A7CD-70AD55"; //QA
                        break;
                }
            }
            return conectionKey;
        }

        internal static string GenerarTokenExcelOnline(object tokenEol, string endpointUrl, string codaplicacion)
        {
            throw new NotImplementedException();
        }
    }
}

