Console.WriteLine("Шаг 1. Исходный код.");
string subject = "Программирование";

foreach (char letter in subject) {
    Console.WriteLine(letter);
}



Console.WriteLine();
Console.WriteLine("Шаг 1. Выполненное задание.");
string subject1 = "Программирование";
foreach (char letter1 in subject1) {
    Console.WriteLine(letter1);
}
Console.WriteLine($"Количество букв: {subject1.Length}");



Console.WriteLine();
Console.WriteLine("Шаг 2. Исходный код.");
int[] grades = { 4, 5, 3, 5, 4 };

foreach (int grade in grades) {
    Console.WriteLine(grade);
}




Console.WriteLine();
Console.WriteLine("Шаг 2. Выполненное задание.");
int[] grades1 = { 4, 5, 3, 5, 4 };
int sum1 = 0;

foreach (int grade1 in grades1) {
    Console.WriteLine(grade1);
    sum1 += grade1;
}

double average1 = (double)sum1 / grades1.Length;

Console.WriteLine($"Сумма: {sum1}");
Console.WriteLine($"Средний балл: {average1}");