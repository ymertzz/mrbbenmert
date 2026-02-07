using gitdeneme.DesignPatterns.SingletonPattern;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gitdeneme.DesignPatterns.FactoryPattern
{
    public interface IPizza
    {
        void PizzaYap();
    }

    public class SucukluPizza : IPizza
    {
        public void PizzaYap()
        {
            Console.WriteLine("Sucuklu Pizza Hazırlanıyor...");
            var log = Logger.GetInstance();
            log.Log("Sucuklu Pizza Hazır!");
        }
    }
    public class KarisikPizza : IPizza
    {
        public void PizzaYap()
        {
            Console.WriteLine("Karisik Pizza Hazırlanıyor...");
            var log = Logger.GetInstance();
            log.Log("Karisik Pizza Hazır!");
        }
    }
    public class MantarliPizza : IPizza
    {
        public void PizzaYap()
        {
            Console.WriteLine("Mantarli Pizza Hazırlanıyor...");
            var log = Logger.GetInstance();
            log.Log("Mantarli Pizza Hazır!");
        }
    }
}
