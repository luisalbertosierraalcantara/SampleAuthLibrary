using System;
using System.Collections.Generic;

namespace SampleAuthLibrary.Entities
{
    public class Rol
    {
        public long Id { get; set; }

        public string Descripcion { get; set; }

        public bool RowActive { get; set; }

        public Guid RowID { get; set; }

        public DateTime FechaAdd { get; set; }

        public bool SyncStatus { get; set; }

        public long SyncIdServer { get; set; }

        public byte[] SyncTimeStamp { get; set; }

        public ICollection<RolPermiso> RolesPermisos { get; set; } = new List<RolPermiso>();

    }
}
