using BusinessLogic;
using ConsolePresentation;
using Model;
using Ninject;
using WinFormsPresentation;

namespace Presenter
{
    internal class Program
    {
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
                //FarmForm view = WinFormsStarter.CreateForm();
                //var presenter = new EntityPresenter(view, model);
                //WinFormsStarter.StartForm(view);
                //GC.KeepAlive(presenter);
            }
        }
    }
}
