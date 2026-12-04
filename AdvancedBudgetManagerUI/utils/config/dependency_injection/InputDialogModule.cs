using AdvancedBudgetManager.view.dialog;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    /// <summary>
    /// Class that registers the dependency injection components related to UI dialogs.
    /// </summary>
    public class InputDialogModule : Module {
        protected override void Load(ContainerBuilder builder) {
            builder.RegisterType<ConfirmationCodeInputDialog>();
        }
    }
}
