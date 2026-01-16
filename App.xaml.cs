using System;
using System.Windows;
using System.Windows.Threading;
using SysMonDashboard.Services;

namespace SysMonDashboard
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Обработка необработанных исключений
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            
            try
            {
                // Инициализация настроек
                SettingsManager.Initialize();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Критическая ошибка инициализации: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Ошибка инициализации приложения:\n{ex.Message}", 
                    "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // Сохранение настроек при выходе
            try
            {
                SettingsManager.Save();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка сохранения настроек: {ex.Message}");
            }
            base.OnExit(e);
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Logger.LogError($"Необработанное исключение в UI потоке: {e.Exception.Message}\n{e.Exception.StackTrace}");
            MessageBox.Show($"Произошла ошибка:\n{e.Exception.Message}\n\nПриложение будет закрыто.", 
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = false; // Разрешаем приложению закрыться
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            if (ex != null)
            {
                Logger.LogError($"Необработанное исключение: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Критическая ошибка:\n{ex.Message}", 
                    "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

