using AdvancedBudgetManager.view_model;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AdvancedBudgetManager.view.page {
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class IncomesRegularInsertionPage : Page {
        private IncomesRegularInsertionViewModel incomesRegularInsertionViewModel;
        public IncomesRegularInsertionPage([NotNull] IncomesRegularInsertionViewModel incomesRegularInsertionViewModel) {
            this.incomesRegularInsertionViewModel = incomesRegularInsertionViewModel;

            InitializeComponent();
        }


        public void IncomeTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            Debug.WriteLine($"Selected income type {e.AddedItems[0].ToString()} having ID: {incomesRegularInsertionViewModel.IncomeTypeId}");
        }
    }
}
