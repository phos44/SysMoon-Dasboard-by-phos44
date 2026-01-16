using System.Windows;
using SysMonDashboard.ViewModels;

namespace SysMonDashboard
{
    public partial class FullscreenWindow : Window
    {
        private string _windowTitle = "Полноэкранный режим";

        public FullscreenWindow(string contentType, MainViewModel viewModel)
        {
            InitializeComponent();
            
            DataContext = viewModel;
            
            // Показываем нужный контент
            switch (contentType)
            {
                case "CPU":
                    CpuContent.Visibility = Visibility.Visible;
                    _windowTitle = "CPU - Полноэкранный режим";
                    base.Title = _windowTitle;
                    if (TitleText != null) TitleText.Text = _windowTitle;
                    break;
                case "RAM":
                    RamContent.Visibility = Visibility.Visible;
                    _windowTitle = "RAM - Полноэкранный режим";
                    base.Title = _windowTitle;
                    if (TitleText != null) TitleText.Text = _windowTitle;
                    break;
                case "WiFi":
                case "Wi-Fi":
                    WifiContent.Visibility = Visibility.Visible;
                    _windowTitle = "Wi-Fi - Полноэкранный режим";
                    base.Title = _windowTitle;
                    if (TitleText != null) TitleText.Text = _windowTitle;
                    break;
                case "GPU":
                    GpuContent.Visibility = Visibility.Visible;
                    _windowTitle = "GPU - Полноэкранный режим";
                    base.Title = _windowTitle;
                    if (TitleText != null) TitleText.Text = _windowTitle;
                    break;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                Close();
            }
            base.OnKeyDown(e);
        }
    }
}

