using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManagerCore.repository;
using AdvancedBudgetManagerCore.service;
using AdvancedBudgetManagerCore.service.app;
using AdvancedBudgetManagerCore.service.query;
using AdvancedBudgetManagerCore.utils.database;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    /// <summary>
    /// Class that registers the dependency injection components related to the service layer.
    /// </summary>
    public class ServiceModule : Module {
        protected override void Load(ContainerBuilder builder) {
            //Main services
            builder.RegisterType<LoginUserService>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IUserRepository),
                        (pi, ctx) => ctx.ResolveKeyed<IUserRepository>("UserRepo"))
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IUserSessionService),
                        (pi, ctx) => ctx.ResolveKeyed<IUserSessionService>("UserSessionService"))
                   .Keyed<LoginUserService>("LoginUserService");

            builder.RegisterType<RegisterUserService>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IUserRepository),
                        (pi, ctx) => ctx.ResolveKeyed<IUserRepository>("UserRepo"))
                   .Keyed<RegisterUserService>("RegisterUserService");

            builder.RegisterType<ResetPasswordService>()
                   .WithParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IUserRepository),
                        (pi, ctx) => ctx.ResolveKeyed<IUserRepository>("UserRepo"))
                   .Keyed<ResetPasswordService>("ResetPasswordService");

            RegisterQueryService<BudgetSummaryQueryService>(builder, true);
            RegisterQueryService<IncomeQueryService>(builder, true);
            RegisterQueryService<ExpenseQueryService>(builder, true);
            RegisterQueryService<DebtQueryService>(builder, true);
            RegisterQueryService<SavingQueryService>(builder, true);
            RegisterQueryService<IncomeTypeQueryService>(builder, false);

            //builder.RegisterType<IncomeService>()
            //    .WithParameter(
            //        (pi, ctx) => pi.ParameterType == typeof(IIncomeRepository),
            //        (pi, ctx) => ctx.ResolveKeyed<IIncomeRepository>("IncomeRepo"))
            //     .WithParameter(
            //        (pi, ctx) => pi.ParameterType == typeof(IUserSessionService),
            //        (pi, ctx) => ctx.ResolveKeyed<IUserSessionService>("UserSessionService"));

            RegisterAppService<IncomeService, IIncomeRepository>(builder, "IncomeRepo");


            //NavigationServices
            builder.RegisterType<WindowNavigationService>()
                   .As<IWindowNavigationService>()
                   .SingleInstance();

            builder.RegisterType<PageNavigationService>()
                   .As<IPageNavigationService>()
                   .InstancePerDependency();

            //Miscellaneous services
            builder.RegisterType<UserSessionService>()
                   .AsSelf()
                   .SingleInstance()
                   .Keyed<IUserSessionService>("UserSessionService");

            builder.RegisterType<EmailService>()
                   .AsSelf()
                   .SingleInstance()
                   .Keyed<EmailService>("EmailService");

            builder.RegisterType<ErrorService>()
                   .As<IErrorService>();
        }

        private static void RegisterQueryService<TImplementation>(ContainerBuilder builder, bool retrievesUserSpecificData)
            where TImplementation : class {
            if (retrievesUserSpecificData) {
                builder.RegisterType<TImplementation>()
                       .WithParameter(
                            (pi, ctx) => pi.ParameterType == typeof(IDatabaseConnection),
                            (pi, ctx) => ctx.ResolveKeyed<IDatabaseConnection>("MySqlDbConnection"))
                       .WithParameter(
                            (pi, ctx) => pi.ParameterType == typeof(IUserSessionService),
                            (pi, ctx) => ctx.ResolveKeyed<IUserSessionService>("UserSessionService"));
            } else {
                builder.RegisterType<TImplementation>()
                      .WithParameter(
                           (pi, ctx) => pi.ParameterType == typeof(IDatabaseConnection),
                           (pi, ctx) => ctx.ResolveKeyed<IDatabaseConnection>("MySqlDbConnection"));
            }
        }

        private static void RegisterAppService<TAppServiceImplementation, TRepositoryType>(ContainerBuilder builder, string key)
            where TAppServiceImplementation : class
            where TRepositoryType : class {
            builder.RegisterType<TAppServiceImplementation>()
                .WithParameter(
                    (pi, ctx) => pi.ParameterType == typeof(TRepositoryType),
                    (pi, ctx) => ctx.ResolveKeyed<TRepositoryType>(key))
                 .WithParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IUserSessionService),
                    (pi, ctx) => ctx.ResolveKeyed<IUserSessionService>("UserSessionService"));
        }
    }
}
