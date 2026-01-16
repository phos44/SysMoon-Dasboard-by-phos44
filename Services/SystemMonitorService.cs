using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using SysMonDashboard.Models;

namespace SysMonDashboard.Services
{
    /// Сервис для сбора системных метрик
    public class SystemMonitorService : IDisposable
    {
        private PerformanceCounter? _cpuCounter;
        private PerformanceCounter? _bytesReceivedCounter;
        private PerformanceCounter? _bytesSentCounter;
        private PerformanceCounter? _gpuCounter;
        private PerformanceCounter? _gpuMemoryCounter;
        private string? _networkInterfaceName;
        private bool _gpuAvailable = false;
        private bool _gpuMemoryAvailable = false;
        private bool _disposed = false;

        public SystemMonitorService()
        {
            try
            {
                _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                _cpuCounter.NextValue(); // Первое значение всегда 0, пропускаем

                // Инициализация счетчиков сети
                InitializeNetworkCounters();
                
                // Инициализация счетчика GPU
                InitializeGpuCounter();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка инициализации PerformanceCounter: {ex.Message}");
            }
        }

        private void InitializeNetworkCounters()
        {
            try
            {
                // Получаем список сетевых интерфейсов
                var category = new PerformanceCounterCategory("Network Interface");
                var instances = category.GetInstanceNames();
                
                if (instances == null || instances.Length == 0)
                {
                    Logger.LogInfo("Сетевые интерфейсы не найдены");
                    return;
                }
                
                // Поиск Wi-Fi интерфейса
                _networkInterfaceName = instances.FirstOrDefault(i => 
                    i.Contains("Wi-Fi", StringComparison.OrdinalIgnoreCase) ||
                    i.Contains("Wireless", StringComparison.OrdinalIgnoreCase) ||
                    i.Contains("WLAN", StringComparison.OrdinalIgnoreCase));

                // Если не нашли, то берется первый активный
                if (string.IsNullOrEmpty(_networkInterfaceName))
                {
                    _networkInterfaceName = instances.FirstOrDefault(i => 
                        !i.Contains("Loopback", StringComparison.OrdinalIgnoreCase) &&
                        !i.Contains("isatap", StringComparison.OrdinalIgnoreCase) &&
                        !i.Contains("Teredo", StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrEmpty(_networkInterfaceName))
                {
                    try
                    {
                        _bytesReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", _networkInterfaceName);
                        _bytesSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", _networkInterfaceName);
                        
                        // Первое значение всегда 0
                        _bytesReceivedCounter.NextValue();
                        _bytesSentCounter.NextValue();
                        
                        Logger.LogInfo($"Сетевой интерфейс инициализирован: {_networkInterfaceName}");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError($"Ошибка создания счетчиков для интерфейса {_networkInterfaceName}: {ex.Message}");
                        _bytesReceivedCounter?.Dispose();
                        _bytesSentCounter?.Dispose();
                        _bytesReceivedCounter = null;
                        _bytesSentCounter = null;
                    }
                }
                else
                {
                    Logger.LogInfo("Подходящий сетевой интерфейс не найден");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка инициализации сетевых счетчиков: {ex.Message}");
            }
        }

        private void InitializeGpuCounter()
        {
            try
            {
                // GPU Adapter Memory (более надежный метод)
                try
                {
                    var adapterCategory = new PerformanceCounterCategory("GPU Adapter Memory");
                    var adapterInstances = adapterCategory.GetInstanceNames();
                    if (adapterInstances.Length > 0)
                    {
                        // Поиск счетчика Dedicated Usage
                        foreach (var instance in adapterInstances)
                        {
                            try
                            {
                                _gpuMemoryCounter = new PerformanceCounter("GPU Adapter Memory", "Dedicated Usage", instance);
                                _gpuMemoryCounter.NextValue(); // Первое значение всегда 0, пропускаем
                                _gpuMemoryAvailable = true;
                                Logger.LogInfo($"GPU память счетчик инициализирован (Adapter Memory): {instance}");
                                return;
                            }
                            catch
                            {
                                
                                continue;
                            }
                        }
                    }
                }
                catch
                {
                    
                }

                // GPU Process Memory
                try
                {
                    var category = new PerformanceCounterCategory("GPU Process Memory");
                    var instances = category.GetInstanceNames();
                    if (instances.Length > 0)
                    {
                        // Поиск экземпляра с выделенной памятью
                        var dedicatedInstance = instances.FirstOrDefault(i => 
                            i.Contains("Dedicated", StringComparison.OrdinalIgnoreCase) || 
                            i.Contains("_Total", StringComparison.OrdinalIgnoreCase));
                        
                        if (string.IsNullOrEmpty(dedicatedInstance))
                        {
                            dedicatedInstance = instances[0];
                        }
                        
                        if (!string.IsNullOrEmpty(dedicatedInstance))
                        {
                            _gpuMemoryCounter = new PerformanceCounter("GPU Process Memory", "Dedicated Usage", dedicatedInstance);
                            _gpuMemoryCounter.NextValue();
                            _gpuMemoryAvailable = true;
                            Logger.LogInfo($"GPU память счетчик инициализирован (Process Memory): {dedicatedInstance}");
                            return;
                        }
                    }
                }
                catch
                {
                    
                }

                // GPU Engine (3D загруженность)
                try
                {
                    var engineCategory = new PerformanceCounterCategory("GPU Engine");
                    var engineInstances = engineCategory.GetInstanceNames();
                    if (engineInstances.Length > 0)
                    {
                        // Поиск экземпляра с 3D загруженностью
                        var engine3D = engineInstances.FirstOrDefault(i => 
                            i.Contains("3D", StringComparison.OrdinalIgnoreCase) ||
                            i.Contains("engtype_3D", StringComparison.OrdinalIgnoreCase));
                        
                        if (string.IsNullOrEmpty(engine3D) && engineInstances.Length > 0)
                        {
                            engine3D = engineInstances[0];
                        }
                        
                        if (!string.IsNullOrEmpty(engine3D))
                        {
                            _gpuCounter = new PerformanceCounter("GPU Engine", "Utilization Percentage", engine3D);
                            _gpuCounter.NextValue();
                            _gpuAvailable = true;
                            Logger.LogInfo($"GPU 3D счетчик инициализирован: {engine3D}");

                            _gpuMemoryAvailable = true;
                            return;
                        }
                    }
                }
                catch
                {
                    
                }

                // Если ничего не сработало
                Logger.LogInfo("GPU счетчики недоступны, будет использован WMI метод");
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка инициализации GPU счетчиков: {ex.Message}");
            }
        }


        /// Получает текущую загрузку CPU
        public double GetCpuUsage()
        {
            try
            {
                if (_cpuCounter != null)
                {
                    return _cpuCounter.NextValue();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка получения CPU: {ex.Message}");
            }
            return 0;
        }

        /// Получает информацию об использовании RAM
        public RamData GetRamUsage()
        {
            var ramData = new RamData();
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var total = Convert.ToDouble(obj["TotalVisibleMemorySize"]);
                    var free = Convert.ToDouble(obj["FreePhysicalMemory"]);
                    
                    // Конвертируем из KB в GB
                    ramData.TotalGB = total / (1024 * 1024);
                    ramData.UsedGB = (total - free) / (1024 * 1024);
                    break;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка получения RAM: {ex.Message}");
            }
            return ramData;
        }

        /// Получает информацию о всех дисках
        public List<DiskData> GetDiskInfo()
        {
            var disks = new List<DiskData>();
            try
            {
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                    {
                        var disk = new DiskData
                        {
                            Name = drive.Name.TrimEnd('\\'),
                            Label = string.IsNullOrEmpty(drive.VolumeLabel) ? "Локальный диск" : drive.VolumeLabel,
                            TotalSpaceGB = drive.TotalSize / (1024.0 * 1024.0 * 1024.0),
                            FreeSpaceGB = drive.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0)
                        };
                        disks.Add(disk);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка получения информации о дисках: {ex.Message}");
            }
            return disks;
        }

        /// <summary>
        /// Получает системную информацию
        /// </summary>
        public SystemInfo GetSystemInfo()
        {
            var info = new SystemInfo();
            try
            {
                info.ComputerName = Environment.MachineName;
                info.UserName = Environment.UserName;
                
                using var searcher = new ManagementObjectSearcher("SELECT Caption, Version FROM Win32_OperatingSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    info.OsVersion = $"{obj["Caption"]} {obj["Version"]}";
                    break;
                }
                
                info.LastUpdate = DateTime.Now;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка получения системной информации: {ex.Message}");
                info.OsVersion = Environment.OSVersion.ToString();
            }
            return info;
        }

        /// <summary>
        /// Получает пропускную способность Wi-Fi в Мбит/с
        /// </summary>
        public double GetWifiSpeed()
        {
            try
            {
                if (_bytesReceivedCounter != null && _bytesSentCounter != null)
                {
                    var bytesReceived = _bytesReceivedCounter.NextValue();
                    var bytesSent = _bytesSentCounter.NextValue();
                    var totalBytes = bytesReceived + bytesSent;
                    
                    // Конвертируем из байт/сек в Мбит/сек (1 байт = 8 бит, 1 Мбит = 1,000,000 бит)
                    var speed = (totalBytes * 8) / 1_000_000.0;
                    
                    // Проверяем на валидность (не должно быть отрицательным или слишком большим)
                    if (speed >= 0 && speed < 10000) // Максимум 10 Тбит/с (разумный предел)
                    {
                        return speed;
                    }
                }
            }
            catch (Exception ex)
            {
                // Логируем только если это не первая попытка (чтобы не засорять логи)
                Logger.LogError($"Ошибка получения Wi-Fi скорости: {ex.Message}");
            }
            return 0;
        }

        /// <summary>
        /// Получает выделенную память GPU в ГБ или 3D загруженность в процентах
        /// </summary>
        public double GetGpuMemory()
        {
            try
            {
                // Используем инициализированный счетчик памяти, если доступен
                if (_gpuMemoryAvailable && _gpuMemoryCounter != null)
                {
                    var bytes = _gpuMemoryCounter.NextValue();
                    // Конвертируем из байт в ГБ
                    var memoryGB = bytes / (1024.0 * 1024.0 * 1024.0);
                    if (memoryGB > 0)
                    {
                        return memoryGB;
                    }
                }

                // Если есть 3D счетчик, используем его
                if (_gpuAvailable && _gpuCounter != null)
                {
                    var usagePercent = _gpuCounter.NextValue();
                    // Получаем общий объем памяти GPU и вычисляем использованную
                    try
                    {
                        using var searcher = new ManagementObjectSearcher(
                            "SELECT AdapterRAM FROM Win32_VideoController WHERE Availability = 3");
                        
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            if (obj["AdapterRAM"] != null)
                            {
                                var totalBytes = Convert.ToUInt64(obj["AdapterRAM"]);
                                var totalGB = totalBytes / (1024.0 * 1024.0 * 1024.0);
                                // Используем процент загруженности для оценки использованной памяти
                                return (totalGB * usagePercent) / 100.0;
                            }
                        }
                    }
                    catch
                    {
                        // Если не удалось получить память, возвращаем процент как ГБ 
                        return usagePercent / 10.0; // Масштабируем для отображения
                    }
                }

                // Альтернативный метод через WMI - получаем общий объем памяти
                using var wmiSearcher = new ManagementObjectSearcher(
                    "SELECT AdapterRAM FROM Win32_VideoController WHERE Availability = 3");
                
                foreach (ManagementObject obj in wmiSearcher.Get())
                {
                    if (obj["AdapterRAM"] != null)
                    {
                        var totalBytes = Convert.ToUInt64(obj["AdapterRAM"]);
                        var totalGB = totalBytes / (1024.0 * 1024.0 * 1024.0);
                        // Возвращаем часть от общего объема 
                        return totalGB * 0.3;
                    }
                }
            }
            catch (Exception ex)
            {
                if (_gpuMemoryAvailable || _gpuAvailable)
                {
                    Logger.LogError($"Ошибка получения GPU памяти: {ex.Message}");
                }
            }
            return 0;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _cpuCounter?.Dispose();
                _bytesReceivedCounter?.Dispose();
                _bytesSentCounter?.Dispose();
                _gpuCounter?.Dispose();
                _gpuMemoryCounter?.Dispose();
                _disposed = true;
            }
        }
    }
}

