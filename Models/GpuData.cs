using System;
using System.Collections.ObjectModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace SysMonDashboard.Models
{
    /// Модель данных GPU загруженности

    public class GpuData : NotifyPropertyChanged
    {
        private double _currentUsage;
        private readonly ObservableCollection<ISeries> _series;
        private readonly ObservableCollection<double> _values;

        public GpuData()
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

        public double CurrentUsage
        {
            get => _currentUsage;
            set
            {
                if (SetProperty(ref _currentUsage, value))
                {
                    OnPropertyChanged(nameof(UsageColor));
                    OnPropertyChanged(nameof(DisplayText));
                }
            }
        }

        public ObservableCollection<ISeries> Series => _series;

        public string UsageColor
        {
            get
            {
                // Для памяти GPU: зеленый < 2 ГБ, желтый < 4 ГБ, красный >= 4 ГБ
                if (_currentUsage < 2) return "#4CAF50"; // Зеленый
                if (_currentUsage < 4) return "#FFC107"; // Желтый
                return "#F44336"; // Красный
            }
        }

        public string DisplayText => $"Выделенная память: {_currentUsage:F2} ГБ";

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

