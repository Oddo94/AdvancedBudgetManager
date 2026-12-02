using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    public static class DependencyInjectionConfig {
        public static IHost Configure() {
            ContainerBuilder containerBuilder = new ContainerBuilder();

            IHostBuilder appBuilder = Host.CreateDefaultBuilder();
            appBuilder.UseServiceProviderFactory(new AutofacServiceProviderFactory());

            appBuilder.ConfigureContainer<ContainerBuilder>(containerBuilder => {
                containerBuilder.RegisterModule<DatabaseModule>();
                containerBuilder.RegisterModule<MiscellaneousModule>();
                containerBuilder.RegisterModule<RepositoryModule>();
                containerBuilder.RegisterModule<ServiceModule>();
                containerBuilder.RegisterModule<ViewModelModule>();
                containerBuilder.RegisterModule<InputDialogModule>();
                containerBuilder.RegisterModule<WindowModule>();
                containerBuilder.RegisterModule<PageModule>();
            }
            );

            return appBuilder.Build();
        }

    }
}
