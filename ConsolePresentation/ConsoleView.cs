using BusinessLogic;
using Model;
using Shared;

namespace ConsolePresentation
{
    public class ConsoleView : IView
    {
        public static bool error = false;
        public static List<int> farmersIDs = [];
        public static List<string> Types = [];
        public static int Cost = 0;
        public event EventHandler<EventArgs> AddFarmerEvent;
        public event EventHandler<FarmerIDEventArgs> RemoveFarmerEvent;
        public event EventHandler<FarmerInfoEventArgs> UpdateFarmerEvent;
        public event EventHandler<FarmerIDEventArgs> ReadFarmerEvent;
        public event EventHandler<ExchangeEventArgs> ExchangeEvent;
        public event EventHandler<FarmTypeEventArgs> FarmTypeEvent;
        public event EventHandler<FarmerIDEventArgs> GetFarmerEvent;
        public event EventHandler<TradersIDsEventArgs> GetTradersEvent;
        /// <summary>
        /// Главный цикл программы: выводит меню и обрабатывает выбор пользователя
        /// </summary>
        public void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool a = true;
            string farmersGroup = "";

            string b = "";

            // Главный цикл программы — меню
            while (a)
            {
                Console.WriteLine(b);
                b = "";

                // Обработка выбора пользователя
                switch (ProverkaMin(0))
                {
                    // Добавление нового фермера
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Успешно добавлен!");
                        AddFarmerEvent?.Invoke(this, EventArgs.Empty);
                        break;

                    // Удаление фермера
                    case 2:
                        Console.WriteLine("Кого вы уберете?");
                        int i = ProverkaMinMax(1, farmersIDs.Count);
                        Console.Clear();
                        Console.WriteLine("Успешно удален!");
                        RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersIDs[i - 1].ToString()));

                        break;

