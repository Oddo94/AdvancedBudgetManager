using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManager.view.window;
using AdvancedBudgetManagerCore.utils.enums;
using AdvancedBudgetManagerCore.view_model;
using AdvancedBudgetManagerUI.view.window;
using Autofac;
using Microsoft.UI.Xaml;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    public class WindowModule : Module {
        /// <summary>
        /// Class that registers the dependency injection components related to the UI windows.
        /// </summary>
        protected override void Load(ContainerBuilder builder) {
            builder.RegisterType<LoginWindow>();

            builder.RegisterType<UserDashboard>();

            builder.RegisterType<ConfirmEmailWindow>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(EmailConfirmationViewModel),
                        (pi, ctx) => ctx.ResolveKeyed<EmailConfirmationViewModel>("PasswordResetEmailConfirmationVM"))
                   .OnActivated(e => {
                       Window window = (Window)e.Instance;
                       IWindowProvider windowProvider = e.Context.Resolve<IWindowProvider>();

                       windowProvider.Register(window);
                   })
                   .Keyed<Window>(WindowKey.ConfirmEmailWindow);

            builder.RegisterType<ResetPasswordWindow>()
                   .Keyed<Window>(WindowKey.ResetPasswordWindow);

            builder.RegisterType<RegisterUserWindow>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(EmailConfirmationViewModel),
                        (pi, ctx) => ctx.ResolveKeyed<EmailConfirmationViewModel>("UserRegistrationEmailConfirmationVM"))
                   .Keyed<Window>(WindowKey.RegisterUserWindow);
        }
    }
}
