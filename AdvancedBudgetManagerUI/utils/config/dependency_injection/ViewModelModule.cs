using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManager.view_model;
using AdvancedBudgetManagerCore.model.message;
using AdvancedBudgetManagerCore.service;
using AdvancedBudgetManagerCore.service.app;
using AdvancedBudgetManagerCore.service.query;
using AdvancedBudgetManagerCore.view_model;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    /// <summary>
    /// Class that registers the dependency injection components related to the view model layer.
    /// </summary>
    public class ViewModelModule : Module {
        protected override void Load(ContainerBuilder builder) {
            builder.RegisterType<LoginViewModel>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(LoginUserService),
                        (pi, ctx) => ctx.ResolveKeyed<LoginUserService>("LoginUserService")
            );

            /*Since the constructor of SharedPropertiesViewModelWrapper needs two EmailConfirmationViewModel the way in which they
             they are injected will be determined by their parameter name*/
            builder.RegisterType<SharedPropertiesViewModelWrapper>()
                   .WithParameter(
                        (pi, ctx) => pi.Name == "userRegistrationEmailConfirmationVM",
                        (pi, ctx) => ctx.ResolveKeyed<EmailConfirmationViewModel>("UserRegistrationEmailConfirmationVM"))
                   .WithParameter(
                        (pi, ctx) => pi.Name == "passwordResetEmailConfirmationVM",
                        (pi, ctx) => ctx.ResolveKeyed<EmailConfirmationViewModel>("PasswordResetEmailConfirmationVM"));

            builder.RegisterType<RegisterUserViewModel>()
                   .SingleInstance()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(RegisterUserService),
                        (pi, ctx) => ctx.ResolveKeyed<RegisterUserService>("RegisterUserService"));

            builder.RegisterType<ResetPasswordViewModel>()
                   .SingleInstance()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(ResetPasswordService),
                        (pi, ctx) => ctx.ResolveKeyed<ResetPasswordService>("ResetPasswordService"));

            builder.RegisterType<EmailConfirmationViewModel>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IConfirmationNotifier),
                        (pi, ctx) => ctx.ResolveKeyed<IConfirmationNotifier>("UserRegistrationNotifier"))
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(EmailService),
                        (pi, ctx) => ctx.ResolveKeyed<EmailService>("EmailService"))
                   .Keyed<EmailConfirmationViewModel>("UserRegistrationEmailConfirmationVM");

            builder.RegisterType<EmailConfirmationViewModel>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IConfirmationNotifier),
                        (pi, ctx) => ctx.ResolveKeyed<IConfirmationNotifier>("PasswordResetNotifier"))
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(EmailService),
                        (pi, ctx) => ctx.ResolveKeyed<EmailService>("EmailService"))
                   .Keyed<EmailConfirmationViewModel>("PasswordResetEmailConfirmationVM");

            RegisterViewModel<BudgetSummaryViewModel, BudgetSummaryQueryService>(builder);
            RegisterViewModel<IncomesViewModel, IncomeQueryService>(builder);
            RegisterViewModel<ExpensesViewModel, ExpenseQueryService>(builder);
            RegisterViewModel<DebtsViewModel, DebtQueryService>(builder);
            RegisterViewModel<SavingsViewModel, SavingQueryService>(builder);
            RegisterDataInsertionViewModel<IncomesRegularInsertionViewModel, IncomeTypeQueryService, IncomeService>(builder);
        }

        private static void RegisterViewModel<TViewModelImplementation, TQueryServiceImplementation>(ContainerBuilder builder)
            where TViewModelImplementation : class
            where TQueryServiceImplementation : class {
            builder.RegisterType<TViewModelImplementation>()
                   .SingleInstance()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(TQueryServiceImplementation),
                        (pi, ctx) => ctx.Resolve<TQueryServiceImplementation>())
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(DateTimeUtils),
                        (pi, ctx) => ctx.Resolve<DateTimeUtils>())
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(InputDataValidator),
                        (pi, ctx) => ctx.Resolve<InputDataValidator>())
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(UIComponentInitUtils),
                        (pi, ctx) => ctx.Resolve<UIComponentInitUtils>());
        }

        private static void RegisterDataInsertionViewModel<TViewModelImplementation, TQueryServiceImplementation, TAppServiceImplementation>(ContainerBuilder builder)
           where TViewModelImplementation : class
           where TQueryServiceImplementation : class
           where TAppServiceImplementation : class {
            builder.RegisterType<TViewModelImplementation>()
                   .SingleInstance()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(TQueryServiceImplementation),
                        (pi, ctx) => ctx.Resolve<TQueryServiceImplementation>())
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(TAppServiceImplementation),
                        (pi, ctx) => ctx.Resolve<TAppServiceImplementation>());
        }
    }
}
