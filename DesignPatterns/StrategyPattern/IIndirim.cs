using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gitdeneme.DesignPatterns.StrategyPattern
{
    public interface IIndirim
    {
        double Hesapla(double tutar);
    }
}
