using System;
using Microsoft.Extensions.Caching.Memory;
using SIPA.Models.Seguridad;
using System.Text.Json;

namespace SIPA.Services.Conexion
{
	public class GestionBD
	{
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _memoryCache;
        public GestionBD(IConfiguration configuration, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _memoryCache = memoryCache;
        }

        public Conection ObtenerConexion(string Procedmiento, string keyConexion, string[] Parametros)
        {
            Conection Conection = new()
            {
                ConectionCode = keyConexion,
                Procedure = Procedmiento
            };
            if (Parametros != null)
                Conection.Parameters = Parametros;
            return Conection;
        }

        /// <summary>
        /// Metodo que permite resulet de un procedimiento que devuelve un solo resulset a una
        /// estructura de lista de modelos del tipo proporcionado
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="procedimiento"></param>
        /// <param name="keyConexion"></param>
        /// <param name="parameteres"></param>
        /// <returns></returns>
        public List<T> SingleSPReaderCore<T>(string procedimiento, string keyConexion, string[] parameteres) where T : new()
        {
            var model = new List<T>();
            var apiSeusCore = new ApiService(_configuration, _memoryCache);
            var conection = ObtenerConexion(procedimiento, keyConexion, parameteres);
            string json = apiSeusCore.GetDataExecute("/api/Execute", conection);
            // Verifica si el JSON es nulo, está vacío, es un objeto vacío "{}" o un array vacío "[]"
            if (!string.IsNullOrWhiteSpace(json) && json != "null" && json != "{}" && json != "[]")
            {
                model = JsonSerializer.Deserialize<List<T>>(json);
            }
            else
            {
                // Devuelve una lista vacía si el JSON es nulo, vacío o no tiene un formato adecuado
                model = new List<T>();
            }


            return model;
        }
    }
}

