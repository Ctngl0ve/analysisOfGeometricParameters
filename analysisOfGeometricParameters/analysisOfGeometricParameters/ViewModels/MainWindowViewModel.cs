using analysisOfGeometricParameters.Abstractions;
using analysisOfGeometricParameters.Models;
using analysisOfGeometricParameters.Services;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace analysisOfGeometricParameters.ViewModels
{
    /// <summary>
    /// ViewModel для главного окна приложения. Реализует паттерн MVVM и интерфейс INotifyPropertyChanged
    /// для уведомления представления об изменениях свойств. Управляет логикой взаимодействия пользователя
    /// с интерфейсом, обработкой выбора элементов стены и получением их геометрических параметров.
    /// </summary>
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Команда для выполнения действий со стенами. Используется для привязки к элементам управления
        /// в представлении (например, кнопкам) и выполнения логики обработки выбранных стен.
        /// </summary>
        public WallRelayCommand WallRelayCommand { get; }

        private readonly IServiceSelection _serviceSelection;
        private readonly IServiceGeometry _serviceGeometry;

        /// <summary>
        /// Инициализирует новый экземпляр класса MainWindowViewModel с указанными сервисами.
        /// </summary>
        /// <param name="serviceSelection">Сервис для выбора элементов в документе Revit.</param>
        /// <param name="serviceGeometry">Сервис для получения геометрических параметров элементов.</param>
        public MainWindowViewModel(IServiceSelection serviceSelection, IServiceGeometry serviceGeometry)
        {
            WallRelayCommand = new WallRelayCommand(OnWallRelayCommandExecute, CanWallRelayCommandExecute);
            _serviceSelection = serviceSelection;
            _serviceGeometry = serviceGeometry;
        }

        /// <summary>
        /// Событие, возникающее при изменении значения свойства. Реализует интерфейс INotifyPropertyChanged
        /// для уведомления представления об изменениях в модели представления.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Вызывает событие PropertyChanged для указанного свойства. Используется для уведомления
        /// представления об изменении значения свойства. Имя свойства определяется автоматически
        /// с помощью атрибута CallerMemberName, если не указано явно.
        /// </summary>
        /// <param name="propertyName">Имя измененного свойства. Если не указано, определяется автоматически.</param>
        public void OnCollectionChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }

        private WallInfoGeometric _wallInfoGeometric;
        /// <summary>
        /// Получает или задает геометрическую информацию о выбранной стене.
        /// Содержит такие параметры как название, тип, длина, высота, толщина, объем и площадь стены.
        /// При изменении значения автоматически уведомляет представление об изменении.
        /// </summary>
        public WallInfoGeometric WallInfoGeometric
        {
            get => _wallInfoGeometric;
            set
            {
                _wallInfoGeometric = value;
                OnCollectionChanged();
            }
        }
        private ControlThickness _controlThickness;

        /// <summary>
        /// Получает или задает параметры контроля толщины стены.
        /// Содержит лимит толщины и статус проверки. Используется для валидации
        /// геометрических параметров стены. При изменении значения автоматически уведомляет представление об изменении.
        /// </summary>
        public ControlThickness ControlThickness
        {
            get => _controlThickness;
            set
            {
                _controlThickness = value;
                OnCollectionChanged();
            }
        }

        /// <summary>
        /// Обработчик выполнения команды WallRelayCommand. Выполняется при вызове команды из интерфейса.
        /// Получает выбранный элемент стены через сервис выбора, затем получает его геометрические параметры
        /// через сервис геометрии и обновляет свойство WallInfoGeometric.
        /// </summary>
        /// <param name="parameter">Параметр команды, переданный из представления.</param>
        public void OnWallRelayCommandExecute(object parameter)
        {
            Wall element = _serviceSelection.GetElementDoc();
            if (element != null) { return; }

            WallInfoGeometric = _serviceGeometry.GetWallInfoGeometric(element, _controlThickness);
        }

        /// <summary>
        /// Определяет, может ли команда WallRelayCommand быть выполнена в текущий момент.
        /// В текущей реализации всегда возвращает true, что означает, что команда всегда доступна для выполнения.
        /// </summary>
        /// <param name="parameter">Параметр команды, переданный из представления.</param>
        /// <returns>Всегда возвращает true, указывая что команда может быть выполнена.</returns>
        public bool CanWallRelayCommandExecute(object parameter) => true;
    }

}

