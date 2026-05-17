int? age = null;
var name = "Ahmet";
Console.WriteLine("age değişkeninin tipi: " + age?.GetType());
Console.WriteLine("name değişkeninin tipi: " + name.GetType());
String? nullable = null;
Console.WriteLine("Nullable değişkeni:" + (nullable ?? "Bilinmiyor"));
Console.WriteLine("Yaş değişkeni:" + (age ?? -1));
Console.ReadKey();

