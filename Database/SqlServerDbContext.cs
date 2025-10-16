using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SampleAuthLibrary.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;

namespace SampleAuthLibrary.Database;

public class SqlServerDbContext : DbContext
{
    private readonly string _connectionString;

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Rol> Roles { get; set; }

    public DbSet<RolPermiso> RolesPermisos { get; set; }

    public DbSet<Permiso> Permisos { get; set; }

    public SqlServerDbContext(DbContextOptions<SqlServerDbContext> options)
        : base((DbContextOptions)(object)options)
    {
        IConfiguration configuration = JsonConfigurationExtensions.AddJsonFile(FileConfigurationExtensions.SetBasePath((IConfigurationBuilder)new ConfigurationBuilder(), Directory.GetCurrentDirectory()), "appsettings.json", true, true).Build();
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        RelationalEntityTypeBuilderExtensions.ToTable<Usuario>(modelBuilder.Entity<Usuario>(), "Usuarios", "core");
        RelationalEntityTypeBuilderExtensions.ToTable<Rol>(modelBuilder.Entity<Rol>(), "Roles", "core");
        RelationalEntityTypeBuilderExtensions.ToTable<RolPermiso>(modelBuilder.Entity<RolPermiso>(), "RolesPermisos", "core");
        RelationalEntityTypeBuilderExtensions.ToTable<Permiso>(modelBuilder.Entity<Permiso>(), "Permisos", "core");
        modelBuilder.Entity<Usuario>().HasOne<Rol>((Expression<Func<Usuario, Rol>>)((Usuario u) => u.Rol)).WithMany((string)null)
            .HasForeignKey((Expression<Func<Usuario, object>>)((Usuario u) => u.IdRol));
        modelBuilder.Entity<RolPermiso>().HasKey((Expression<Func<RolPermiso, object>>)((RolPermiso rp) => new { rp.IdRol, rp.IdPermiso }));
        modelBuilder.Entity<RolPermiso>().HasOne<Rol>((Expression<Func<RolPermiso, Rol>>)((RolPermiso rp) => rp.Rol)).WithMany((Expression<Func<Rol, IEnumerable<RolPermiso>>>)((Rol r) => r.RolesPermisos))
            .HasForeignKey((Expression<Func<RolPermiso, object>>)((RolPermiso rp) => rp.IdRol));
        modelBuilder.Entity<RolPermiso>().HasOne<Permiso>((Expression<Func<RolPermiso, Permiso>>)((RolPermiso rp) => rp.PermisoNavigation)).WithMany((string)null)
            .HasForeignKey((Expression<Func<RolPermiso, object>>)((RolPermiso rp) => rp.IdPermiso));
    }

    public string GetConnectionString()
    {
        return _connectionString;
    }
}