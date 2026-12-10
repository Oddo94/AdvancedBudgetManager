using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManagerCore.utils.enums;
using Autofac;
using Microsoft.UI.Xaml.Controls;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AdvancedBudgetManager.view.page {
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class RegularDataInsertionMainPage : Page {
        private IPageNavigationService? navigationService;
        public RegularDataInsertionMainPage() {
            this.InitializeComponent();

            if (App.Container != null) {
                this.navigationService = App.Container.Resolve<IPageNavigationService>();
                this.navigationService.Initialize(this.regularDataInsertionFrame);
            }
        }

        private void BudgetItemComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (e.AddedItems[0] is string && navigationService != null) {
                string budgetItemName = e.AddedItems[0]?.ToString() ?? String.Empty;
                BudgetItem budgetItem = BudgetItemExtensions.GetTypeByDescription(budgetItemName);

                switch (budgetItem) {
                    case BudgetItem.Income:
                        navigationService.Show(utils.enums.PageKey.IncomesRegularInsertionPage);
                        break;

                    default:
                        Console.WriteLine($"Unknown page: {budgetItem.ToString()}");
                        break;
                }
            }
        }
    }
}
