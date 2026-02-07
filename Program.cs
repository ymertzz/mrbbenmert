using gitdeneme.DesignPatterns.StrategyPattern;
using gitdeneme.DesignPatterns.SingletonPattern;
using gitdeneme.DesignPatterns.FactoryPattern;



#region SingletonPattern

var log = Logger.GetInstance();
log.Log("Başarıyla oluşturuldu.");

#endregion

#region FactoryPattern

Console.Write("Hangi Pizzayi İstersiniz? ");
string pizzatur = Console.ReadLine();
var pizza = PizzaFactory.GetPizza(pizzatur);
pizza.PizzaYap();

#endregion




#region StrategyPattern
Console.Write("Sepet tutarı: ");
double sepettutari = double.Parse(Console.ReadLine());
if (sepettutari <= 150)
{
    Fiyat fiyat = new Fiyat();
    fiyat.Strateji = new Yuzde10();
    Console.WriteLine($"İndirimli Fiyati: " + fiyat.Hesapla(sepettutari));
}
else
{
    Fiyat fiyat = new Fiyat();
    fiyat.Strateji = new Yuzde20();
    Console.WriteLine($"İndirimli Fiyati: " + fiyat.Hesapla(sepettutari));
}

#endregion