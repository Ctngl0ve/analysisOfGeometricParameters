using analysisOfGeometricParameters.Models;
using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace analysisOfGeometricParameters.Abstractions
{
    /// <summary>
    /// Интерфейс сервиса для работы с геометрическими параметрами элементов в Autodesk Revit.
    /// Определяет контракт для получения геометрической информации о стенах, включая
    /// такие параметры как размеры, объем, площадь и другие характеристики.
    /// </summary>
    public interface IServiceGeometry
    {
        /// <summary>
        /// Получает геометрическую информацию о стене. Извлекает из элемента стены все необходимые
        /// геометрические параметры и возвращает их в виде структурированного объекта.
        /// </summary>
        /// <param name="element">Элемент стены, для которого необходимо получить геометрическую информацию.</param>
        /// <param name="controlThickness">Параметры контроля толщины стены для валидации.</param>
        /// <returns>Объект WallInfoGeometric, содержащий все геометрические параметры стены.</returns>
        WallInfoGeometric GetWallInfoGeometric(Wall element, ControlThickness controlThickness);
    }
}
