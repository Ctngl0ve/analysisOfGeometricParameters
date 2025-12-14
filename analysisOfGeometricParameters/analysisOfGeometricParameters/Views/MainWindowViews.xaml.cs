using analysisOfGeometricParameters.ViewModels;
using System.Windows;

namespace analysisOfGeometricParameters.Views
{
    /// <summary>
    /// Главное окно приложения для анализа геометрических параметров элементов в Autodesk Revit.
    /// Предоставляет пользовательский интерфейс для выбора стен и отображения их геометрических характеристик.
    /// Реализует паттерн MVVM, используя MainWindowViewModel в качестве контекста данных.
    /// </summary>
    public partial class MainWindowViews : Window
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса MainWindowViews с указанной моделью представления.
        /// Устанавливает модель представления в качестве контекста данных окна для привязки данных.
        /// </summary>
        /// <param name="mainWindowViewModel">Модель представления, содержащая логику и данные для главного окна.</param>
        public MainWindowViews(MainWindowViewModel mainWindowViewModel)
        {
            this.DataContext = mainWindowViewModel;
            InitializeComponent();
        }
    }
}
