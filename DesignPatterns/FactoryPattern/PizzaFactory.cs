using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gitdeneme.DesignPatterns.FactoryPattern
{
    public class PizzaFactory
    {
        public static IPizza GetPizza(string pizzaName)
        {
            pizzaName = pizzaName.ToLower();
            pizzaName = Normalize(pizzaName);
            switch (pizzaName)
            {
                case "sucuklu":
                    return new SucukluPizza();
                case "karışık":
                    return new KarisikPizza();
                case "mantarlı":
                    return new MantarliPizza();
                default:
                    return null;
            }
        }
        private static string Normalize(string input)
        {
            return input
               .Trim()
               .ToLower(new System.Globalization.CultureInfo("tr-TR"))
               .Replace("ş ", "s")
               .Replace("ç ", "c")
               .Replace("ğ ", "g")
               .Replace("ü ", "u")
               .Replace("ö ", "o")
               .Replace("ı ", "i");
        }
    }
}
