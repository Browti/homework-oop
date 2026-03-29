public class IntegerArray
{
    private readonly int[] _elements;
    private readonly int _length;

    public IntegerArray(int[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _elements = (int[])source.Clone();
        _length = _elements.Length;
    }

    public int Length => _length;

    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= _length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    $"Індекс має бути в діапазоні [0; {_length - 1}].");
            }

            return _elements[index];
        }
        set
        {
            if (index < 0 || index >= _length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    $"Індекс має бути в діапазоні [0; {_length - 1}].");
            }

            _elements[index] = value;
        }
    }

    public override string ToString() => "[" + string.Join(", ", _elements) + "]";
}

internal static class Program
{
    private static void Main()
    {
        var data = new IntegerArray(new[] { 10, 20, 30, 40, 50 });

        Console.WriteLine("Масив: " + data);
        Console.WriteLine($"Властивість Length (лише читання): {data.Length}");
        Console.WriteLine();

        Console.WriteLine("Доступ за валідними індексами:");
        for (var i = 0; i < data.Length; i++)
        {
            Console.WriteLine($"  data[{i}] = {data[i]}");
        }

        Console.WriteLine();
        Console.WriteLine("Зміна елемента data[2] = 999");
        data[2] = 999;
        Console.WriteLine("Після зміни: " + data);

        Console.WriteLine();
        Console.WriteLine("Спроба звернення за недопустимим індексом (перехоплення винятку):");
        try
        {
            _ = data[100];
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"  Перехоплено: {ex.GetType().Name}");
            Console.WriteLine($"  Повідомлення: {ex.Message}");
        }
    }
}
