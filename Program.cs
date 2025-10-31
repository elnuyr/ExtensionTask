using ExtensionTask;

Console.WriteLine("Bir eded daxil edin:");
int num = int.Parse(Console.ReadLine());
Console.WriteLine($"Tek eded? {num.IsOdd()}");
Console.WriteLine($"Cut eded? {num.IsEven()}");
string text = "";
while (string.IsNullOrWhiteSpace(text))
{
    Console.WriteLine("\nBir metn daxil edin:");
    text = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(text))
        Console.WriteLine("Metn boş ola bilmez, yeniden cehd et!");
}
Console.WriteLine($"Reqem var? {text.HasDigit()}");
Console.WriteLine($"Capitalize netice: {text.Capitalize()}");
string password = "";
while (true)
{
    Console.WriteLine("\nPassword daxil edin:");
    password = Console.ReadLine();

    if (password.CheckPassword())
    {
        Console.WriteLine("Password duzgundur!");
        break;
    }
    else
    {
        Console.WriteLine("Password teleblere uyğun deyil!");
        Console.WriteLine("Password en azı 8 simvol olmalı, 1 boyuk herf, 1 kiçik herf və 1 reqem daxil olmalıdır.");
        Console.WriteLine("Yeniden cehd et!");
    }
}
Console.WriteLine("\nCustom Substring üçün başlanğıc index daxil edin:");
int startIndex = int.Parse(Console.ReadLine());
Console.WriteLine("Custom Substring üçün uzunluq daxil edin :");
int length = int.Parse(Console.ReadLine());
Console.WriteLine($"Nətice: {text.CustomSubstring(startIndex, length)}");
Console.WriteLine("\nCustom Contains yoxlamaq üçün alt metn daxil edin:");
string sub = Console.ReadLine();
Console.WriteLine($"Metnin içinde '{sub}' var? {text.CustomContains(sub)}");

