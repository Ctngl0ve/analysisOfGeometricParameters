using Autodesk.Revit.DB;

namespace analysisOfGeometricParameters.Models
{
    /// <summary>
    /// Модель данных, содержащая геометрическую информацию о стене в Autodesk Revit.
    /// Хранит все основные геометрические параметры стены: название, тип, размеры,
    /// объем и площадь для последующего отображения в пользовательском интерфейсе.
    /// </summary>
    public class WallInfoGeometric
    {
        /// <summary>
        /// Получает или задает название элемента стены в документе Revit.
        /// </summary>
        public string wallName { get; set; }
        /// <summary>
        /// Получает или задает название типа стены (категория элемента) в документе Revit.
        /// </summary>
        public string wallNameType { get; set; }
        /// <summary>
        /// Получает или задает длину стены в миллиметрах.
        /// </summary>
        public double wallLength { get; set; }
        /// <summary>
        /// Получает или задает высоту стены в миллиметрах.
        /// </summary>
        public double wallHeight { get; set; }
        /// <summary>
        /// Получает или задает толщину стены в миллиметрах.
        /// </summary>
        public double wallTickness { get; set; }
        /// <summary>
        /// Получает или задает объем стены в кубических миллиметрах.
        /// </summary>
        public double wallVolume { get; set; }
        /// <summary>
        /// Получает или задает общую площадь всех граней стены в квадратных единицах внутренней системы координат Revit.
        /// </summary>
        public double wallArea { get; set; }
        //public int wallGetHashCode {  get; set; }
        /// <summary>
        /// Получает или задает уникальный идентификатор элемента стены в документе Revit.
        /// </summary>
        public ElementId wallElementId { get; set; }
    }
}
