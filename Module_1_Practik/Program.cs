Task8();

static void Task1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("\tbeing right is what gets you into real trouble.");
            Console.WriteLine("Bjarne Stroustrup");
        }

static void Task2()
{

    int summa = 0;
    int dobytok = 1;
    int max = int.MinValue;
    int min = int.MaxValue;
    
    for(int i = 1; i <= 5; i++){
        Console.Write($"Введіть число №{i}: ");
        int Number = int.Parse(Console.ReadLine());
        
        summa += Number;
        dobytok *= Number;
        
        if(Number > max){
            max = Number;
        }

        if (Number < min)
        {
            min = Number;
        }
    }
    Console.WriteLine($"Сума чисел: {summa} ");
    Console.WriteLine($"Максимальне число: {max}");
    Console.WriteLine($"Мінімальне число: {min}");
    Console.WriteLine($"Добуток чисел: {dobytok}");
}

static void Task3()
{
    Console.Write("Введіть 6-ти значне число: ");
    int number = int.Parse(Console.ReadLine());

    int reverse = 0;

    while (number > 0)
    {
        int digit = number % 10;
        reverse = reverse * 10 + digit;
        number /= 10;
    }
    Console.Write($"Перевернутий номер: {reverse}");
}

static void Task4()
{
    Console.Write("Введіть початок діапазону: ");
    int start = int.Parse(Console.ReadLine());

    Console.Write("Введіть кінець діапазону: ");
    int end = int.Parse(Console.ReadLine());
    
    if (start > end)
    {
        int temp = start;
        start = end;
        end = temp;
    }

    int a = 0;
    int b = 1;

    Console.WriteLine("Числа Фібоначчі:");

    while (a <= end)
    {
        if (a >= start)
        {
            Console.Write(a + " ");
        }

        int next = a + b;
        a = b;
        b = next;
    }
}

static void Task5()
{
    Console.Write("Введіть A: ");
    int A = int.Parse(Console.ReadLine());

    Console.Write("Введіть B: ");
    int B = int.Parse(Console.ReadLine());

    for (int i = A; i <= B; i++)
    {
        for (int j = 1; j <= i; j++)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine();
    }
}

static void Task6()
{
    Console.Write("Введіть довжину лінії: ");
    int line = int.Parse(Console.ReadLine());
    
    Console.Write("Введіть символ: ");
    char symbol = char.Parse(Console.ReadLine());
    
    Console.Write("1 - Горизонтальна | 2 - Вертикальна: ");
    int direction = int.Parse(Console.ReadLine());

    for (int i = 1; i <= line; i++)
    {
        if (direction == 1)
        {
            Console.Write(symbol + " ");
        }
        else if (direction == 2)
        {
            Console.WriteLine(symbol + " ");
        }
    }
    
}

static void Task7()
{
    Console.Write("Введіть число N: ");
    int N = int.Parse(Console.ReadLine());
    
    Console.WriteLine("Поліндром: ");

    for (int i = 1; i <= N; i++)
    {
        int num = i;
        int reverse = 0;
        
        while (num > 0)
            {
            reverse = reverse * 10 + num % 10;
            num /= 10;
            }

        if (i == reverse)
        {
            Console.Write(i + " ");
        }
    }    
}

static void Task8()
{
    Console.Write("Введіть число N: ");
    int N = int.Parse(Console.ReadLine());

    for (int a = 1; a <= N; a++)
    {
        for (int b = 1; b <= a; b++)
        {
            Console.Write(b + " ");
        }
        Console.WriteLine();
    }
}

