using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolePresentation
{
    public class ConsoleViewStarter
    {
        public static ConsoleView CreateView()
        {
            Console.OutputEncoding = Encoding.UTF8;
            return new ConsoleView();
        }

        public static void Start(ConsoleView view)
        {
            view.Run();
        }
    }
}
