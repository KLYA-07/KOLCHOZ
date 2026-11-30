using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsPresentation
{
    public static class WinFormsStarter
    {
        static WinFormsStarter()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        public static FarmForm CreateForm()
        {
            return new FarmForm();
        }

        public static void StartForm(FarmForm form)
        {
            Application.Run(form);
        }
    }
}
