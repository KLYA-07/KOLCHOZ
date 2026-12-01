using Model;
using BusinessLogic;
using DataAccessLayer;
using Ninject;

namespace ConsolePresentation
{
    /// <summary>
    /// Консольное представление программы для управления фермерами.
    /// Содержит точку входа и меню взаимодействия с пользователем.
    /// </summary>
    public class Program
    {

        

        /// <summary>
        /// Запрашивает у пользователя данные для создания нового фермера.
        /// </summary>
        /// <returns>Новый объект <see cref="Farmer"/> с введёнными данными.</returns>
        

        /// <summary>
        /// Проверяет ввод пользователя на соответствие числовому диапазону [min, max].
        /// </summary>
        /// <param name="min">Минимально допустимое значение.</param>
        /// <param name="max">Максимально допустимое значение.</param>
        /// <returns>Введённое пользователем целое число, удовлетворяющее условиям.</returns>
        public static int ProverkaMinMax(int min, int max)
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Попробуйте еще раз. Это должно быть число от {min} до {max}");
            }

        }

        /// <summary>
        /// Проверяет ввод целого числа с нижней границей <paramref name="min"/>.
        /// </summary>
        public static int ProverkaMin(int min)
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min)
                    return value;
                Console.WriteLine($"Попробуйте еще раз. Должно быть число от {min} до 2 147 483 647");
            }
        }

        /// <summary>
        /// Проверяет ввод строки: удаляет пробелы по краям и требует непустое значение.
        /// </summary>
        public static string SProverka()
        {
            string s = "";
            while (s == "")
            {
                s = Console.ReadLine();
                s = s.TrimStart().TrimEnd();
                if (s == "") { Console.WriteLine("Попробуй снова. Должен быть хотя бы 1 символ"); }
            }
            return s;
        }

        /// <summary>
        /// Проверяет ввод числа с плавающей точкой (для дробей — запятая).
        /// </summary>
        public static float FProverka()
        {
            string f = "";
            while (true)
            {
                f = Console.ReadLine();
                if (float.TryParse(f, out float value))
                    return value;
                Console.WriteLine($"Попробуйте еще раз. Для дроби используйте запятую.");
            }
        }

        /// <summary>
        /// Проверяет корректность ввода номера телефона.
        /// Допускается ведущий '+', после которого должны идти только цифры.
        /// </summary>
        public static string Phoneverka()
        {
            string phone = "";
            while (true)
            {
                phone = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(phone))
                {
                    Console.WriteLine("Попробуйте снова. Номер не может быть пустым.");
                    continue;
                }
                if (phone[0] != '+' && !char.IsDigit(phone[0]))
                {
                    Console.WriteLine("Попробуйте снова. Номер должен представлять из себя число или число с '+' в начале.");
                    continue;
                }
                bool allDigits = true;
                for (int i = 1; i < phone.Length; i++)
                {
                    if (!char.IsDigit(phone[i]))
                    {
                        allDigits = false;
                        break;
                    }
                }
                if (phone[0] == '+' && phone.Length < 2)
                {
                    Console.WriteLine("После + должны стоять цифры");
                    continue;
                }
                if (!allDigits)
                {
                    Console.WriteLine("Попробуйте снова. После '+' должны быть только цифры.");
                    continue;
                }
                break;
            }
            return phone;
        }

        /// <summary>
        /// Запрашивает дату регистрации с проверкой корректности (день, месяц, год).
        /// </summary>
        public static DateTime DateProverka()
        {
            while (true)
            {
                Console.WriteLine("Введите день регистрации");
                int day = ProverkaMinMax(1, 31);
                Console.WriteLine("Введите месяц регистрации");
                int month = ProverkaMinMax(1, 12);
                Console.WriteLine("Введите год регистрации");
                int year = ProverkaMinMax(1900, 2026);

                try
                {
                    return new DateTime(year, month, day);
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Такой даты не существует. Попробуйте снова.\n");
                }
            }
        }

        /// <summary>
        /// Проверяет, что введённое число входит в список допустимых (нумерация +1).
        /// </summary>
        public static int GroupProverka(List<int> list)
        {
            List<int> list1 = list.Select(i => i + 1).ToList();
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int value) && list1.Contains(value))
                    return value;
                Console.WriteLine($"Попробуйте еще раз. Это должно быть число из этого списка: {string.Join(", ", list1)}");
            }
        }
    }
}