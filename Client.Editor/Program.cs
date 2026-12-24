namespace Client.Editor
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 如需自定义高 DPI 设置或默认字体等应用程序配置，
            // 请参阅 https://aka.ms/applicationconfiguration。
            ApplicationConfiguration.Initialize();
            Application.Run(new FMain());
        }
    }
}
