using UchetPoseshchaemosti.Data;

namespace UchetPoseshchaemosti
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Database.Initialize();
            Application.Run(new Form1());
        }
    }
}