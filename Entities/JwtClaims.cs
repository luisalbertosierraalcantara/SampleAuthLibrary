namespace SampleAuthLibrary.Entities
{

    public class JwtClaims
    {
        public string Role { get; set; }

        public string NameIdentifier { get; set; }

        public string Name { get; set; }

        public string Iss { get; set; }

        public string Exp { get; set; }

        public string Aud { get; set; }

        public int? NivelAcceso { get; set; }

        public string TipoAcceso { get; set; }

        public long? IdRol { get; set; }

        public long? IdSupervisor { get; set; }
    }
}
