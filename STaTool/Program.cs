using log4net;
using log4net.Config;
using STaTool.utils;

namespace STaTool {
    internal static class Program {
        private const string MUTEX_NAME = @"Local\STaTool_SingleInstance";

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            // Config log4net
            XmlConfigurator.Configure();

            ILog log = LogManager.GetLogger(typeof(Program));

            // 单实例校验：已有实例在运行时直接退出，避免多个实例同时操作仪器/PLC
            using Mutex mutex = new Mutex(true, MUTEX_NAME, out bool createdNew);
            if (!createdNew) {
                MessageBox.Show("STaTool 已经在运行，请勿重复启动。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 全局异常兜底：记录日志，避免未处理异常导致进程直接退出
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => {
                log.Error("UI 线程未处理异常", e.Exception);
                WidgetUtils.ShowErrorPopUp($"程序发生未处理错误！\n\n{e.Exception.Message}");
            };
            AppDomain.CurrentDomain.UnhandledException += (_, e) => {
                log.Error("未处理异常（AppDomain）", e.ExceptionObject as Exception);
            };
            TaskScheduler.UnobservedTaskException += (_, e) => {
                log.Error("未观察到的任务异常", e.Exception);
                e.SetObserved();
            };

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
