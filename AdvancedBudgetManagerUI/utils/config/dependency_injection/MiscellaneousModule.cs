using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManagerCore.model.message;
using AdvancedBudgetManagerCore.utils.security;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    /// <summary>
    /// Class that registers dependency injection components which are not related to each other but are used across the application.
    /// </summary>
    public class MiscellaneousModule : Module {
        protected override void Load(ContainerBuilder builder) {
            //1.Notifiers
            builder.RegisterType<UserRegistrationEmailConfirmationNotifier>()
                   .SingleInstance()
                   .Keyed<IConfirmationNotifier>("UserRegistrationNotifier");

            builder.RegisterType<PasswordResetEmailConfirmationNotifier>()
                   .SingleInstance()
                   .Keyed<IConfirmationNotifier>("PasswordResetNotifier");

            //2.Providers
            builder.RegisterType<WindowProvider>()
                   .As<IWindowProvider>()
                   .SingleInstance();

            //3.Others
            builder.RegisterType<PasswordSecurityManager>();
            builder.RegisterType<DateTimeUtils>();
            builder.RegisterType<InputDataValidator>();
            builder.RegisterType<UIComponentInitUtils>();
        }
    }
}
