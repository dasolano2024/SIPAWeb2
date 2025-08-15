using System;
using System.Security.Cryptography;
using System.Text;

namespace SIPA.Models.Seguridad
{
	public class ClassLibrary
	{
        /// <summary>
        /// Calcula hash SHA1 a partir de una cadena de texto dada.
        /// </summary>
        /// <param name="texto">Texto para calcular SHA1</param>
        /// <returns>Devuelve el Hash SHA1.</returns>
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

        /// <summary>
        /// Calcula hash MD5 a partir de una cadena de texto dada.
        /// </summary>
        /// <param name="texto">Texto para calcular MD5</param>
        /// <returns>Devuelve el Hash MD5.</returns>
        public static string HashMd5(string texto)
        {
            // Usa el string para calcular el MD5
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(texto);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convierte el arreglo de bits en una cadena de texto.
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Oculta un número teléfonico reemplazando los números del medio con X.
        /// </summary>
        /// <param name="telefono">Número de teléfono a ocultar.</param>
        /// <returns>Cadena de texto con teléfono oculto.</returns>


        /// <summary>
        /// Convierte un mapa de bits en un arreglo de bits.
        /// </summary>
        /// <param name="imagen">Imagen a convertir a arreglo de bytes.</param>


        /// <summary>
        /// Convierte una cadena de texto con números a formato de tarjeta de crédito.
        /// </summary>
        /// <param name="tarjeta">Cadena de texto con número de tarjeta.</param>
        /// <returns>Número de tarjeta con formato.</returns>
        public static string FormatoTarjeta(string tarjeta)
        {
            string formatoTarjeta = "";

            if (string.IsNullOrEmpty(tarjeta))
                return formatoTarjeta;

            for (int posicion = 0; posicion < tarjeta.Length; posicion++)
            {
                formatoTarjeta += tarjeta[posicion];

                if (formatoTarjeta.Replace(" ", "").Length % 4 is 0)
                {
                    formatoTarjeta += " ";
                }
            }

            return formatoTarjeta.Trim();
        }

        /// <summary>
        /// Devuelve el nombre de un país a partir del código del mismo.
        /// </summary>
        /// <param name="codigoPais">Cadena de texto con código de país.</param>
        /// <returns>Nombre del país</returns>
        public static string NombrePais(string codigoPais)
        {
            if (string.IsNullOrEmpty(codigoPais) || codigoPais.Length is not 2)
                return "";

            switch (codigoPais.ToLower())
            {
                case "gt":
                    return "Guatemala";

                case "sv":
                    return "El Salvador";

                case "hn":
                    return "Honduras";

                case "ni":
                    return "Nicaragua";

                case "cr":
                    return "Costa Rica";

                case "pa":
                    return "Panamá";

                default:
                    return "";
            }
        }

        /// <summary>
        /// Devuelve el código de país dado el nombre.
        /// </summary>
        /// <param name="nombrePais">Nombre del país</param>
        /// <returns>Código de país</returns>
        public static string CodigoPais(string nombrePais)
        {
            if (string.IsNullOrEmpty(nombrePais))
                return "";

            switch (nombrePais.ToLower())
            {
                case "guatemala":
                    return "GT";

                case "el salvador":
                    return "SV";

                case "honduras":
                    return "HN";

                case "nicaragua":
                    return "NI";

                case "costa rica":
                    return "CR";

                case "panamá":
                case "panama":
                    return "PA";

                default:
                    return "";
            }
        }



        /// <summary>
        /// Devuelve un arreglo de cadenas de texto con un intervalo de años.
        /// </summary>
        /// <param name="aniosIncluidos">Número de años a incluir a partir del año de inicio.</param>
        /// <param name="anioInicio">Año de inicio, si es nulo se usa el año actual.</param>
        /// <param name="anioActual">Agrega años desde el invervalo de año inicio y el actual.</param>
        /// <returns>Arreglo de cadenas de texto.</returns>
        public static string[] Anios(int aniosIncluidos, int? anioInicio = null, bool? anioActual = false)
        {
            anioInicio = anioInicio is null ? DateTime.Now.Year : anioInicio;

            if (anioActual is true)
            {
                anioInicio = anioInicio is not null ? anioInicio : aniosIncluidos;

                aniosIncluidos = (DateTime.Now.Year - anioInicio.Value) + 1;
            }

            return String.Join(";", Enumerable.Range(anioInicio.Value, aniosIncluidos).ToArray()).Split(";");
        }

        /// <summary>
        /// Devuelve el prefijo teléfonico de un país dado el código de país.
        /// </summary>
        /// <param name="codigoPais">Código de país</param>
        /// <returns>Cadena de texto con prefijo teléfonico.</returns>
        public static string PrefijoTelefonico(string codigoPais)
        {
            if (string.IsNullOrEmpty(codigoPais))
                return "";

            switch (codigoPais.ToLower())
            {
                case "gt":
                    return "+502";

                case "sv":
                    return "+503";

                case "hn":
                    return "+504";

                case "ni":
                    return "+505";

                case "cr":
                    return "+506";

                case "pa":
                    return "+507";

                default:
                    return "";
            }
        }

        /// <summary>
        /// Devuelve el símbolo de moneda, dado el código de país.
        /// </summary>
        /// <param name="codigoPais">Código de país.</param>
        /// <returns>Símbolo de moneda.</returns>
        public static string SimboloMoneda(string codigoPais)
        {
            switch (codigoPais.ToLower())
            {
                case "gt":
                    return "Q";

                case "sv":
                    return "$";

                case "hn":
                    return "L";

                case "ni":
                    return "C$";

                case "cr":
                    return "₡";

                case "pa":
                    return "B/";

                default:
                    goto case "sv";
            }
        }
    }
}

