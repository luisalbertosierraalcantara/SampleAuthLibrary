using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Microsoft.AspNetCore.Hosting;
using SampleAuthLibrary;

[assembly: HostingStartup(typeof(AuthLibraryHostingStartup))]
[assembly: AssemblyCompany("Luis A. Sierra")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyDescription("Un paquete de prueba con un servicio que retorna true.")]
[assembly: AssemblyFileVersion("1.0.13.0")]
[assembly: AssemblyInformationalVersion("1.0.13.0")]
[assembly: AssemblyProduct("SampleAuthLibrary")]
[assembly: AssemblyTitle("SampleAuthLibrary")]
[assembly: AssemblyVersion("1.0.13.0")]
