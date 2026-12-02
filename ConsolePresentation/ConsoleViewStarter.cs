using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolePresentation
{
    public class ConsoleViewStarter
    {
        /// <summary>
        /// Создаёт экземпляр консольного представления и настраивает кодировку вывода UTF-8
        /// </summary>
        /// <returns>Новый экземпляр ConsoleView</returns>
        public static ConsoleView CreateView()
        {
            Console.OutputEncoding = Encoding.UTF8;
            return new ConsoleView();
        }

        /// <summary>
        /// Запускает главный цикл работы консольного представления
        /// </summary>
        /// <param name="view">Экземпляр ConsoleView, который нужно запустить</param>
        public static void Start(ConsoleView view)
        {
            view.Run();
        }
    }
}