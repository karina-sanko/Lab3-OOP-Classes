// С11 - 9: Визначити клас НІП (неігрових персонажів, англ. NPC),
// який складається як мінімум з 5-и полів.
// Відсортувати масив, за одним з полів за зростанням, а за іншим — за спаданням,
// використовуючи при цьому стандартні засоби сортування ().
// Після цього знайти в масиві об’єкт, який ідентичний заданому.

using Lab3_Classes;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        // Визначення варіанту
        int variant = 20;
        Console.WriteLine($"Номер варіанту: {variant}");
        Console.WriteLine($"C11: {variant % 11}");

        // Перевірка логіки програми
        NPC[] characters = {
            new NPC("ФІОТівець з мерчем", 19, "чарівник", "головний сюжет", true),
            new NPC("Василько", 35, "людина", "вступ", false),
            new NPC("Василько", 45, "людина", "вступ", false),
            new NPC("Дантес", 45, "людина", "вступ", false),
            new NPC("Серафікус", 3000, "ельф", "головний сюжет", true),
            new NPC("ФІОТівець", 17, "людина", "вступ", true),
            new NPC("Негідник", 500, "чудовисько", "фінальна битва", false),
            new NPC("Негідник", 40, "чудовисько", "печера монстрів", true)
        };

        Console.WriteLine("Початковий список:");
        foreach (NPC npc in characters)
        {
            Console.WriteLine(npc.ToTable());
        }

        Array.Sort(characters);
        Console.WriteLine("\nВідсортований список:");
        foreach (NPC npc in characters)
        {
            Console.WriteLine(npc);
        }

        NPC obj = new("ФІОТівець з мерчем", 19, "чарівник", "головний сюжет", true);
        Console.WriteLine($"\nПошук ідентичного об'єкту: \n {obj.ToTable()}");

        bool exists = characters.Any(p => p.Equals(obj));

        Console.WriteLine("\nРезультат:");
        if (exists)
            Console.WriteLine("Знайдено");
        else Console.WriteLine("Не знайдено");
    }
}