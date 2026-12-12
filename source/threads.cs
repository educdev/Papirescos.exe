using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using static papirescos.system_payloads;
using static papirescos.GDI;

namespace papirescos
{
    class threads
    {
        public static Thread navTabs = new Thread(nav_tabs);
        public static Thread GDI1 = new Thread(GDI_1);
        public static Thread GDI2 = new Thread(GDI_2);
        public static Thread GDI3 = new Thread(GDI_3);
        public static Thread GDI4 = new Thread(GDI_4);
        public static Thread GDI5 = new Thread(GDI_5);
        public static Thread blue = new Thread(BlueScreen);
    }
}
