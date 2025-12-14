using analysisOfGeometricParameters.Abstractions;
using analysisOfGeometricParameters.Models;
using Autodesk.Revit.DB;
using System.Linq;

namespace analysisOfGeometricParameters.Services
{
    /// <summary>
    /// Сервис для работы с геометрическими параметрами элементов в Autodesk Revit.
    /// Реализует интерфейс IServiceGeometry и предоставляет методы для извлечения
    /// геометрических характеристик стен, таких как длина, высота, толщина, объем и площадь.
    /// </summary>
    internal class ServiceGeometry : IServiceGeometry
    {
        /// <summary>
        /// Получает геометрическую информацию о стене. Извлекает из элемента стены такие параметры
        /// как название типа, название элемента, длина, высота, толщина, объем и площадь.
        /// Все значения конвертируются из внутренних единиц Revit в миллиметры для удобства отображения.
        /// </summary>
        /// <param name="element">Элемент стены, для которого необходимо получить геометрическую информацию.</param>
        /// <param name="controlThickness">Параметры контроля толщины стены (в текущей реализации не используется).</param>
        /// <returns>Объект WallInfoGeometric, содержащий все геометрические параметры стены.</returns>
        public WallInfoGeometric GetWallInfoGeometric(Wall element, ControlThickness controlThickness)
        {
            double AreaSolid = AllAreaSolidElement(element);

            return new WallInfoGeometric()
            {
                wallNameType = element.Category.Name,
                wallName = element.Name,
                wallLength = UnitUtils.ConvertFromInternalUnits((element.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH)).AsDouble(), UnitTypeId.Millimeters),
                wallHeight = UnitUtils.ConvertFromInternalUnits((element.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)).AsDouble(), UnitTypeId.Millimeters),
                wallTickness = UnitUtils.ConvertFromInternalUnits((element.LookupParameter("Толщина")).AsDouble(), UnitTypeId.Millimeters),
                wallVolume = UnitUtils.ConvertFromInternalUnits((element.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED)).AsDouble(), UnitTypeId.Millimeters),
                wallArea = AreaSolid

            };
        }

        /// <summary>
        /// Вычисляет общую площадь всех граней твердого тела элемента стены.
        /// Получает геометрию элемента, фильтрует только валидные твердые тела (с объемом больше 0.001),
        /// и суммирует площади всех граней всех твердых тел.
        /// </summary>
        /// <param name="element">Элемент стены, для которого необходимо вычислить общую площадь граней.</param>
        /// <returns>Общая площадь всех граней твердого тела элемента в квадратных единицах внутренней системы координат Revit.</returns>
        public double AllAreaSolidElement(Wall element)
        {
            double faceArea = 0;

            Options options = new Options();
            var solids = element.get_Geometry(options)
                  .Where(g => g is Solid)
                  .OfType<Solid>()
                  .Where(g => g.Volume > 0.001)
                  .ToList();

            foreach (var solid in solids)
            {
                foreach (Face solidface in solid.Faces)
                {

                    faceArea += solidface.Area;
                }
            }
            return faceArea;
        }
    }
}
