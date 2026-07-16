/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/trunk/blessexn_ServicosExternos/pgm/Blessexn_AssemblyInfo.cs $
* Revisao        - $Revision: 15483 $
*/
using System;
using System.Reflection;
using System.Runtime.InteropServices;
        
[assembly: CLSCompliant(true)]
[assembly: AssemblyTitle("Blessexn")]
[assembly: AssemblyCompany("Banrisul")]
[assembly: AssemblyProduct("Blessexn")]
[assembly: AssemblyCopyright("Copyright © Banrisul 2010")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: ComVisible(false)]
[assembly: Guid("5db42c26-5f42-4b05-b480-c72a75429ec2")]
[assembly: Bergs.Pwx.Pwxoiexn.ListaComponentes("<?xml version='1.0' encoding='utf-8'?><componentes><componente url='https://svnp/svn/ble/geral/trunk/blessexn_ServicosExternos/pgm/Blessexn_ServicosExternosWebService.cs' revisao='13384' hash='da3202555aaf8f85f32ff5f7d0bd4ae0' /></componentes>")]
//Tornar visível os membros internals para o projeto de teste - Usar o nome da dll do teste
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Bleusexn.Test")]
//Tornar visível para uso de mocks
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("DynamicProxyGenAssembly2")]