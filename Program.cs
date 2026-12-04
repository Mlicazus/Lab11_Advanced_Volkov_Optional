// Часть 1. List<T>

using System.Net.Sockets;

List<string> students = ["Иван", "Пётр", "Анна"];
System.Console.WriteLine($"Кол-во студентов: {students.Count}");
students.Add("Борис");
students.Remove("Пётр");
System.Console.WriteLine($"Первый студент: {students[0]}");
System.Console.Write("Есть ли в списке студент Игорь: ");
System.Console.ReadLine(students.Contains("Игорь") ? "Есть" : "Нет");
foreach (string name in students)
{
    System.Console.WriteLine(name);
}