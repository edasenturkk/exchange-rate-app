//Kur bilgileri ve tarih
//var dollarRate = 40.70d;  //özellikle double
//var dollarRate2 = 40.70f; // özellikle float 
 //özellikle decimal
//Console.WriteLine(dollarRate.GetType());
//Console.WriteLine(dollarRate2.GetType());
//onsole.WriteLine(dollarRate3.GetType());

var dollarRate3 = 40.70m;
decimal euroRate = 47.50m;
decimal goldRate = 4400m;
DateTime rateDate= DateTime.Now;

Console.WriteLine("Tl miktar giriniz: ");
decimal amountInTl = Convert.ToDecimal(Console.ReadLine());

//Menü
Console.WriteLine("\n Dönüştürme Seçenekleri: ");
Console.WriteLine("1-Dolar ");
Console.WriteLine("2-Euro ");
Console.WriteLine("3-Altın (gram) ");

Console.WriteLine("\n Seçiminizi yapınız: ");
int secim = Convert.ToInt32(Console.ReadLine());

decimal sonuc = 0;
string currentName = "";

switch (secim)
{
    case 1:
        sonuc = amountInTl / dollarRate3;
        Console.WriteLine($"Tutar: {sonuc:F2}$");
        currentName = "Dolar";
        break;
    case 2:
        sonuc = amountInTl / euroRate;
        Console.WriteLine($"Tutar: {sonuc:F2} €");
        currentName = "Euro";
        break;
    case 3:
        sonuc= amountInTl / goldRate;
        Console.WriteLine($"Tutar: {sonuc:F3} gram altın");
        currentName = "Altın";
        break;
    default:
        Console.WriteLine("Geçersiz seçim");
        return;
}

Console.WriteLine($"\n Tarih: {rateDate} ");
Console.WriteLine($"Girilen tl miktarı: {amountInTl} Tl");
Console.WriteLine($"Dönüşüm Sonucu: {sonuc:F2} {currentName}");
Console.WriteLine("\nKurlar:  ");
Console.WriteLine($"Dolar: {dollarRate3} Tl");
Console.WriteLine($"Euro: {euroRate} Tl");
Console.WriteLine($"Altın: {goldRate} Tl");


Console.ReadKey();
