using System;
using System.Windows;
using SysMonDashboard.Services;
using SysMonDashboard.ViewModels;

namespace SysMonDashboard
{
    public partial class MainWindow : Window
    {
        private MainViewModel? _viewModel;

        public MainWindow()
        {
            try
            {
                InitializeComponent();
                
                // Проверяем, что DataContext установлен
                if (DataContext == null)
                {
                    Logger.LogError("DataContext не установлен! Создаем ViewModel вручную.");
                    DataContext = new MainViewModel();
                }
                
                _viewModel = DataContext as MainViewModel;
                
                if (_viewModel == null)
                {
                    Logger.LogError("Не удалось получить MainViewModel из DataContext!");
                    MessageBox.Show("Ошибка инициализации ViewModel. Проверьте логи.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Критическая ошибка при создании MainWindow: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Ошибка инициализации окна:\n{ex.Message}\n\nДетали смотрите в логах.", 
                    "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
                throw; // Перебрасываем исключение дальше
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            try
            {
                _viewModel?.Dispose();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка при закрытии окна: {ex.Message}");
            }
            base.OnClosed(e);
        }

        private void DisksScrollViewer_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.ScrollViewer scrollViewer)
            {
                // Прокручиваем вниз, чтобы показать все диски
                scrollViewer.ScrollToEnd();
            }
        }
    }
}

