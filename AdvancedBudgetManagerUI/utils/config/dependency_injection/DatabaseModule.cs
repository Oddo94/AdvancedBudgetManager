using AdvancedBudgetManagerCore.utils.database;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    public class DatabaseModule : Module {
        protected override void Load(ContainerBuilder builder) {
            builder.RegisterType<MySqlDatabaseConnection>()
                   .Keyed<IDatabaseConnection>("MySqlDbConnection");
        }
    }
}
