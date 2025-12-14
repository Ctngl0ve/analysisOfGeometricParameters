using analysisOfGeometricParameters.Abstractions;
using analysisOfGeometricParameters.Services;
using analysisOfGeometricParameters.ViewModels;
using analysisOfGeometricParameters.Views;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Extensions.DependencyInjection;

namespace analysisOfGeometricParameters
{
    /// <summary>
    /// Класс команды плагина для Autodesk Revit, реализующий интерфейс IExternalCommand.
    /// Отвечает за выполнение команды плагина: настройку контейнера зависимостей,
    /// регистрацию сервисов и отображение главного окна приложения.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    internal class AplicationPlaginCommand : IExternalCommand
    {
        /// <summary>
        /// Выполняет команду плагина. Настраивает контейнер зависимостей Microsoft.Extensions.DependencyInjection,
        /// регистрирует необходимые сервисы (IServiceSelection, IServiceGeometry, ViewModel и View),
        /// создает и отображает главное окно приложения.
        /// </summary>
        /// <param name="commandData">Данные команды, содержащие информацию о приложении и документе Revit.</param>
        /// <param name="message">Сообщение, возвращаемое в случае ошибки выполнения команды.</param>
        /// <param name="elements">Набор элементов, которые могут быть использованы для отображения предупреждений.</param>
        /// <returns>Результат выполнения команды: Result.Succeeded при успешном выполнении.</returns>
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            ServiceCollection services = new ServiceCollection();
            services.AddSingleton<ExternalCommandData>(commandData);
            services.AddSingleton<IServiceSelection, ServiceSelection>();
            services.AddSingleton<IServiceGeometry, ServiceGeometry>();
            services.AddSingleton<MainWindowViewModel, MainWindowViewModel>();
            services.AddSingleton<MainWindowViews, MainWindowViews>();
            var provider = services.BuildServiceProvider();

            var mainWindowniews = provider.GetService<MainWindowViews>();
            mainWindowniews.Show();
            return Result.Succeeded;
        }
    }

    /// <summary>
    /// Класс приложения плагина для Autodesk Revit, реализующий интерфейс IExternalApplication.
    /// Отвечает за инициализацию плагина при запуске Revit: создание вкладки и панели на ленте,
    /// а также добавление кнопки для запуска команды плагина.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class PlaginAplication : IExternalApplication
    {
        /// <summary>
        /// Выполняется при запуске Autodesk Revit. Создает вкладку "Организация" на ленте,
        /// создает панель "Общее" на этой вкладке и добавляет кнопку для запуска команды плагина.
        /// </summary>
        /// <param name="application">Объект приложения Revit, предоставляющий доступ к интерфейсу пользователя.</param>
        /// <returns>Результат инициализации: Result.Succeeded при успешном выполнении.</returns>
        public Result OnStartup(UIControlledApplication application)
        {
            application.CreateRibbonTab("Организация");
            var panel = application.CreateRibbonPanel("Организация", "Общее");
            var buttom = new PushButtonData("Button", "Кнопка",
                "C:\\ProgramData\\Autodesk\\Revit\\Addins\\2021\\analysisOfGeometricParameters\\analysisOfGeometricParameters.dll",
                "AplicationPlaginCommand.Command");

            panel.AddItem(buttom);
            return Result.Succeeded;
        }
        /// <summary>
        /// Выполняется при завершении работы Autodesk Revit. Используется для освобождения ресурсов
        /// и выполнения операций очистки при закрытии приложения.
        /// </summary>
        /// <param name="application">Объект приложения Revit, предоставляющий доступ к интерфейсу пользователя.</param>
        /// <returns>Результат завершения: Result.Succeeded при успешном выполнении.</returns>
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
