using System;

namespace SampleAuthLibrary.Entities
{
    public class Permiso
    {
        public long Id { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public bool RowActive { get; set; }

        public Guid RowID { get; set; }

        public DateTime FechaAdd { get; set; }

        public bool SyncStatus { get; set; }

        public long SyncIdServer { get; set; }

        public byte[] SyncTimeStamp { get; set; }
    }
}
