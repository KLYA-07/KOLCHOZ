using BusinessLogic;
using ConsolePresentation;
using Model;
using Ninject;
using WinFormsPresentation;

namespace Presenter
{
    /// <summary>
    /// Точка входа в программу. Настраивает зависимости и запускает
    /// консольный режим или WinForms в зависимости от аргументов.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Главный метод. Создаёт контейнер Ninject, получает модель фермеров
        /// и запускает нужное представление: консольное (если передан аргумент
        /// --console) или WinForms.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            IModel<Farmer> model = kernel.Get<IModel<Farmer>>();

            bool isConsoleMode = args.Any(arg => string.Equals(arg, "--console", StringComparison.OrdinalIgnoreCase));

            if (isConsoleMode)
            {
                ConsoleView view = ConsoleViewStarter.CreateView();
                var presenter = new EntityPresenter(view, model);
                ConsoleViewStarter.Start(view);
                GC.KeepAlive(presenter);
            }
            else
            {
                FarmForm view = WinFormsStarter.CreateForm();
                var presenter = new EntityPresenter(view, model);
                WinFormsStarter.StartForm(view);
                GC.KeepAlive(presenter);
            }
        }
    }
}