using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203
{
    // واجهة: تعريف العمليات الأساسية لاي عنصر في المتجر
    public interface IItem
    {
        void DisplayInfo();   
        double CalculatePrice(); // حساب السعر النهائي للعنصر
    }

}
