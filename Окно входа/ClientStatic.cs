using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Окно_входа
{
    public class ClientStatic
    {
        public static Client sc;

        public static void Start()
        {
            sc = new Client();
            sc.Start();
        }
    }
}
