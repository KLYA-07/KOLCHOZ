using DataAccessLayer;
using Ninject.Modules;
using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Модуль настройки зависимостей для Ninject. Привязывает интерфейсы к их реализациям.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Загружает привязки: репозиторий, модель и бизнес-сервис. Все в singleton.
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<Farmer>>().To<DapperRepository<Farmer>>().InSingletonScope();
            Bind<IModel<Farmer>>().To<Logic>().InSingletonScope();
            Bind<IBusinessService>().To<BusinessService>().InSingletonScope();
        }
    }
}