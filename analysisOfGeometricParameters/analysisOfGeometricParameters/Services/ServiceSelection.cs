using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace analysisOfGeometricParameters.Services
{
    /// <summary>
    /// Сервис для выбора элементов в документе Autodesk Revit.
    /// Предоставляет функциональность для интерактивного выбора пользователем элементов стены
    /// в активном документе Revit с использованием фильтра, ограничивающего выбор только стенами.
    /// </summary>
    public class ServiceSelection
    {
        private readonly ExternalCommandData _commandData;

        /// <summary>
        /// Инициализирует новый экземпляр класса ServiceSelection с указанными данными команды.
        /// </summary>
        /// <param name="commandData">Данные команды Revit, содержащие информацию о приложении и активном документе.</param>
        public ServiceSelection(ExternalCommandData commandData)
        {
            _commandData = commandData;
        }

        /// <summary>
        /// Получает выбранный элемент стены из активного документа Revit.
        /// Запрашивает у пользователя выбор элемента стены в интерфейсе Revit, используя фильтр WallFilter
        /// для ограничения выбора только стенами. В случае отмены выбора или ошибки возвращает null.
        /// </summary>
        /// <returns>Выбранный элемент стены (Wall) или null, если выбор был отменен или произошла ошибка.</returns>
        public Wall GetElementDoc()
        {
            try
            {
                Reference reference = _commandData.Application.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new WallFilter());
                Wall wall = _commandData.Application.ActiveUIDocument.Document.GetElement(reference) as Wall;
                return wall;
            }
            catch { return null; }

        }
    }
}
