using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract11_2
{
    class ComplexNumber
    {
        public double Re; //действительная часть
        public double Im; //мнимая часть

        // Конструктор
        public ComplexNumber(double re, double im)
        {
            Re = re;
            Im = im;
        }

        // Сложение
        public ComplexNumber Add(ComplexNumber b)
        {
            return new ComplexNumber(Re + b.Re, Im + b.Im);
        }

        // Вычитание
        public ComplexNumber Sub(ComplexNumber b)
        {
            return new ComplexNumber(Re - b.Re, Im - b.Im);
        }

        // Умножение
        public ComplexNumber Mul(ComplexNumber b)
        {
            return new ComplexNumber(
                Re * b.Re - Im * b.Im,
                Re * b.Im + Im * b.Re
            );
        }

        // Деление
        public ComplexNumber Div(ComplexNumber b)
        {
            double d = b.Re * b.Re + b.Im * b.Im;

            if (d == 0)
                throw new Exception("Деление на ноль");

            return new ComplexNumber(
                (Re * b.Re + Im * b.Im) / d,
                (Im * b.Re - Re * b.Im) / d
            );
        }

        // Сопряжение
        public ComplexNumber Conj()
        {
            return new ComplexNumber(Re, -Im);
        }

        // Возведение в квадрат
        public ComplexNumber Pow2()
        {
            return this.Mul(this);
        }

        // Корень (упрощённый)
        public ComplexNumber Sqrt()
        {
            double r = Math.Sqrt(Math.Sqrt(Re * Re + Im * Im));
            return new ComplexNumber(r, 0);
        }

        // Строка для вывода
        public string Show()
        {
            return Re + (Im >= 0 ? " + " : " - ") + Math.Abs(Im) + "i";
        }
    }
}
