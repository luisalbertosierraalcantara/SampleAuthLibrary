using System.Collections.Generic;

namespace SampleAuthLibrary.Entities
{
    public class AuthResult
    {
        public string Token { get; set; }

        public int Error { get; set; }

        public string Msg { get; set; }

        public List<UsuarioResult> JSONData { get; set; }
    }
}
