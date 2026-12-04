using AdvancedBudgetManagerCore.repository;
using AdvancedBudgetManagerCore.utils.database;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    /// <summary>
    /// Class that registers the dependency injection components related to the repository layer.
    /// </summary>
    public class RepositoryModule : Module {
        protected override void Load(ContainerBuilder builder) {
            RegisterRepository<UserRepository, IUserRepository>(builder, "UserRepo");
            RegisterRepository<IncomeRepository, IIncomeRepository>(builder, "IncomeRepo");
            RegisterRepository<ExpenseRepository, IExpenseRepository>(builder, "ExpenseRepo");
            RegisterRepository<DebtRepository, IDebtRepository>(builder, "DebtRepo");
            RegisterRepository<SavingRepository, ISavingRepository>(builder, "SavingRepo");
            RegisterRepository<CreditorRepository, ICreditorRepository>(builder, "CreditorRepo");
        }

        private static void RegisterRepository<TImplementation, TInterface>(ContainerBuilder builder, string key)
          where TImplementation : class, TInterface
          where TInterface : class {
            builder.RegisterType<TImplementation>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IDatabaseConnection),
                        (pi, ctx) => ctx.ResolveKeyed<IDatabaseConnection>("MySqlDbConnection"))
                   .Keyed<TInterface>(key);
        }
    }
}
