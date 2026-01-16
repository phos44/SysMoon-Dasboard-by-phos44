using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using SysMonDashboard.Models;
using SysMonDashboard.Services;

namespace SysMonDashboard.ViewModels
{
    /// <summary>
    /// Главная ViewModel приложения
    /// </summary>
    public class MainViewModel : NotifyPropertyChanged, IDisposable
    {
        private readonly SystemMonitorService _monitorService;
        private readonly DispatcherTimer _updateTimer;
        
        private CpuData _cpuData;
        private RamData _ramData;
        private WifiData _wifiData;
        private GpuData _gpuData;
        private DiskDataCollection _disks;
        private SystemInfo _systemInfo;
        
        private bool _isPaused;
        private int _updateInterval = 1;
        private string _statusText = "Готов";

        public MainViewModel()
        {
            _monitorService = new SystemMonitorService();
            _cpuData = new CpuData();
            _ramData = new RamData();
            _wifiData = new WifiData();
            _gpuData = new GpuData();
            _disks = new DiskDataCollection();
            _systemInfo = new SystemInfo();

            // Загрузка сохраненного интервала обновления
            _updateInterval = SettingsManager.UpdateInterval;

            // Инициализация таймера
            _updateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(_updateInterval)
            };
            _updateTimer.Tick += UpdateTimer_Tick;

            // Команды
            PauseResumeCommand = new RelayCommand(ExecutePauseResume);
            ResetGraphsCommand = new RelayCommand(ExecuteResetGraphs, () => !_isPaused);
            OpenFullscreenCommand = new RelayCommand<string>(ExecuteOpenFullscreen);
            SetIntervalCommand = new RelayCommand<string>(ExecuteSetInterval);

            // Инициализация данных
            InitializeData();
            StartMonitoring();
        }

        public CpuData CpuData
        {
            get => _cpuData;
            set => SetProperty(ref _cpuData, value);
        }

        public RamData RamData
        {
            get => _ramData;
            set => SetProperty(ref _ramData, value);
        }

        public WifiData WifiData
        {
            get => _wifiData;
            set => SetProperty(ref _wifiData, value);
        }

        public GpuData GpuData
        {
            get => _gpuData;
            set => SetProperty(ref _gpuData, value);
        }

        public DiskDataCollection Disks
        {
            get => _disks;
            set => SetProperty(ref _disks, value);
        }

        public SystemInfo SystemInfo
        {
            get => _systemInfo;
            set => SetProperty(ref _systemInfo, value);
        }

        public bool IsPaused
        {
            get => _isPaused;
            set
            {
                if (SetProperty(ref _isPaused, value))
                {
                    OnPropertyChanged(nameof(PauseResumeText));
                    StatusText = value ? "Приостановлено" : "Активен";
                }
            }
        }

        public string PauseResumeText => _isPaused ? "▶ Возобновить" : "⏸ Пауза";

        public int UpdateInterval
        {
            get => _updateInterval;
            set
            {
                if (SetProperty(ref _updateInterval, value))
                {
                    SettingsManager.UpdateInterval = value;
                    if (!_isPaused)
                    {
                        _updateTimer.Interval = TimeSpan.FromSeconds(value);
                    }
                    OnPropertyChanged(nameof(UpdateIntervalText));
                }
            }
        }

        public string UpdateIntervalText => $"Интервал: {_updateInterval} сек";

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ObservableCollection<int> UpdateIntervalOptions { get; } = 
            new ObservableCollection<int> { 1, 2, 5 };

        public ICommand PauseResumeCommand { get; }
        public ICommand ResetGraphsCommand { get; }
        public ICommand OpenFullscreenCommand { get; }
        public ICommand SetIntervalCommand { get; }

        private void InitializeData()
        {
            try
            {
                SystemInfo = _monitorService.GetSystemInfo();
                RamData = _monitorService.GetRamUsage();
                
                var disks = _monitorService.GetDiskInfo();
                Disks.Clear();
                foreach (var disk in disks)
                {
                    Disks.Add(disk);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка инициализации данных: {ex.Message}");
                StatusText = "Ошибка инициализации";
            }
        }

        private void StartMonitoring()
        {
            _updateTimer.Start();
            StatusText = "Мониторинг активен";
        }

        private async void UpdateTimer_Tick(object? sender, EventArgs e)
        {
            if (_isPaused)
                return;

            await Task.Run(() =>
            {
                try
                {
                    // Обновление CPU
                    var cpuUsage = _monitorService.GetCpuUsage();
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        CpuData.CurrentUsage = cpuUsage;
                        CpuData.AddValue(cpuUsage, DateTime.Now);
                    });

                    // Обновление RAM
                    var ramData = _monitorService.GetRamUsage();
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        RamData.UsedGB = ramData.UsedGB;
                        RamData.TotalGB = ramData.TotalGB;
                    });

                    // Обновление Wi-Fi
                    var wifiSpeed = _monitorService.GetWifiSpeed();
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        WifiData.CurrentSpeed = wifiSpeed;
                        WifiData.AddValue(wifiSpeed, DateTime.Now);
                    });

                    // Обновление GPU (выделенная память)
                    var gpuMemory = _monitorService.GetGpuMemory();
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        GpuData.CurrentUsage = gpuMemory;
                        GpuData.AddValue(gpuMemory, DateTime.Now);
                    });

                    // Обновление дисков
                    var disks = _monitorService.GetDiskInfo();
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        // Удаляем диски, которых больше нет
                        var disksToRemove = Disks.Where(d => !disks.Any(newDisk => newDisk.Name == d.Name)).ToList();
                        foreach (var diskToRemove in disksToRemove)
                        {
                            Disks.Remove(diskToRemove);
                        }

                        // Обновляем существующие и добавляем новые
                        foreach (var disk in disks)
                        {
                            var existingDisk = Disks.FirstOrDefault(d => d.Name == disk.Name);
                            if (existingDisk != null)
                            {
                                existingDisk.FreeSpaceGB = disk.FreeSpaceGB;
                                existingDisk.TotalSpaceGB = disk.TotalSpaceGB;
                                existingDisk.Label = disk.Label;
                            }
                            else
                            {
                                Disks.Add(disk);
                            }
                        }
                    });

                    // Обновление системной информации
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        SystemInfo.LastUpdate = DateTime.Now;
                        StatusText = $"Обновлено: {DateTime.Now:HH:mm:ss}";
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Ошибка обновления данных: {ex.Message}");
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        StatusText = "Ошибка обновления";
                    });
                }
            });
        }

        private void ExecutePauseResume()
        {
            IsPaused = !IsPaused;
            if (_isPaused)
            {
                _updateTimer.Stop();
            }
            else
            {
                _updateTimer.Interval = TimeSpan.FromSeconds(_updateInterval);
                _updateTimer.Start();
            }
        }

        private void ExecuteResetGraphs()
        {
            CpuData.Clear();
            WifiData.Clear();
            GpuData.Clear();
            StatusText = "Графики сброшены";
        }

        private void ExecuteOpenFullscreen(string? parameter)
        {
            try
            {
                if (string.IsNullOrEmpty(parameter))
                    return;

                var fullscreenWindow = new FullscreenWindow(parameter, this);
                fullscreenWindow.Show();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка открытия полноэкранного режима: {ex.Message}");
            }
        }

        private void ExecuteSetInterval(string? parameter)
        {
            if (int.TryParse(parameter, out int interval) && UpdateIntervalOptions.Contains(interval))
            {
                UpdateInterval = interval;
            }
        }

        public void Dispose()
        {
            _updateTimer?.Stop();
            _monitorService?.Dispose();
        }
    }
}

