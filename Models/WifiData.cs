using System;
using System.Collections.ObjectModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace SysMonDashboard.Models
{
    /// Модель данных Wi-Fi пропускной способности
    public class WifiData : NotifyPropertyChanged
    {
        private double _currentSpeed;
        private readonly ObservableCollection<ISeries> _series;
        private readonly ObservableCollection<double> _values;

        public WifiData()
        {
            _values = new ObservableCollection<double>();
            _series = new ObservableCollection<ISeries>
            {
                new LineSeries<double>
                {
                    Values = _values,
                    GeometrySize = 0,
                    Fill = null,
                    LineSmoothness = 0.5
                }
            };
        }

        public double CurrentSpeed
        {
            get => _currentSpeed;
            set
            {
                if (SetProperty(ref _currentSpeed, value))
                {
                    OnPropertyChanged(nameof(DisplayText));
                }
            }
        }

        public ObservableCollection<ISeries> Series => _series;

        public string DisplayText => $"Скорость: {_currentSpeed:F2} Мбит/с";

        /// Добавляет новое значение в историю (максимум 60 точек)
        public void AddValue(double value, DateTime timestamp)
        {
            _values.Add(value);
            
            // Ограничиваем до 60 точек
            if (_values.Count > 60)
            {
                _values.RemoveAt(0);
            }
        }

        /// Очищает историю данных
        public void Clear()
        {
            _values.Clear();
        }
    }
}

