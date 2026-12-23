using AdvancedBudgetManager.utils.misc;
using AdvancedBudgetManager.view_model;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;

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

        private void IncomesRegularInsertionPage_Loaded(object sender, RoutedEventArgs e) {
            WeakReferenceMessenger.Default.Register<UserConfirmationMessage>(this, (r, msg) => {
                msg.Reply(ShowConfirmationDialogAsync(msg.Title, msg.Content));
            });

            WeakReferenceMessenger.Default.Register<UserInfoMessage>(this, (r, msg) => {
                msg.Reply(ShowInformationDialogAsync(msg.Title, msg.Content));
            });
        }


        private void IncomesRegularInsertionPage_Unloaded(object sender, RoutedEventArgs e) {
            WeakReferenceMessenger.Default.UnregisterAll(this);
        }


        private async Task<bool> ShowConfirmationDialogAsync(string title, string content) {
            ContentDialog confirmationDialog = new ContentDialog {
                Title = title,
                Content = content,
                PrimaryButtonText = "Yes",
                CloseButtonText = "No",
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult result = await confirmationDialog.ShowAsync();

            return result == ContentDialogResult.Primary;
        }

        private async Task<bool> ShowInformationDialogAsync(string title, string content) {
            ContentDialog informationDialog = new ContentDialog {
                Title = title,
                Content = content,
                PrimaryButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult result = await informationDialog.ShowAsync();

            return result == ContentDialogResult.Primary;
        }

        private void IncomeValueTextBox_BeforeTextChanging(object sender, TextBoxBeforeTextChangingEventArgs e) {
            e.Cancel = e.NewText.Any(x => !char.IsAsciiDigit(x));

        }
    }
}
