using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gitdeneme.DesignPatterns.StrategyPattern
{
    public class Yuzde10 : IIndirim
    {
        public double Hesapla(double tutar) => tutar * 0.9;
    }
    public class Yuzde20 : IIndirim
    {
        public double Hesapla(double tutar) => tutar * 0.8;
    }

    public class Fiyat
    {
        public IIndirim Strateji;
        public double Hesapla(double tutar) => Strateji.Hesapla(tutar);
    }
}
