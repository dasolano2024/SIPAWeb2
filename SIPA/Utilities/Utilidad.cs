using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using SIPA.Models.Seguridad;

namespace SIPA.Utilities
{
	public class Utilidad
	{
        private readonly IConfiguration _configuration;
        public string EncryptionKey = "P@$$W0rdEOL2014";
        private readonly IMemoryCache _memoryCache;
        public Utilidad(IConfiguration configuration, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _memoryCache = memoryCache;
        }

        public string GetAplicacion()
        {
            string idAplicacion = _configuration["CodAplicacion"];
            return idAplicacion;
        }

        public string GetConexionSesus()
        {
            string idAplicacion = _configuration["KSesus"];
            return idAplicacion;
        }

        public string GetConexionPoma(string pais)
        {
            if (pais != null)
            {
                var jsonKeyConexion = _configuration.GetSection("Conexiones");
                var keys = jsonKeyConexion.Get<List<AppConexion>>();
                var keyPais = keys.Where(x => x.Pais.ToUpper().Equals(pais.ToUpper())).FirstOrDefault();
                if (keyPais != null)
                {
                    return keyPais.Key;
                }
                else
                {
                    throw new Exception($"No existe configuración para el pais {pais}");
                }
            }
            else
            {
                return "SesionVencida";
            }
        }

      

        public AppConexion GetAppConexionPais(string pais)
        {
            var jsonKeyConexion = _configuration.GetSection("Conexiones");
            var keys = jsonKeyConexion.Get<List<AppConexion>>();
            var keyPais = keys.Where(x => x.Pais.ToUpper().Equals(pais.ToUpper())).FirstOrDefault();
            return keyPais;
        }

        public string obteneResourcePorPais(string pais)
        {
            switch (pais)
            {
                case "GT":
                    return "es-GT";
                case "SV":
                    return "es-SV";
                case "HN":
                    return "es-HN";
                case "NI":
                    return "es-NI";
                case "PA":
                    return "es-PA";
                default:
                    return "País no encontrado";
            }
        }


        public string OTPRemitenteEmail(string pais)
        {
            string remitente = string.Empty;
            switch (pais)
            {
                case "SV":
                    remitente = "dataservice@mailsv.excelautomotriz.com";
                    break;
                case "GT":
                    remitente = "dataservice@mailgt.excelautomotriz.com";
                    break;
                case "HN":
                    remitente = "dataservice@mailhn.excelautomotriz.com";
                    break;
                case "NI":
                    remitente = "dataservice@mailni.excelautomotriz.com";
                    break;
                case "PA":
                    remitente = "dataservice@mailpa.excelautomotriz.com";
                    break;
                default:
                    remitente = string.Empty;
                    break;
            }
            return remitente;
        }

        public static string GenerarTokenApiMessage(string tokenApi, string endpointUrl)
        {
            string token = $"{tokenApi}{DateTime.UtcNow.ToString("yyyyMMdd")}{endpointUrl}";

            return HashSha1(token);
        }


        public static string HashSha1(string texto)
        {
            using (SHA1Managed sha1 = new SHA1Managed())
            {
                var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(texto));
                var sb = new StringBuilder(hash.Length * 2);

                foreach (byte b in hash)
                {
                    // can be "x2" if you want lowercase
                    sb.Append(b.ToString("X2"));
                }

                return sb.ToString();
            }
        }

        public string ObtenerTokenExcelOnline(string uri)
        {
            //return "A32F05AE7D304E840D310892A81867E2D66C580B";
            string token = "6A1A36D4CC598D5B26440241D7F77B25F76DA9D9";
            var fechaUtc = DateTime.UtcNow.ToString("yyyyMMdd");
            return GetSHA1($"{token}{fechaUtc}{uri.ToLower()}");
        }

        public static string GetSHA1(string str)
        {
            var sha1 = SHA1Managed.Create();
            var encoding = new ASCIIEncoding();

            var sb = new StringBuilder();

            var stream = sha1.ComputeHash(encoding.GetBytes(str));

            foreach (var item in stream) { sb.AppendFormat("{0:x2}", item); }

            return sb.ToString().ToUpper();

        }
        public string ObtenerTokenBase()
        {
            return "6A1A36D4CC598D5B26440241D7F77B25F76DA9D9";
        }
    }
}

