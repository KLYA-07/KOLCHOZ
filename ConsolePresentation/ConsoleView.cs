using BusinessLogic;
using Model;
using Shared;

namespace ConsolePresentation
{
    public class ConsoleView : IView
    {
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
                        int i = ProverkaMinMax(1, farmersCut.Count);
                        Console.Clear();
                        Console.WriteLine("Успешно удален!");
                        RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersCut[i - 1].ToString()));

                        break;

                    // Просмотр фермера
                    case 3:
                        Console.WriteLine("Кого вы уберете?");
                        int u = ProverkaMinMax(1, farmersCut.Count);
                        Console.Clear();
                        ReadFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersCut[u - 1].ToString()));
                        Console.ReadKey();

                        AddFarmerEvent?.Invoke(this, EventArgs.Empty);
                        Console.Clear();
                        RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersCut[^1].ToString()));
                        break;

                    // Изменение данных фермера
                    case 4:
                        Console.WriteLine("Кого вы поменяете?");
                        int y = ProverkaMinMax(1, farmersCut.Count);
                        Console.Clear();
                        GetFarmerEvent?.Invoke(this, new FarmerIDEventArgs( farmersCut[y - 1].ToString()));
                        
                        break;

                    // Купля-продажа земли между фермерами
                    case 5:
                        if (farmersCut.Count < 2)
                        {
                            Console.WriteLine("Недостаточно фермеров");
                            return;
                        }
                        int payerFarmerIndex = 0;
                        int sellerFarmerIndex = 0;

                        Console.WriteLine("Введите номер покупателя");
                        payerFarmerIndex = ProverkaMinMax(1, farmersCut.Count);
                        Console.WriteLine("Введите номер продавца");
                        sellerFarmerIndex = ProverkaMinMax(1, farmersCut.Count);

                        if (payerFarmerIndex == sellerFarmerIndex)
                        {
                            while (payerFarmerIndex == sellerFarmerIndex)
                            {
                                Console.WriteLine("Вы выбрали одного и того же фермера. Попробуйте снова.");
                                sellerFarmerIndex = ProverkaMinMax(1, farmersCut.Count);
                            }
                        }
                        GetTradersEvent?.Invoke(this, new TradersIDsEventArgs(farmersCut[payerFarmerIndex -1].ToString(), farmersCut[sellerFarmerIndex -1].ToString()));
                        AddFarmerEvent?.Invoke(this, EventArgs.Empty);
                        Console.Clear();
                        RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(farmersCut[^1].ToString()));
                        break;

                    // Группировка фермеров по типу хозяйства
                    case 6:
                        Console.WriteLine("Выберите тип хозяйства:\n1) Все\n2) Скотоводство\n3) Растениеводство\n4) Пчеловодство\n5) Смешанное");
                        string type = "";
                        switch (ProverkaMinMax(1, 5))
                        {
                            case 1:
                                type ="Все";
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
                        if (farmersCut.Count == 0 && farmersGroup != "")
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
        public static bool error = false;
        public static List<int> farmersCut = [];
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

        public void ShowFarmers(IReadOnlyList<FarmerDTO> farmers)
        {
            farmersCut = [];
            Console.WriteLine("Список фермеров:");
            foreach (FarmerDTO f in farmers)
            {
                farmersCut.Add(f.ID);
                Console.WriteLine($"{f.farmerName} {f.farmerSurname}, {f.finacialCapital} Руб, {f.farmType}");



            }
            Console.WriteLine("\nМеню:\n1 - Добавить фермера\n2 - Удалить фермера\n3 - Просмотреть фермера\n4 - Изменить фермера\n5 - Устроить куплепродажу земли\n6 - Группировать по типу фермерства\n0 - Выход");

        }
        public void SetFarmTypes(IReadOnlyList<string> types)
        {
            Types = types.ToList();
        }
        public void SetFieldUnitCost(int cost)
        {
            Cost = cost;
        }
        public void ReadFarmer(FarmerDTO farmer)
        {
            Console.WriteLine($"Имя: {farmer.farmerName}\nФамилия: {farmer.farmerSurname}\nНомер телефона: {farmer.phoneNumber}\nКапитал: {farmer.finacialCapital}\nРазмер владений: {farmer.fieldArea}\nАддресс: {farmer.farmAddress}\nТип хозяйства: {farmer.farmType}\nДата регистрации: {farmer.registrationDate}");
        }
        public void ShowError(string message) { Console.WriteLine(message); error = true; }
        public void ShowFarmersGroup(IReadOnlyList<FarmerDTO> farmers) {
            farmersCut = [];
            Console.WriteLine("Список фермеров:");
            foreach (FarmerDTO f in farmers)
            {
                farmersCut.Add(f.ID);
                Console.WriteLine($"{f.farmerName} {f.farmerSurname}, {f.finacialCapital} Руб, {f.farmType}");



            }
            Console.WriteLine("\nМеню:\n1 - Добавить фермера\n2 - Удалить фермера\n3 - Просмотреть фермера\n4 - Изменить фермера\n5 - Устроить куплепродажу земли\n6 - Группировать по типу фермерства\n0 - Выход");

        }
        public void SetupFarmer(FarmerDTO farmer1)
        {
            FarmerDTO farmer = Change(farmer1);
            UpdateFarmerEvent?.Invoke(this, new FarmerInfoEventArgs(farmer.ID, farmer.farmerName, farmer.farmerSurname, farmer.phoneNumber, farmer.finacialCapital.ToString(), farmer.fieldArea.ToString(), farmer.farmAddress, farmer.farmType, farmer.registrationDate.ToString()));
        }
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
                    da= false;
                }
                if (error)
                {
                    error = false;
                }
                else
                {
                    da= false;
                }
            }
        }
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
                    break;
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
        public static DateOnly DateProverka()
        {
            while (true)
            {
                Console.WriteLine("Введите день регистрации. 0 будет считаться как отмена действия");
                int day = ProverkaMinMax(0, 31);
                Console.WriteLine("Введите месяц регистрации");
                int month = ProverkaMinMax(1, 12);
                Console.WriteLine("Введите год регистрации");
                int year = ProverkaMinMax(1900, 2026);
                if (day == 0)
                {
                    return new DateOnly(1, 1, 1);
                }
                try
                {
                    return new DateOnly(year, month, day);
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
        //        public static Farmer Call()
        //        {
        //            Farmer farmer = new Farmer();
        //            Console.WriteLine("Введите имя");
        //            farmer.farmerName = SProverka();
        //            Console.WriteLine("Введите фамилию");
        //            farmer.farmerSurname = SProverka();
        //            Console.WriteLine("Введите номер телефона");
        //            farmer.phoneNumber = Phoneverka();
        //            Console.WriteLine("Введите размер капитала");
        //            farmer.finacialCapital = ProverkaMin(0);
        //            Console.WriteLine("Введите размер поля");
        //            farmer.fieldArea = ProverkaMin(0);
        //            Console.WriteLine("Введите адрес");
        //            farmer.farmAddress = SProverka();
        //            Console.WriteLine("Выберите тип хозяйства:\n1) Скотоводство\n2) Растениеводство\n3) Пчеловодство\n4) Смешанное");
        //            switch (ProverkaMinMax(1, 4))
        //            {
        //                case 1:
        //                    farmer.farmType = "Скотоводство";
        //                    break;
        //                case 2:
        //                    farmer.farmType = "Растениеводство";
        //                    break;
        //                case 3:
        //                    farmer.farmType = "Пчеловодство";
        //                    break;
        //                case 4:
        //                    farmer.farmType = "Смешанный";
        //                    break;
        //            }

        //            farmer.registrationDate = DateProverka();

        //            return farmer;
        //        }

        //        /// <summary>
        //        /// Выводит в консоль нумерованный список всех фермеров.
        //        /// Если <paramref name="farmersCut"/> непуст — только отфильтрованных.
        //        /// </summary>
        //        public static void ShowFarmers(List<int> farmersCut)
        //        {
        //            int o = 0;
        //            Console.WriteLine("Список фермеров:");

        //            if (farmersCut.Count > 0)
        //            {
        //                foreach (var i in logic.AllFarmers)
        //                {
        //                    if (farmersCut.Contains(o))
        //                    {
        //                        Console.WriteLine($"{o + 1}. {i}");
        //                    }
        //                    o++;
        //                }
        //            }
        //            else
        //            {
        //                foreach (var i in logic.AllFarmers)
        //                {
        //                    Console.WriteLine($"{o + 1}. {i}");
        //                    o++;
        //                }
        //            }
        //        }

        //        /// <summary>
        //        /// Добавляет нового фермера и пересчитывает фильтр по типу хозяйства.
        //        /// </summary>
        //        public static void Add(List<int> farmersCut, string farmersGroup)
        //        {
        //            logic.AddFarmer(Call());
        //            farmersCut = logic.FarmTypeGroup(farmersGroup);
        //        }

        /// <summary>
        /// Удаляет фермера по выбранному номеру (с учётом активного фильтра).
        /// </summary>
        //public static void Remove(int fcC, List<int> farmersCut, string farmersGroup)
        //{
        //    if (fcC == 0) { Console.WriteLine("Список пуст"); return; }
        //    Console.WriteLine("Кого по счету вы уберете?");
        //    if (farmersCut.Count > 0)
        //    {
        //        logic.RemoveFarmer(GroupProverka(farmersCut) - 1);
        //    }
        //    else
        //    {
        //        logic.RemoveFarmer(ProverkaMinMax(1, fcC) - 1);
        //    }
        //    farmersCut = logic.FarmTypeGroup(farmersGroup);
        //}

        //        /// <summary>
        //        /// Полностью выводит данные выбранного фермера.
        //        /// </summary>
        //        public static void Read(int fcC, List<int> farmersCut, string farmersGroup)
        //        {
        //            if (fcC == 0) { Console.WriteLine("Список пуст"); return; }
        //            Console.WriteLine("Кого по счету вы просмотрите полностью?");
        //            Farmer farmer = new Farmer();
        //            if (farmersCut.Count > 0)
        //            {
        //                farmer = logic.ReadFarmer(GroupProverka(farmersCut) - 1);
        //            }
        //            else
        //            {
        //                farmer = logic.ReadFarmer(ProverkaMinMax(1, fcC) - 1);
        //            }
        //            Console.WriteLine($"Имя: {farmer.farmerName}\nФамилия: {farmer.farmerSurname}\nНомер телефона: {farmer.phoneNumber}\nКапитал: {farmer.finacialCapital}\n" +
        //                    $"Размер поля: {farmer.fieldArea}\nАдрес: {farmer.farmAddress}\nТип хозяйства: {farmer.farmType}\nДата регистрации: {farmer.registrationDate.ToLongDateString()}");
        //            Console.ReadKey();
        //        }

        //        /// <summary>
        //        /// Подменю редактирования полей выбранного фермера.
        //        /// Сохранение выполняется по пункту 0, отмена — по пункту 9.
        //        /// </summary>
        public static FarmerDTO Change(FarmerDTO FDTO)
        {
            if (farmersCut.Count == 0) { Console.WriteLine("Список пуст"); return FDTO; }
            Console.WriteLine("Кого поменяете?");

            bool rut = true;
            int ID = FDTO.ID;
            string farmerName = FDTO.farmerName;
            string farmerSurname = FDTO.farmerSurname;
            string phoneNumber = FDTO.phoneNumber;
            decimal finacialCapital = FDTO.finacialCapital;
            float fieldArea = FDTO.fieldArea;
            string farmAddress = FDTO.farmAddress;
            string farmType = FDTO.farmType;
            DateOnly registrationDate = FDTO.registrationDate;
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
                        return new FarmerDTO(ID, farmerName, farmerSurname, phoneNumber, finacialCapital, fieldArea, farmAddress, farmType, registrationDate);
                    case 1:
                        Console.WriteLine($"Введите имя. Старое - {farmerName}. Пустота будет считаться как отмена действия");
                        string fN = Console.ReadLine();
                        if (fN.Trim() != null)
                        {
                            farmerName = fN;
                        }
                        break;
                    case 2:
                        Console.WriteLine($"Введите Фамилию. Старая - {farmerSurname}. Пустота будет считаться как отмена действия");
                        string fS = Console.ReadLine();
                        if (fS.Trim() != null)
                        {
                            farmerSurname = fS;
                        }
                        break;
                    case 3:
                        Console.WriteLine($"Введите номер телефона. Старый - {phoneNumber} . Пустота будет считаться как отмена действия");
                        string pN = Phoneverka();
                        if (pN.Trim() != null)
                        {
                            phoneNumber = pN;
                        }
                        break;
                    case 4:
                        Console.WriteLine($"Введите размер капитала. Старый - {finacialCapital} . -1 будет считаться как отмена действия");
                        int fC = ProverkaMin(-1);
                        if (fC != -1) {
                            finacialCapital = fC;
                        } 
                        break;
                    case 5:
                        Console.WriteLine($"Введите размер поля. Старый - {fieldArea} . -1 будет считаться как отмена действия");
                        int fA = ProverkaMin(-1);
                        if (fA != -1)
                        {
                            fieldArea = fA;
                        }
                        break;
                    case 6:
                        Console.WriteLine($"Введите адрес. Старый - {farmAddress}. Пустота будет считаться как отмена действия");
                        string fAss = Console.ReadLine();
                        if (fAss.Trim()!=null) {
                            farmAddress = fAss; }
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
                        Console.WriteLine($"Старая дата - {registrationDate}. Пустота будет считаться как отмена действия");
                        DateOnly rD = DateProverka();
                        if (rD != new DateOnly(1, 1, 1))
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
            return FDTO;
        }

        

        //        /// <summary>
        //        /// Фильтрует список фермеров по типу хозяйства.
        //        /// При пустой выборке формирует сообщение (в текущей реализации — локально, без передачи наружу).
        //        /// </summary>
        //        public static (string farmersGroup, List<int> farmersCut, string b) FarmTypeGroup(string farmersGroup, List<int> farmersCut, string b)
        //        {
        //            Console.Clear();
        //            Console.WriteLine("Выберите тип хозяйства:\n1) Все\n2) Скотоводство\n3) Растениеводство\n4) Пчеловодство\n5) Смешанное");
        //            switch (ProverkaMinMax(1, 5))
        //            {
        //                case 1:
        //                    farmersCut = logic.FarmTypeGroup("");
        //                    farmersGroup = "";
        //                    break;
        //                case 2:
        //                    farmersCut = logic.FarmTypeGroup("Скотоводство");
        //                    farmersGroup = "Скотоводство";
        //                    break;
        //                case 3:
        //                    farmersCut = logic.FarmTypeGroup("Растениеводство");
        //                    farmersGroup = "Растениеводство";
        //                    break;
        //                case 4:
        //                    farmersCut = logic.FarmTypeGroup("Пчеловодство");
        //                    farmersGroup = "Пчеловодство";
        //                    break;
        //                case 5:
        //                    farmersCut = logic.FarmTypeGroup("Смешанный");
        //                    farmersGroup = "Смешанный";
        //                    break;
        //            }
        //            if (farmersCut.Count == 0 && farmersGroup != "")
        //            {
        //                b = "Простите, но фермеров с таким типом фермерства не найдено.";
        //            }
        //            return (farmersGroup, farmersCut, b);
        //        }
        //    }
        //}
        //}
    }
}
