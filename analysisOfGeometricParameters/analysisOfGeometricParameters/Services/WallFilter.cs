using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace analysisOfGeometricParameters.Services
{
    /// <summary>
    /// Фильтр выбора элементов для Autodesk Revit, реализующий интерфейс ISelectionFilter.
    /// Ограничивает выбор элементов только стенами (Wall), исключая все остальные типы элементов
    /// и ссылки на грани элементов. Используется при интерактивном выборе элементов пользователем.
    /// </summary>
    internal class WallFilter : ISelectionFilter
    {
        /// <summary>
        /// Определяет, разрешен ли выбор указанного элемента. В данной реализации
        /// разрешает выбор только элементов типа Wall (стена).
        /// </summary>
        /// <param name="elem">Элемент, для которого проверяется возможность выбора.</param>
        /// <returns>true, если элемент является стеной (Wall); иначе false.</returns>
        public bool AllowElement(Element elem)
        {
            return elem is Wall;
        }

        /// <summary>
        /// Определяет, разрешен ли выбор ссылки на грань элемента в указанной позиции.
        /// В данной реализации всегда возвращает false, запрещая выбор ссылок на грани.
        /// </summary>
        /// <param name="reference">Ссылка на элемент или его грань.</param>
        /// <param name="position">Позиция в трехмерном пространстве, где была выполнена попытка выбора.</param>
        /// <returns>Всегда возвращает false, запрещая выбор ссылок на грани элементов.</returns>
        public bool AllowReference(Reference reference, XYZ position)
        {
            return false;
        }
    }
}