                    // Просмотр фермера
                    case 3:
                        Console.WriteLine("Кого вы уберете?");
                        int u = ProverkaMinMax(1, farmersIDs.Count);
                        Console.Clear();
                        ReadFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersIDs[u - 1].ToString()));
                        Console.ReadKey();

                        AddFarmerEvent?.Invoke(this, EventArgs.Empty);
                        Console.Clear();
                        RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersIDs[^1].ToString()));
                        break;

                    // Изменение данных фермера
                    case 4:
                        Console.WriteLine("Кого вы поменяете?");
                        int y = ProverkaMinMax(1, farmersIDs.Count);
                        Console.Clear();
                        GetFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersIDs[y - 1].ToString()));
                        AddFarmerEvent?.Invoke(this, EventArgs.Empty);
                        Console.Clear();
                        RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersIDs[^1].ToString()));
                        break;

                    // Купля-продажа земли между фермерами
                    case 5:
                        if (farmersIDs.Count < 2)
                        {
                            Console.WriteLine("Недостаточно фермеров");
                            return;
                        }
                        int payerFarmerIndex = 0;
                        int sellerFarmerIndex = 0;

                        Console.WriteLine("Введите номер покупателя");
                        payerFarmerIndex = ProverkaMinMax(1, farmersIDs.Count);
                        Console.WriteLine("Введите номер продавца");
                        sellerFarmerIndex = ProverkaMinMax(1, farmersIDs.Count);

                        if (payerFarmerIndex == sellerFarmerIndex)
                        {
                            while (payerFarmerIndex == sellerFarmerIndex)
                            {
                                Console.WriteLine("Вы выбрали одного и того же фермера. Попробуйте снова.");
                                sellerFarmerIndex = ProverkaMinMax(1, farmersIDs.Count);
                            }
                        }
                        GetTradersEvent?.Invoke(this, new TradersIDsEventArgs(farmersIDs[payerFarmerIndex - 1].ToString(), farmersIDs[sellerFarmerIndex - 1].ToString()));
                        AddFarmerEvent?.Invoke(this, EventArgs.Empty);
                        Console.Clear();
                        RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersIDs[^1].ToString()));
                        break;

                    // Группировка фермеров по типу хозяйства
                    case 6:
                        Console.WriteLine("Выберите тип хозяйства:\n1) Все\n2) Скотоводство\n3) Растениеводство\n4) Пчеловодство\n5) Смешанное");
                        string type = "";
                        switch (ProverkaMinMax(1, 5))
                        {
                            case 1:
                                type = "Все";
                                farmersGroup = "";
                                break;
                            case 2:
                                type = "Скотоводство";
                                farmersGroup = "Скотоводство";
                                break;
                            case 3:
                                type = "Растениеводство";
                                farmersGroup = "Растениеводство";
                                break;
                            case 4:
                                type = "Пчеловодство";
                                farmersGroup = "Пчеловодство";
                                break;
                            case 5:
                                type = "Смешанный";
                                farmersGroup = "Смешанный";
                                break;
                        }
                        if (farmersIDs.Count == 0 && farmersGroup != "")
                        {
                            b = "Простите, но фермеров с таким типом фермерства не найдено.";
                        }
                        Console.Clear();
                        FarmTypeEvent?.Invoke(this, new FarmTypeEventArgs(type));
                        break;

                    // Выход из программы
                    case 0:
                        a = false;
                        break;
                    default: Console.WriteLine("Такого варианта нет"); break;
                }

            }

        }



        /// <summary>
        /// Отображает список фермеров и главное меню, заполняет farmersCut
        /// </summary>
        /// <param name="farmers">Список DTO фермеров для отображения</param>
        public void ShowFarmers(IReadOnlyList<FarmerDTO> farmers)
        {
            farmersIDs = [];
            Console.WriteLine("Список фермеров:");
            foreach (FarmerDTO f in farmers)
            {
                farmersIDs.Add(f.ID);
                Console.WriteLine($"{farmersIDs.Count}. {f.farmerName} {f.farmerSurname}, {f.finacialCapital} Руб, {f.farmType}");



            }
            Console.WriteLine("\nМеню:\n1 - Добавить фермера\n2 - Удалить фермера\n3 - Просмотреть фермера\n4 - Изменить фермера\n5 - Устроить куплепродажу земли\n6 - Группировать по типу фермерства\n0 - Выход");

        }

        /// <summary>
        /// Сохраняет список доступных типов хозяйства, полученный от презентера
        /// </summary>
        /// <param name="types">Список типов хозяйства</param>
        public void SetFarmTypes(IReadOnlyList<string> types)
        {
            Types = types.ToList();
        }

        /// <summary>
        /// Сохраняет цену за один гектар земли, полученную от презентера
        /// </summary>
        /// <param name="cost">Цена за гектар</param>
        public void SetFieldUnitCost(int cost)
        {
            Cost = cost;
        }

        /// <summary>
        /// Выводит полную информацию о фермере в консоль
        /// </summary>
        /// <param name="farmer">DTO фермера для отображения</param>
        public void ReadFarmer(FarmerDTO farmer)
        {
            Console.WriteLine($"Имя: {farmer.farmerName}\nФамилия: {farmer.farmerSurname}\nНомер телефона: {farmer.phoneNumber}\nКапитал: {farmer.finacialCapital}\nРазмер владений: {farmer.fieldArea}\nАддресс: {farmer.farmAddress}\nТип хозяйства: {farmer.farmType}\nДата регистрации: {farmer.registrationDate}");
        }

        /// <summary>
        /// Выводит сообщение об ошибке и выставляет флаг error
        /// </summary>
        /// <param name="message">Текст сообщения об ошибке</param>
        public void ShowError(string message) { Console.WriteLine(message); error = true; }

        /// <summary>
        /// Отображает отфильтрованный по типу хозяйства список фермеров и главное меню
        /// </summary>
        /// <param name="farmers">Отфильтрованный список DTO фермеров</param>
        public void ShowFarmersGroup(IReadOnlyList<FarmerDTO> farmers)
        {
            farmersIDs = [];
            Console.WriteLine("Список фермеров:");
            foreach (FarmerDTO f in farmers)
            {
                farmersIDs.Add(f.ID);
                Console.WriteLine($"{farmersIDs.Count}. {f.farmerName} {f.farmerSurname}, {f.finacialCapital} Руб, {f.farmType}");



            }
            Console.WriteLine("\nМеню:\n1 - Добавить фермера\n2 - Удалить фермера\n3 - Просмотреть фермера\n4 - Изменить фермера\n5 - Устроить куплепродажу земли\n6 - Группировать по типу фермерства\n0 - Выход");

        }

        /// <summary>
        /// Открывает подменю редактирования полей фермера и по завершении
        /// вызывает событие UpdateFarmerEvent с обновлёнными данными
        /// </summary>
        /// <param name="farmer1">DTO фермера, данные которого нужно изменить</param>
        public void SetupFarmer(FarmerDTO farmer1)
        {
            (int ID, string farmerName, string farmerSurname, string phoneNumber, string finacialCapital, string fieldArea, string farmAddress, string farmType, string registrationDate) farmer = Change(farmer1);
            UpdateFarmerEvent?.Invoke(this, new FarmerInfoEventArgs(farmer.ID, farmer.farmerName, farmer.farmerSurname, farmer.phoneNumber, farmer.finacialCapital.ToString(), farmer.fieldArea.ToString(), farmer.farmAddress, farmer.farmType, farmer.registrationDate.ToString()));
        }

        /// <summary>
        /// Организует диалог купли-продажи земли: запрашивает количество гектаров
        /// и вызывает событие ExchangeEvent, при ошибке запрашивает ввод повторно
        /// </summary>
        /// <param name="payer">DTO фермера-покупателя</param>
        /// <param name="seller">DTO фермера-продавца</param>
        public void MakeAnExchange(FarmerDTO payer, FarmerDTO seller)
        {

            Console.WriteLine($"\nНа счете покупателя: {payer.finacialCapital}\nЗемли у продавца: {seller.fieldArea} (0 будет считаться как отмена дйствия)" +
                $"\nСколько покупают?\nЦена за Га: {Cost}");
            bool da = true;
            while (da)
            {
                int Ga = ProverkaMin(0);
                if (Ga > 0)
                {
                    ExchangeEvent?.Invoke(this, new ExchangeEventArgs(payer.ID.ToString(), seller.ID.ToString(), Ga.ToString()));
                }
                else
                {
                    da = false;
                }
                if (error)
                {
                    error = false;
                }
                else
                {
                    da = false;
                }
            }
        }

        /// <summary>
        /// Проверяет ввод целого числа в диапазоне от min до max и повторяет запрос при ошибке
        /// </summary>
        /// <param name="min">Нижняя граница допустимого значения (включительно)</param>
        /// <param name="max">Верхняя граница допустимого значения (включительно)</param>
        /// <returns>Введённое целое число в заданном диапазоне</returns>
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
        /// Проверяет ввод целого числа с нижней границей min и повторяет запрос при ошибке
        /// </summary>
        /// <param name="min">Нижняя граница допустимого значения (включительно)</param>
        /// <returns>Введённое целое число не меньше min</returns>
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
        /// Открывает подменю редактирования полей фермера.
        /// Сохранение выполняется по пункту 0, отмена — по пункту 9
        /// </summary>
        /// <param name="FDTO">Исходный DTO фермера</param>
        /// <returns>DTO фермера с внесёнными изменениями либо исходный DTO при отмене</returns>
        public static (int ID, string farmerName, string farmerSurname, string phoneNumber, string finacialCapital, string fieldArea, string farmAddress, string farmType, string registrationDate) Change(FarmerDTO FDTO)
        {
           
            bool rut = true;
            int ID = FDTO.ID;
            string farmerName = FDTO.farmerName;
            string farmerSurname = FDTO.farmerSurname;
            string phoneNumber = FDTO.phoneNumber;
            string finacialCapital = FDTO.finacialCapital.ToString();
            string fieldArea = FDTO.fieldArea.ToString();
            string farmAddress = FDTO.farmAddress;
            string farmType = FDTO.farmType;
            string registrationDate = FDTO.registrationDate.ToString();
            // Подменю редактирования полей фермера
            while (rut)
            {
                Console.Clear();
                Console.WriteLine("Что вы хотите поменять?\n1. Имя\n2. Фамилию\n3. Номер телефона\n4. Капитал\n5. Размер поля\n6. Адрес\n7. Тип хозяйства\n8. Дату регистрации\n9. Отмена\n0. Сохранить изменения");
                int chs2 = ProverkaMinMax(0, 9);
                switch (chs2)
                {
                    case 0:
                        rut = false;
                        return (ID, farmerName, farmerSurname, phoneNumber, finacialCapital, fieldArea, farmAddress, farmType, registrationDate);
                    case 1:
                        Console.WriteLine($"Введите имя. Старое - {farmerName}. -1 будет считаться как отмена действия");
                        string fN = Console.ReadLine();
                        if (fN.Trim() != "-1")
                        {
                            farmerName = fN;
                        }
                        break;
                    case 2:
                        Console.WriteLine($"Введите Фамилию. Старая - {farmerSurname}. -1 будет считаться как отмена действия");
                        string fS = Console.ReadLine();
                        if (fS.Trim() != "-1")
                        {
                            farmerSurname = fS;
                        }
                        break;
                    case 3:
                        Console.WriteLine($"Введите номер телефона. Старый - {phoneNumber} . -1 будет считаться как отмена действия");
                        string pN = Console.ReadLine();
                        if (pN.Trim() != "-1")
                        {
                            phoneNumber = pN;
                        }
                        break;
                    case 4:
                        Console.WriteLine($"Введите размер капитала. Старый - {finacialCapital} . -1 будет считаться как отмена действия");
                        string fC = Console.ReadLine();
                        if (fC != "-1")
                        {
                            finacialCapital = fC;
                        }
                        break;
                    case 5:
                        Console.WriteLine($"Введите размер поля. Старый - {fieldArea} . -1 будет считаться как отмена действия");
                        string fA = Console.ReadLine();
                        if (fA != "-1")
                        {
                            fieldArea = fA;
                        }
                        break;
                    case 6:
                        Console.WriteLine($"Введите адрес. Старый - {farmAddress}. Пустота будет считаться как отмена действия");
                        string fAss = Console.ReadLine();
                        if (fAss.Trim() != "-1")
                        {
                            farmAddress = fAss;
                        }
                        break;
                    case 7:
                        Console.WriteLine($"Выберите тип хозяйства. Старый - {farmType}\n1) Скотоводство\n2) Растениеводство\n3) Пчеловодство\n4) Смешанное\n0) Не менять");
                        switch (ProverkaMinMax(1, 4))
                        {
                            case 1:
                                farmType = "Скотоводство";
                                break;
                            case 2:
                                farmType = "Растениеводство";
                                break;
                            case 3:
                                farmType = "Пчеловодство";
                                break;
                            case 4:
                                farmType = "Смешанное";
                                break;
                            case 0:
                                break;
                        }
                        break;
                    case 8:
                        Console.WriteLine($"Старая дата - {registrationDate}. Вводить в формате 2026-12-02. -1 будет считаться как отмена действия");
                        string rD = Console.ReadLine();
                        if (rD != "-1")
                        {
                            registrationDate = rD;
                        }
                        break;
                    case 9:
                        rut = false;
                        break;

                }
            }
            Console.Clear();
            return (ID, farmerName, farmerSurname, phoneNumber, finacialCapital, fieldArea, farmAddress, farmType, registrationDate);
        }


    }
}