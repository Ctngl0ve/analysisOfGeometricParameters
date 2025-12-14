using Autodesk.Revit.DB;

namespace analysisOfGeometricParameters.Abstractions
{
    /// <summary>
    /// Интерфейс сервиса для выбора элементов в документе Autodesk Revit.
    /// Предоставляет метод для получения выбранного элемента стены из активного документа.
    /// </summary>
    public interface IServiceSelection
    {
        /// <summary>
        /// Получает выбранный элемент стены из активного документа Revit.
        /// Позволяет пользователю выбрать стену в интерфейсе Revit и возвращает соответствующий объект Wall.
        /// </summary>
        /// <returns>Выбранный элемент стены (Wall) или null, если выбор был отменен или произошла ошибка.</returns>
        Wall GetElementDoc();
    }
}
