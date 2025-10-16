using System.Collections.Generic;

namespace SampleAuthLibrary.Entities
{
    public class AuthSpResponse
    {
        public int Token { get; set; }

        public bool Error { get; set; }

        public string Msg { get; set; }

        public List<UsuarioResult> JSONData { get; set; }
    }
}
