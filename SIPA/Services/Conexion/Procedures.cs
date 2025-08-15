using System;
using SIPA.Utilities;
namespace SIPA.Services.Conexion
{
	public class Procedures
	{
        public enum ListSeus
        {
            [EnumLabel("[Excel].[spUsuario_ValidaContrasena]")] ValidaContrasena
        }

        public enum ListPoma
        {
            [EnumLabel("[Excel].[Fel_ConsFacturaPortalOnline]")] ConsFacturaPortalOnline,
            [EnumLabel("[Excel].[Fel_ConsEmpresasPortalOnline]")] ConsEmpresas,
            [EnumLabel("[Excel].[Reps20_ConsFacturacionElectronicaStreamId]")] ConsFactura
        }
        public enum PomaFel
        {
            [EnumLabel("[dbo].[PomaFEL_ConsultarJsonFacturacionElectronica]")] ConsJsonPortalOnline,
            [EnumLabel("[dbo].[PomaFEL_ConsListarFacturacionporNUC]")] ConsHistorialPortalOnline,
            [EnumLabel("[dbo].[PomaFEL_ConsListarFacturacionporNUC_GTM]")] ConsHistorialPortalOnlineGT
        }

        public enum Perfil
        {
            [EnumLabel("[Excel].[RH10_ProcCandidatosLogin]")] LoginPerfil,
            [EnumLabel("[Excel].[RH10_ConsCandidatos]")] Perfiles,
            [EnumLabel("[Excel].[RH10_ConsEstudios]")] Estudios,
            [EnumLabel("[Excel].[RH10_ConsExperiencia]")] Experiencia,
            [EnumLabel("[Excel].[RH10_ConsIdiomasPerfil]")] Idiomas,
            [EnumLabel("[Excel].[RH10_CandidatosHCompetente_ABC]")] Competente,
            [EnumLabel("[Excel].[RH10_CandidatosHTecnica_ABC]")] Tecnicas,
            [EnumLabel("[Excel].[RH10_ConsCertificacionesPerfil]")] Certificaciones,
            [EnumLabel("[Excel].[RH10_Candidatos_ABC]")] ABCPerfil,
            [EnumLabel("[Excel].[RH10_CandidatosIdiomas_ABC]")] ABCIdiomas,
            [EnumLabel("[Excel].[RH10_CandidatosEstudios_ABC]")] ABCEstudios,
            [EnumLabel("[Excel].[RH10_CandidatosCertificaciones_ABC]")] ABCCertificaciones,
            [EnumLabel("[Excel].[RH10_CandidatosExperienciaProfesional_ABC]")] ABCExperiencia,
            [EnumLabel("[Excel].[RH10_ConsTiposIdentificacion]")] ComboIdentificacion,
            [EnumLabel("[Excel].[RH10_ConsEstadoCivil]")] ComboEstadoCivil,
            [EnumLabel("[Excel].[RH10_ConsDisponibilidad]")] ComboDispo,
            [EnumLabel("[Excel].[RH10_ConsDepartamentos]")] ComboDepto,
            [EnumLabel("[Excel].[RH10_ConsMunicipios]")] ComboMuni,
            [EnumLabel("[Excel].[RH10_ConsZonas]")] ComboZona,
            [EnumLabel("[Excel].[RH10_ConsCandidatosDocumentos_EnviarImagen]")] DocPerfil,
            [EnumLabel("[Excel].[RH10_DatCandidatosDocumentos_EnviarImagen]")] EliminarDocPerfil,
            [EnumLabel("[Excel].[Crm8_TALEXAlerta_html]")] Contactos,

        }

        public enum Idiomas
        {
            [EnumLabel("[Excel].[RH10_ConsIdiomas]")] ComboIdiomas,
            [EnumLabel("[Excel].[RH10_ConsNivelIdiomas]")] ComboNivelIdiomas,

        }

        public enum Eduacion
        {
            [EnumLabel("[Excel].[RH10_ConsAreaProfesional]")] ComboArea,
            [EnumLabel("[Excel].[RH10_ConsNivelesEstudios]")] ComboNivel,
            [EnumLabel("[Excel].[RH10_ConsPaises]")] ComboPaises,

        }

        public enum Habilidades
        {
            [EnumLabel("[Excel].[RH10_ConsTecnica]")] ComboTecnica,
            [EnumLabel("[Excel].[RH10_ConsCompetente]")] ComboCompetente,
            [EnumLabel("[Excel].[RH10_ConsCompetentesPerfil]")] ConsCompetente,
            [EnumLabel("[Excel].[RH10_ConsTecnicasPerfil]")] ConsTecnicas,

        }

        public enum Experiencia
        {
            [EnumLabel("[Excel].[RH10_ConsPuestosProfesionales]")] ComboCargos,
 
        }

        public enum OfertasProc
        {
            [EnumLabel("[Excel].[RH10_ConsOfertasTrabajoLanding]")] OfertasLanding,
            [EnumLabel("[Excel].[RH10_ConsOfertasTrabajos]")] OfertasTotal,
            [EnumLabel("[Excel].[RH10_ConsOfertasTrabajosDetalle]")] DetOferta,
            [EnumLabel("[Excel].[RH10_ConsCandidatosPerfilEstado]")] AplicaPerfil,
            [EnumLabel("[Excel].[RH10_ConsOfertasTrabajosDetalleResponsabilidades]")] OfertaRespo,
            [EnumLabel("[Excel].[RH10_ConsOfertasTrabajosDetalleBeneficios]")] OfertaBeneficios,
            [EnumLabel("[Excel].[RH10_ConsOfertasTrabajosDetalleRequisitos]")] OfertaRequisitos,
            [EnumLabel("[Excel].[RH10_CandidatosOfertas_Aplicar]")] AplicarOferta,
            [EnumLabel("[Excel].[RH10_ConsOfertaAplicada]")] OfertaAplicada,
            [EnumLabel("[Excel].[RH10_ConsOfertasCandidatoAplicadas]")] CandidatoAplicadas,
            [EnumLabel("[Excel].[RH10_ConsOfertasAplicadasCandidato]")] MisOfertas,



        }
    }
}

