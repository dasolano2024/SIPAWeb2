using SIPA.Models;
using System;
namespace SIPA.Models.Seguridad
{
    public class SendEmail
    {
        public string to { get; set; }
        public string from { get; set; }
        public string subject { get; set; }
        public string body { get; set; }
        public string? cc { get; set; }
        public string? bcc { get; set; }
        public List<Attachment> Attachments { get; set; }
    
        public string Pais { get; set; }
        public int TIPO_ENVIO { get; set; }
        public string Aplicacion { get; set; }
        public string PlantillaMailgun { get; set; }
        public string JsonParametrosMailgun { get; set; }
    }

    public class Attachment
    {
        public string fileName { get; set; }
        public byte[] file { get; set; }
    }
}

