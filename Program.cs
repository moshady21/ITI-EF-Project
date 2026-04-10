using WinFormsApp1.DAL.Models;
using WinFormsApp1.PL;
using WinFormsApp1.PL.NavigationForms;

namespace WinFormsApp1
{
    internal static class Program
    {
   
        [STAThread]
        static void Main()
        {
           
            ApplicationConfiguration.Initialize();
            Application.Run(new dashboard());
        }
    }
}