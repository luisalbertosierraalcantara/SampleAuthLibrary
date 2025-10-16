using System;

namespace SampleAuthLibrary.Entities
{
    public class RolPermiso
    {
        public long IdRol { get; set; }

        public long IdPermiso { get; set; }

        public bool Permiso { get; set; }

        public bool RowActive { get; set; }

        public Guid RowID { get; set; }

        public DateTime FechaAdd { get; set; }

        public bool SyncStatus { get; set; }

        public long SyncIdServer { get; set; }

        public byte[] SyncTimeStamp { get; set; }

        public Rol Rol { get; set; }

        public Permiso PermisoNavigation { get; set; }
    }
}
