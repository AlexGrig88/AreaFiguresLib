using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaFiguresLib.Figures
{
    /// <summary>
    /// Класс, представляющий круг и реализующий интерфейс IFigure
    /// </summary>
    public class Circle : IFigure
    {
        // Радиус круга
        public double Radius { get; set; }

        public Circle(double radius = 0.0) => Radius = radius;


        /// <summary>
        /// Метод для вычисления площади круга
        /// </summary>
        /// <returns>Площадь круга</returns>
        public double CalcArea() => Math.PI * Radius * Radius;
    }
}
