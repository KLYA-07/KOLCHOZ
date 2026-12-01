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
        /// <param name="view">Некоторое представление</param>
        /// <param name="model">Некоторая модель</param>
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
        /// <param name="sender"></param>
        /// <param name="e">Аргумент, инициализирующий фермера, которого надо удалить</param>
        private void OnRemoveFarmerEvent(object? sender, FarmerIDEventArgs e)
        {
            int id = 0;
            if(ValidateInt(e.ID, out id))
            {
                model.RemoveFarmer(id);
            }
        }

        private void OnUpdateFarmerEvent(object? sender, FarmerInfoEventArgs e)
        {
            int id = e.ID;

            if (ValidateText(e.farmerName, out string farmerName) &&
                ValidateText(e.farmerSurname, out string farmerSurname) &&
                ValidateText(e.phoneNumber, out string phoneNumber) &&
                ValidateFloat(e.finacialCapital, out float finacialCapital) &&
                ValidateFloat(e.fieldArea, out float fieldArea) &&
                ValidateText(e.farmAddress, out string farmAddress) &&
                ValidateText(e.farmType, out string farmType) &&
                ValidateDate(e.registrationDate, out DateOnly registrationDate))
            {
                model.ChangeFarmer(id, farmerName, farmerSurname, phoneNumber, (decimal)finacialCapital, fieldArea, farmAddress, farmType, registrationDate);
            }
        }

        private void OnReadFarmerEvent(object? sender, FarmerIDEventArgs e)
        {
            if(ValidateInt(e.ID, out int id))
            {
                view.ReadFarmer(ToDTO(model.ReadFarmer(id)));
            }
        }

        private void OnExchangeEvent(object? sender, ExchangeEventArgs e)
        {
            if(ValidateInt(e.payerFarmerID, out int payerFarmerID) &&
                ValidateInt(e.sellerFarmerID, out int sellerFarmerID) &&
                ValidateFloat(e.fieldArea, out float fieldArea))
            {
                int result = model.ExchangeField(payerFarmerID, sellerFarmerID, fieldArea, fieldUnitCost);

                if(result == 0)
                {
                    view.ShowError("Недостаточно средств.");
                }
                if(result == -1)
                {
                    view.ShowError("Недостаточно земли.");
                }
            }
        }

        private void OnFarmTypeEvent(object? sender, FarmTypeEventArgs e)
        {
            if(ValidateText(e.farmType, out string farmType))
            {
                if(farmType == "Все")
                {
                    ShowAllFarmers();
                }
                else
                {
                    view.ShowFarmersGroup(model.FarmTypeGroup(farmType).Select(ToDTO).ToList());
                }
            }
        }

        private void OnDataChanged(object? sender, EventArgs e)
        {
            ShowAllFarmers();
        }

        private FarmerDTO ToDTO(Farmer farmer)
        {
            return new FarmerDTO(farmer.ID, farmer.farmerName, farmer.farmerSurname, farmer.phoneNumber, farmer.finacialCapital, farmer.fieldArea, farmer.farmAddress, farmer.farmType, farmer.registrationDate);
        }

        private void ShowAllFarmers()
        {
            view.ShowFarmers(model.GetAllFarmers().Select(ToDTO).ToList());
        }

        private void OnGetFarmerEvent(object? sender, FarmerIDEventArgs e)
        {
            if (ValidateInt(e.ID, out int id))
            {
                view.SetupFarmer(ToDTO(model.ReadFarmer(id)));
            }
        }

        private void OnGetTradersEvent(object? sender, TradersIDsEventArgs e)
        {
            if (ValidateInt(e.payerID, out int payerID))
            {
                if(ValidateInt(e.sellerID, out int sellerID))
                {
                    view.MakeAnExchange(ToDTO(model.ReadFarmer(payerID)), ToDTO(model.ReadFarmer(sellerID)));
                }
            }
        }

        /// <summary>
        /// Метод, проверяющий текст на правильность ввода
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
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
        /// <param name="text"></param>
        /// <returns></returns>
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
                view.ShowError("В этом поле разрешены только неотрицательные числа.");
                value = 0;
                return false;
            }
        }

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
                view.ShowError("В этом поле разрешены только неотрицательные числа.");
                value = 0;
                return false;
            }
        }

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
                view.ShowError("Неверный формат даты.");
                value = DateOnly.MinValue;
                return false;
            }
        }
    }
}
