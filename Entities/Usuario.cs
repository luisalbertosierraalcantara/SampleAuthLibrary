using System;

namespace SampleAuthLibrary.Entities;
public class Usuario
{
    public long Id { get; set; }

    public string Nombre { get; set; }

    public string LoginName { get; set; }

    public string? Password { get; set; }

    public int NivelAcceso { get; set; }

    public string TipoAcceso { get; set; }

    public long? IdRol { get; set; }

    public long? IdSupervisor { get; set; }

    public string? HashID { get; set; }

    public bool Bloqueado { get; set; }

    public bool RowActive { get; set; }

    public Guid RowID { get; set; }

    public DateTime FechaAdd { get; set; }

    public bool SyncStatus { get; set; }

    public long SyncIdServer { get; set; }

    public byte[] SyncTimeStamp { get; set; }

    public Rol? Rol { get; set; }
}