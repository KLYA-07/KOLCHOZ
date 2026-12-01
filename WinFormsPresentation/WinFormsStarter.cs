using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsPresentation
{
    /// <summary>
    /// Предоставляет методы для инициализации и запуска главной формы приложения Windows Forms.
    /// </summary>
    public static class WinFormsStarter
    {
        /// <summary>
        /// Инициализирует визуальные стили и параметры отрисовки текста приложения.
        /// </summary>
        static WinFormsStarter()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        /// <summary>
        /// Создает новый экземпляр формы.
        /// </summary>
        /// <returns>Новый экземпляр формы.</returns>
        public static FarmForm CreateForm()
        {
            return new FarmForm();
        }

        /// <summary>
        /// Запускает цикл обработки сообщений приложения и отображает указанную форму.
        /// </summary>
        /// <param name="form">Экземпляр формы для запуска.</param>
        public static void StartForm(FarmForm form)
        {
            Application.Run(form);
        }
    }
}

