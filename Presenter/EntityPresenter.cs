using BusinessLogic;
using Microsoft.VisualBasic;
using Model;
using Shared;
using System.Text.Json;

namespace Presenter
{
    /// <summary>
    /// Класс презентера, который непосредственно управляет связью модели и представления
    /// </summary>
    internal class EntityPresenter
    {
        private IModel<Farmer> model;
        private IView view;
        private const int fieldUnitCost = 15525;

        /// <summary>
        /// Инициализация презентера, связывающая модель и представление с помощью событий
        /// </summary>
        /// <param name="view">Представление, через которое презентер общается с пользователем</param>
        /// <param name="model">Модель, через которую презентер работает с данными фермеров</param>
        public EntityPresenter(IView view, IModel<Farmer> model)
        {
            this.model = model;
            this.view = view;

            view.AddFarmerEvent += OnAddFarmerEvent;
            view.RemoveFarmerEvent += OnRemoveFarmerEvent;
            view.UpdateFarmerEvent += OnUpdateFarmerEvent;
            view.ReadFarmerEvent += OnReadFarmerEvent;
            view.ExchangeEvent += OnExchangeEvent;
            view.FarmTypeEvent += OnFarmTypeEvent;
            view.GetFarmerEvent += OnGetFarmerEvent;
            view.GetTradersEvent += OnGetTradersEvent;

            view.SetFarmTypes(new List<string>()
            {
                "Все", "Растениеводство", "Скотоводство", "Пчеловодство", "Смешанный"
            });
            view.SetFieldUnitCost(fieldUnitCost);

            ShowAllFarmers();

            model.DataChanged += OnDataChanged;
        }

        /// <summary>
        /// Добавление нового фермера
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы</param>
        private void OnAddFarmerEvent(object? sender, EventArgs e)
        {
            model.AddFarmer("Иван", "Иванов", "+1234567890", 10000, 20, "Улица Пушкина, дом Колотушкина", "Смешанный", DateOnly.FromDateTime(DateTime.Now));
        }

        /// <summary>
        /// Удаление существующего фермера
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент, инициализирующий фермера, которого надо удалить</param>
        private void OnRemoveFarmerEvent(object? sender, FarmerIDEventArgs e)
        {
            int id = 0;
            if (ValidateInt(e.ID, out id))
            {
                model.RemoveFarmer(id);
            }
        }

        /// <summary>
        /// Обновление данных фермера после проверки всех полей
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент с новыми данными фермера</param>
        private void OnUpdateFarmerEvent(object? sender, FarmerInfoEventArgs e)
        {
            int id = e.ID;

            if (ValidateText(e.farmerName, out string farmerName) &&
                ValidateText(e.farmerSurname, out string farmerSurname) &&
                ValidatePhoneNumber(e.phoneNumber, out string phoneNumber) &&
                ValidateFloat(e.finacialCapital, out float finacialCapital) &&
                ValidateFloat(e.fieldArea, out float fieldArea) &&
                ValidateText(e.farmAddress, out string farmAddress) &&
                ValidateText(e.farmType, out string farmType) &&
                ValidateDate(e.registrationDate, out DateOnly registrationDate))
            {
                model.ChangeFarmer(id, farmerName, farmerSurname, phoneNumber, (decimal)finacialCapital, fieldArea, farmAddress, farmType, registrationDate);
            }
        }

        /// <summary>
        /// Чтение фермера по ID и передача его во View
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент с ID фермера</param>
        private void OnReadFarmerEvent(object? sender, FarmerIDEventArgs e)
        {
            if (ValidateInt(e.ID, out int id))
            {
                view.ReadFarmer(ToDTO(model.ReadFarmer(id)));
            }
        }

        /// <summary>
        /// Обмен землёй между фермерами с показом ошибки при неудаче
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент с ID покупателя, продавца и площадью земли</param>
        private void OnExchangeEvent(object? sender, ExchangeEventArgs e)
        {
            if (ValidateInt(e.payerFarmerID, out int payerFarmerID) &&
                ValidateInt(e.sellerFarmerID, out int sellerFarmerID) &&
                ValidateFloat(e.fieldArea, out float fieldArea))
            {
                int result = model.ExchangeField(payerFarmerID, sellerFarmerID, fieldArea, fieldUnitCost);

                if (result == 0)
                {
                    view.ShowError("Недостаточно средств.");
                }
                if (result == -1)
                {
                    view.ShowError("Недостаточно земли.");
                }
            }
        }

        /// <summary>
        /// Показ фермеров выбранного типа хозяйства или всех фермеров
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент с выбранным типом хозяйства</param>
        private void OnFarmTypeEvent(object? sender, FarmTypeEventArgs e)
        {
            if (ValidateText(e.farmType, out string farmType))
            {
                if (farmType == "Все")
                {
                    ShowAllFarmers();
                }
                else
                {
                    view.ShowFarmersGroup(model.FarmTypeGroup(farmType).Select(ToDTO).ToList());
                }
            }
        }

        /// <summary>
        /// Обновление списка фермеров при изменении данных в модели
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент со всеми фермерами для обновления списка</param>
        private void OnDataChanged(object? sender, FarmersEventArgs e)
        {
            view.ShowFarmers(e.farmers);
        }

        /// <summary>
        /// Преобразование фермера в DTO для передачи во View
        /// </summary>
        /// <param name="farmer">Фермер из модели</param>
        /// <returns>DTO с данными фермера</returns>
        private FarmerDTO ToDTO(Farmer farmer)
        {
            return new FarmerDTO(farmer.ID, farmer.farmerName, farmer.farmerSurname, farmer.phoneNumber, farmer.finacialCapital, farmer.fieldArea, farmer.farmAddress, farmer.farmType, farmer.registrationDate);
        }

