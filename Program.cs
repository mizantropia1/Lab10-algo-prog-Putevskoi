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



Console.WriteLine();
Console.WriteLine("Шаг 3. Исходный код.");
string[] students = { "Аня", "Ярослав", "Вика" };

foreach (string student in students) {
    Console.WriteLine(student);
}



Console.WriteLine();
Console.WriteLine("Шаг 3. Выполненное задание.");
string[] students1 = { "Аня", "Ярослав", "Вика" };
int count1 = 0;

foreach (string student1 in students1) {
    Console.WriteLine(student1);
    count1++;
}

Console.WriteLine($"Всего учеников: {count1}");



// Console.WriteLine();
// Console.WriteLine("Шаг 4. Исходный код.");
// int[] points = { 10, 20, 15 };

// foreach (int point in points) {
//     point = point + 5;
// }



Console.WriteLine();
Console.WriteLine("Шаг 4. Выполненное задание.");
int[] points = { 10, 20, 15 };

for (int i = 0; i < points.Length; i++) {
    points[i] = points[i] + 5;
}

foreach (int point in points) {
    Console.WriteLine(point);
}



Console.WriteLine();
Console.WriteLine("Шаг 5. Исходный код.");
string[] students2 = { "Аня", "Борис", "Вика" };
int number2 = 1;

foreach (string student2 in students2) {
    Console.WriteLine($"{number2}. {student2}");
    number2++;
}



Console.WriteLine();
Console.WriteLine("Задача А.");
int[] numbers3 = { 6, 7, 1, 2, 9 };
int sum3 = 0;

foreach (int n in numbers3) {
    Console.WriteLine(n);
    sum3 += n;
}

Console.WriteLine($"Сумма: {sum3}");



Console.WriteLine();
Console.WriteLine("Задача Б.");
string[] days = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };

foreach (string day in days) {
    Console.WriteLine(day + "!");
}



Console.WriteLine();
Console.Write("Введите свою фамилию: "); 
string surname = Console.ReadLine()!.Trim(); 
if (string.IsNullOrEmpty(surname)) { 
Console.WriteLine("Фамилия не введена. Завершение работы."); 
return; 
} 
Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear); 
var assigned = Enumerable.Range(1, 10) 
.OrderBy(_ => rnd.Next()) 
.Take(2) 
.OrderBy(x => x) 
.ToList();
Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");



Console.WriteLine();
Console.WriteLine("Вариант 3. Подсчёт согласных букв.");
string word = "Программирование";
int count2 = 0;

foreach (char letter in word) {
    if (letter == 'а' || letter == 'е' || letter == 'ё' || letter == 'и' ||
        letter == 'о' || letter == 'у' || letter == 'ы' || letter == 'э' ||
        letter == 'ю' || letter == 'я' ||
        letter == 'А' || letter == 'Е' || letter == 'Ё' || letter == 'И' ||
        letter == 'О' || letter == 'У' || letter == 'Ы' || letter == 'Э' ||
        letter == 'Ю' || letter == 'Я') {
} else {
        count2++;
    }
}

Console.WriteLine($"Слово: {word}");
Console.WriteLine($"Количество согласных букв: {count2}");



Console.WriteLine();
Console.WriteLine("Вариант 5. Поиск элемента.");
string[] books = { "Война и мир", "Мастер и Маргарита", "Преступление и наказание"};
string search = "Война и мир";
bool found = false;

foreach (string book in books) {
    if (book == search) {
        found = true;
    }
}

if (found) {
    Console.WriteLine("Найдено");
} else {
    Console.WriteLine("Не найдено");
}



Console.WriteLine();
Console.WriteLine("Дополнительное задание. Журнал оценок класса.");
string[] names5 = { "Аня", "Борис", "Вика", "Дима" };
int[] grades5 = { 4, 5, 3, 5 };
int sum5 = 0;
int max = grades5[0];
string bestStudent5 = names5[0];

for (int i = 0; i < names5.Length; i++) {
    Console.WriteLine($"{names5[i]} — {grades5[i]}");
    sum5 = sum5 + grades5[i];

    if (grades5[i] > max) {
        max = grades5[i];
        bestStudent5 = names5[i];
    }
}

double average5 = (double)sum5 / grades5.Length;

Console.WriteLine($"Средний балл: {average5}");
Console.WriteLine($"Лучший ученик: {bestStudent5} ({max})");