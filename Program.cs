

using System.Security;
using Microsoft.Win32;

Console.WriteLine("Inptr your days");
var  days = Console.ReadLine();
try
{
    
    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings", writable:true)) 
    {
        if (key != null)
        {
            key.SetValue("FlightSettingsMaxPauseDays", int.Parse(days), RegistryValueKind.DWord); 
            key.Close(); 
            Console.WriteLine("Change pause");
        }
        else Console.WriteLine("False");
    }
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine("权限不足");
    Console.WriteLine($"错误信息: {ex.Message}");
}
catch (SecurityException ex)
{
    Console.WriteLine("安全异常。可能没有权限访问此注册表项。");
    Console.WriteLine($"错误信息: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"未知错误: {ex.Message}");
}
Console.ReadKey();