        /// <summary>
        /// Показ всех фермеров во View
        /// </summary>
        private void ShowAllFarmers()
        {
            view.ShowFarmers(model.GetAllFarmers().Select(ToDTO).ToList());
        }

        /// <summary>
        /// Получение фермера по ID и передача его в форму View
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент с ID фермера</param>
        private void OnGetFarmerEvent(object? sender, FarmerIDEventArgs e)
        {
            if (ValidateInt(e.ID, out int id))
            {
                view.SetupFarmer(ToDTO(model.ReadFarmer(id)));
            }
        }

        /// <summary>
        /// Получение двух фермеров по ID и передача их во View для обмена
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргумент с ID покупателя и продавца</param>
        private void OnGetTradersEvent(object? sender, TradersIDsEventArgs e)
        {
            if (ValidateInt(e.payerID, out int payerID))
            {
                if (ValidateInt(e.sellerID, out int sellerID))
                {
                    view.MakeAnExchange(ToDTO(model.ReadFarmer(payerID)), ToDTO(model.ReadFarmer(sellerID)));
                }
            }
        }

        /// <summary>
        /// Метод, проверяющий текст на правильность ввода
        /// </summary>
        /// <param name="text">Текст для проверки</param>
        /// <param name="value">Обрезанный текст, если проверка прошла</param>
        /// <returns>true, если текст не пустой, иначе false</returns>
        private bool ValidateText(string text, out string value)
        {
            if (string.IsNullOrEmpty(text.Trim()))
            {
                view.ShowError("Поле пустое.");
                value = string.Empty;
                return false;
            }
            else
            {
                value = text.Trim();
                return true;
            }
        }

        /// <summary>
        /// Метод, проверяющий текст на возможность перевода в число
        /// </summary>
        /// <param name="text">Текст для проверки</param>
        /// <param name="value">Полученное целое число</param>
        /// <returns>true, если число корректное, иначе false</returns>
        private bool ValidateInt(string text, out int value)
        {
            string stringValue = string.Empty;

            if (ValidateText(text, out stringValue))
            {
                if (!int.TryParse(stringValue, out int intValue) || intValue < 0 || intValue > int.MaxValue)
                {
                    view.ShowError("В этом поле разрешены только неотрицательные числа.");
                    value = 0;
                    return false;
                }
                else
                {
                    value = intValue;
                    return true;
                }
            }
            else
            {
                view.ShowError("Пустое значение.");
                value = 0;
                return false;
            }
        }

        /// <summary>
        /// Метод, проверяющий текст на возможность перевода в число с плавающей точкой
        /// </summary>
        /// <param name="text">Текст для проверки</param>
        /// <param name="value">Полученное число</param>
        /// <returns>true, если число корректное, иначе false</returns>
        private bool ValidateFloat(string text, out float value)
        {
            string stringValue = string.Empty;

            if (ValidateText(text, out stringValue))
            {
                if (!float.TryParse(stringValue, out float floatValue) || floatValue < 0 || floatValue > float.MaxValue)
                {
                    view.ShowError("В этом поле разрешены только неотрицательные числа.");
                    value = 0;
                    return false;
                }
                else
                {
                    value = floatValue;
                    return true;
                }
            }
            else
            {
                view.ShowError("Пустое значение.");
                value = 0;
                return false;
            }
        }

        /// <summary>
        /// Метод, проверяющий текст на правильный формат даты
        /// </summary>
        /// <param name="text">Текст для проверки</param>
        /// <param name="value">Полученная дата</param>
        /// <returns>true, если дата корректная, иначе false</returns>
        private bool ValidateDate(string text, out DateOnly value)
        {
            string stringValue = string.Empty;

            if (ValidateText(text, out stringValue))
            {
                if (!DateOnly.TryParse(stringValue, out DateOnly dateValue))
                {
                    view.ShowError("Неверный формат даты.");
                    value = DateOnly.MinValue;
                    return false;
                }
                else
                {
                    value = dateValue;
                    return true;
                }
            }
            else
            {
                view.ShowError("Пустое значение.");
                value = DateOnly.MinValue;
                return false;
            }
        }

        /// <summary>
        /// Проверяет, что номер телефона — это последовательность цифр,
        /// возможно с '+' в начале.
        /// </summary>
        /// <param name="text">Текст для проверки.</param>
        /// <param name="value">Обрезанный номер телефона, если проверка прошла.</param>
        /// <returns>true, если номер корректный, иначе false.</returns>
        private bool ValidatePhoneNumber(string text, out string value)
        {
            string stringValue = string.Empty;

            if (ValidateText(text, out stringValue))
            {
                if (stringValue[0] != '+' && !char.IsDigit(stringValue[0]))
                {
                    ShowError();

                    value = string.Empty;
                    return false;
                }

                bool allDigits = true;
                for (int i = 1; i < stringValue.Length; i++)
                {
                    if (!char.IsDigit(stringValue[i]))
                    {
                        allDigits = false;
                        break;
                    }
                }

                if (stringValue[0] == '+' && stringValue.Length < 2)
                {
                    ShowError();

                    value = string.Empty;
                    return false;
                }
                if (!allDigits)
                {
                    ShowError();

                    value = string.Empty;
                    return false;
                }

                value = stringValue;
                return true;

                void ShowError()
                {
                    view.ShowError("Номер должен представлять из себя последовательность цифр с '+' в начале или без него.");
                }
            }
            else
            {
                view.ShowError("Пустое значение.");
                value = string.Empty;
                return false;
            }
        }
    }
}