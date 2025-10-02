using System;

// по зд: Класс равнобедренный треугольник
public class IsoscelesTriangle
{
    private double baseLength;    // Длина основания
    private double vertexAngle;   // Угол при вершине в градусах

    // по зд: Метод инициализации всех полей
    public void Init(double baseVal, double angle)
    {
        // по зд: Защита от ошибок - проверка корректности значений
        if (baseVal <= 0)
        {
            throw new ArgumentException("Длина основания должна быть положительной");
        }
        if (angle <= 0 || angle >= 180)
        {
            throw new ArgumentException("Угол при вершине должен быть между 0 и 180 градусами");
        }
        baseLength = baseVal;
        vertexAngle = angle;
    }

    // по зд: Ввод с клавиатуры всех полей
    public void Read()
    {
        Console.Write("Введите длину основания: ");
        baseLength = double.Parse(Console.ReadLine());

        // по зд: Защита от ошибок - проверка деления на ноль и корректности значений
        if (baseLength <= 0)
        {
            throw new ArgumentException("Длина основания должна быть положительной");
        }

        Console.Write("Введите угол при вершине (в градусах): ");
        vertexAngle = double.Parse(Console.ReadLine());

        if (vertexAngle <= 0 || vertexAngle >= 180)
        {
            throw new ArgumentException("Угол при вершине должен быть между 0 и 180 градусами");
        }
    }

    // по зд: Вывод на экран всех полей - заменен на метод ToString()
    public override string ToString()
    {
        return $"Равнобедренный треугольник:\n" +
               $"  Основание: {baseLength}\n" +
               $"  Угол при вершине: {vertexAngle} градусов\n" +
               $"  Периметр: {CalculatePerimeter():F2}";
    }

    // Метод для вычисления периметра
    public double CalculatePerimeter()
    {
        // Вычисляем боковые стороны через основание и угол
        double radians = vertexAngle * Math.PI / 180.0; // Перевод в радианы
        double sideLength = (baseLength / 2.0) / Math.Sin(radians / 2.0);
        return baseLength + 2 * sideLength;
    }

    // Геттеры для доступа к полям
    public double GetBaseLength()
    {
        return baseLength;
    }

    public double GetVertexAngle()
    {
        return vertexAngle;
    }

    // по зд: Функция сложения двух треугольников (сумма полей)
    public IsoscelesTriangle Add(IsoscelesTriangle t1, IsoscelesTriangle t2)
    {
        IsoscelesTriangle result = new IsoscelesTriangle();

        // Суммируем поля
        double sumBase = t1.GetBaseLength() + t2.GetBaseLength();
        double sumAngle = t1.GetVertexAngle() + t2.GetVertexAngle();

        // Проверяем корректность результата
        if (sumBase <= 0)
        {
            throw new ArgumentException("Суммарная длина основания должна быть положительной");
        }
        // Угол при вершине должен быть в пределах (0, 180)
        if (sumAngle <= 0 || sumAngle >= 180)
        {
            throw new ArgumentException("Суммарный угол при вершине должен быть между 0 и 180 градусами");
        }

        result.Init(sumBase, sumAngle);
        return result;
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // по зд: Создание статических объектов
            IsoscelesTriangle triangle1 = new IsoscelesTriangle();
            IsoscelesTriangle triangle2 = new IsoscelesTriangle();

            Console.WriteLine("--- Ввод данных для первого треугольника ---");
            triangle1.Read();
            Console.WriteLine();
            Console.WriteLine("Первый треугольник:");
            Console.WriteLine(triangle1.ToString()); // Используем ToString() вместо Display()
            Console.WriteLine();

            Console.WriteLine("--- Ввод данных для второго треугольника ---");
            triangle2.Read();
            Console.WriteLine();
            Console.WriteLine("Второй треугольник:");
            Console.WriteLine(triangle2.ToString()); // Используем ToString() вместо Display()
            Console.WriteLine();

            // по зд: Демонстрация работы функции add
            Console.WriteLine("--- Сложение двух треугольников ---");
            IsoscelesTriangle sumTriangle = triangle1.Add(triangle1, triangle2);
            Console.WriteLine(sumTriangle.ToString()); // Используем ToString() вместо Display()
            Console.WriteLine();

            // по зд: Динамический объект с использованием new
            Console.WriteLine("--- Создание динамического объекта ---");
            IsoscelesTriangle dynamicTriangle = new IsoscelesTriangle();
            Console.WriteLine("Введите данные для динамического треугольника:");
            dynamicTriangle.Read(); // Вызов метода через ->
            Console.WriteLine();
            Console.WriteLine("Динамический объект:");
            Console.WriteLine(dynamicTriangle.ToString()); // Используем ToString() вместо Display()

            // по зд: Вызов метода через (*)
            Console.WriteLine($"Периметр динамического объекта: {dynamicTriangle.CalculatePerimeter():F2}");
            Console.WriteLine();

            // по зд: Динамический массив объектов
            Console.WriteLine("--- Создание динамического массива объектов ---");
            Console.Write("Введите количество треугольников в массиве: ");
            int arraySize = int.Parse(Console.ReadLine());

            if (arraySize <= 0)
            {
                throw new ArgumentException("Размер массива должен быть положительным");
            }

            IsoscelesTriangle[] triangleArray = new IsoscelesTriangle[arraySize];

            // Создание и ввод данных для каждого элемента массива
            for (int i = 0; i < arraySize; i++)
            {
                triangleArray[i] = new IsoscelesTriangle();
                Console.WriteLine();
                Console.WriteLine($"=== Треугольник {i + 1} ===");
                triangleArray[i].Read();
            }

            // Вывод элементов массива
            Console.WriteLine();
            Console.WriteLine("--- Все треугольники в массиве ---");
            for (int i = 0; i < arraySize; i++)
            {
                Console.WriteLine($"Треугольник {i + 1}:");
                Console.WriteLine(triangleArray[i].ToString()); // Используем ToString() вместо Display()
                Console.WriteLine();
            }

            Console.WriteLine("Память успешно освобождена!");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }
    }
}