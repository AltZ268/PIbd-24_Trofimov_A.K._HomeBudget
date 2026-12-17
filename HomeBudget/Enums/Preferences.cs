using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeBudget.Enums
{
    [Flags]
    public enum Preferences
    {
        Нет = 0,
        
        Спорт = 1,

        Образование = 2,

        Досуг = 4,

        Туризм = 8,

        Творчество = 16
    }
}
