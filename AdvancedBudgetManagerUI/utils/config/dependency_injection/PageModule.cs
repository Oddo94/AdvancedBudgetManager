using AdvancedBudgetManager.utils.enums;
using AdvancedBudgetManager.view.page;
using Autofac;
using Microsoft.UI.Xaml.Controls;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    /// <summary>
    /// Class that registers the dependency injection components related to the UI pages.
    /// </summary>
    public class PageModule : Module {
        protected override void Load(ContainerBuilder builder) {
            RegisterPage<BudgetSummaryPage>(builder, PageKey.BudgetSummaryPage);
            RegisterPage<IncomesPage>(builder, PageKey.IncomesPage);
            RegisterPage<ExpensesPage>(builder, PageKey.ExpensesPage);
            RegisterPage<DebtsPage>(builder, PageKey.DebtsPage);
            RegisterPage<SavingsPage>(builder, PageKey.SavingsPage);
            RegisterPage<RegularDataInsertionMainPage>(builder, PageKey.RegularInsertionPage);
            RegisterPage<IncomesRegularInsertionPage>(builder, PageKey.IncomesRegularInsertionPage);
        }

        private static void RegisterPage<TPageImplementation>(ContainerBuilder builder, PageKey key)
            where TPageImplementation : class {
            builder.RegisterType<TPageImplementation>()
                   .Keyed<Page>(key);
        }
    }
}
