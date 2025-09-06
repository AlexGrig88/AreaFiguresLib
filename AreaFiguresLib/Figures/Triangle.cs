using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaFiguresLib.Figures
{
    /// <summary>
    /// Класс, представляющий треугольник и реализующий интерфейс IFigure
    /// </summary>
    public class Triangle : IFigure
    {
        // Длины сторон треугольника
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

        public Triangle(int a = 0, int b = 0, int c = 0)
        {
            A = a;
            B = b;
            C = c;
        }

        /// <summary>
        /// Метод для вычисления площади треугольника по формуле Герона
        /// </summary>
        /// <returns>Площадь треугоьника</returns
        public double CalcArea()
        {
            double halfP = (A + B + C) / 2; // Полупериметр
            return Math.Sqrt(halfP * (halfP - A) * (halfP - B) * (halfP - C));
        }

        /// <summary>
        /// Проверка на прямоугольность треугольника по теореме Пифагора
        /// </summary>
        public bool IsRightTriangle()
        {
            int[] sides = { A, B, C };
            Array.Sort(sides);  //Сортируем стороны, чтобы последняя была гипотенузой
            return Math.Pow(sides[0], 2) + Math.Pow(sides[1], 2) == Math.Pow(sides[2], 2);
        }
    }
}
