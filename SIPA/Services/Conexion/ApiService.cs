using System;
using Microsoft.Extensions.Caching.Memory;
using SIPA.Models.Seguridad;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SIPA.Services.Conexion
{
	public class ApiService
	{
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _memoryCache;
        public ApiService(IConfiguration configuration, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _memoryCache = memoryCache;
            _httpClient = new HttpClient();
        }

        public string GetDataExecute(string relativeUrl, object data)
        {
            string jwtToken = GetToken().token;
            string baseUrl = _configuration["UrlApiSeusCore"];

            // Configura la autorización JWT en la solicitud HTTP
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
            // Combina la URL base y la URL relativa del recurso
            string apiUrl = new Uri(new Uri(baseUrl), relativeUrl).ToString();
            // Serializa el objeto 'data' a JSON
            string jsonData = JsonSerializer.Serialize(data);
            // Crea el contenido JSON
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            // Realiza una solicitud POST a la API REST
            HttpResponseMessage response = _httpClient.PostAsync(apiUrl, content).Result;
            if (response.IsSuccessStatusCode)
            {
                return response.Content.ReadAsStringAsync().Result;
            }
            else
            {
                // Manejo de errores
                var mensajeError = response.Content.ReadAsStringAsync().Result;
                var error = JsonSerializer.Deserialize<ErrorApiEA>(mensajeError);
                if (error != null)
                {
                    throw new Exception(error.message);
                }
                else
                {
                    throw new Exception(mensajeError);
                }
            }
        }

        public TokenResponse GetToken()
        {
            var token = _memoryCache.Get<string>("JWT");
            if (token == null)
            {
                SetTokenMemory();
                token = _memoryCache.Get<string>("JWT");
            }
            else
            {
                // en esta parte el token existe en cache necesito validar que no este expirado
                if (!ValidateJwtToken(token))
                {
                    SetTokenMemory();
                    token = _memoryCache.Get<string>("JWT");
                }
            }
            var tokenJwt = JsonSerializer.Deserialize<TokenResponse>(token);
            return tokenJwt;
        }

        public string GetTokenSesion(string pais)
        {

            var jsonKeyConexion = _configuration.GetSection("TokenSesions");
            var keys = jsonKeyConexion.Get<List<TokenSesionConfigModel>>();
            var TokenSesion = keys.Where(x => x.Pais.ToUpper().Equals(pais.ToUpper())).FirstOrDefault();
     
            return TokenSesion.TokenSesion;
        }

        private string GetTokenJwt()
        {
            string relativeUrl = "/api/Token";
            string baseUrl = _configuration["UrlApiAuthenticator"];
            string apiUrl = new Uri(new Uri(baseUrl), relativeUrl).ToString();
            object data = new
            {
                key = _configuration["KeyAppJwt"],
            };
            // Serializa el objeto 'data' a JSON
            string jsonData = JsonSerializer.Serialize(data);
            // Crea el contenido JSON
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            // Realiza una solicitud POST a la API REST
            HttpResponseMessage response = _httpClient.PostAsync(apiUrl, content).Result;

            if (response.IsSuccessStatusCode)
            {
                return response.Content.ReadAsStringAsync().Result;
            }
            else
            {
                // Manejo de errores
                var mensajeError = response.Content.ReadAsStringAsync().Result;
                throw new Exception(mensajeError);
            }
        }

        private void SetTokenMemory()
        {
            var jwtToken = GetTokenJwt();
            _memoryCache.Set("JWT", jwtToken);
        }

        private bool ValidateJwtToken(string json)
        {
            try
            {
                string expires;
                // Parse el JSON para obtener el token y la fecha de expiración
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement root = document.RootElement;
                    if (root.TryGetProperty("dateUtcExpires", out JsonElement expiresElement))
                    {
                        expires = expiresElement.GetString();

                    }
                    else
                    {
                        return false;
                    }
                }
                // Verifica la fecha de expiración
                var fechaExpiracion = DateTimeOffset.Parse(expires);
                var fechaActual = DateTime.UtcNow;
                if (fechaActual < fechaExpiracion)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}

