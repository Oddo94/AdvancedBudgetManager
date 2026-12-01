using AdvancedBudgetManager.view.dialog;
using Autofac;

namespace AdvancedBudgetManager.utils.config.dependency_injection {
    public class InputDialogModule : Module {
        protected override void Load(ContainerBuilder builder) {
            builder.RegisterType<ConfirmationCodeInputDialog>();
        }
    }
}
