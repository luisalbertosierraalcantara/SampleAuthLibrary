using System;
using System.Collections.Generic;

namespace SampleAuthLibrary.Entities
{
    public class UsuarioResult
    {
        public long IdUsuario { get; set; }

        public long? IdClient { get; set; }

        public string UserName { get; set; }

        public string LoginName { get; set; }

        public string Empresa { get; set; }
        //Add by Luis A. Sierra
        public string RutaImagen { get; set; }
        
        public int NivelAcceso { get; set; }

        public string TipoAcceso { get; set; }

        public long IdEmpresaFiltro { get; set; }

        public bool Access { get; set; }

        public bool RowActive { get; set; }

        public bool Bloqueado { get; set; }

        public bool PasswordChange { get; set; }

        public DateTime? PasswordExpiration { get; set; }

        public List<string> Permisos { get; set; } = new List<string>();

    }
}
