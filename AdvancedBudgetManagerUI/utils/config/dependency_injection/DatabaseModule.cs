using AdvancedBudgetManagerCore.utils.database;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    /// <summary>
    /// Class that registers the dependency injection components related to the database layer.
    /// </summary>
    public class DatabaseModule : Module {
        protected override void Load(ContainerBuilder builder) {
            builder.RegisterType<MySqlDatabaseConnection>()
                   .Keyed<IDatabaseConnection>("MySqlDbConnection");
        }
    }
}
