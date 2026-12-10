using AdvancedBudgetManager;
using AdvancedBudgetManager.utils.enums;
using AdvancedBudgetManager.utils.misc;
using Autofac;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AdvancedBudgetManagerUI.view.window {
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class UserDashboard : Window {
        private IPageNavigationService? navigationService;
        public UserDashboard() {
            this.InitializeComponent();

            AppWindow appWindow = this.AppWindow;
            if (appWindow.Presenter is OverlappedPresenter presenter) {
                presenter.Maximize();
            }

            appWindow.Hide();

            if (App.Container != null) {
                this.navigationService = App.Container.Resolve<IPageNavigationService>();
                navigationService.Initialize(this.userDashboardContentFrame);

                //Sets the default page on app startup
                navigationService.Show(PageKey.BudgetSummaryPage);
            }
        }

        private void NavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args) {
            if (args.SelectedItem is NavigationViewItem selectedItem && navigationService != null) {
                String pageName = selectedItem.Tag?.ToString() ?? String.Empty;

                switch (pageName) {
                    case "budgetSummaryPage":
                        navigationService.Show(PageKey.BudgetSummaryPage);
                        break;

                    case "incomesPage":
                        navigationService.Show(PageKey.IncomesPage);
                        break;

                    case "expensesPage":
                        navigationService.Show(PageKey.ExpensesPage);
                        break;

                    case "debtsPage":
                        navigationService.Show(PageKey.DebtsPage);
                        break;

                    case "savingsPage":
                        navigationService.Show(PageKey.SavingsPage);
                        break;

                    case "regularInsertion":
                        navigationService.Show(PageKey.RegularInsertionPage);
                        break;

                    default:
                        break;
                }
            }
        }
    }
}
