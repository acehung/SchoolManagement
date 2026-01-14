using OfficeOpenXml;

namespace School.UI
{
    internal static class Program
    {
        
        [STAThread]
        [Obsolete]
        static void Main()
        {
            ExcelPackage.License.LicenseContext = LicenseContext.NonCommercial;




            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new frmlogin());
        }
    }
}