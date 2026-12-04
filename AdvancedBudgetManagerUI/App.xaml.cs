using AdvancedBudgetManager.utils.config.dependency_injection;
using AdvancedBudgetManager.view.window;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using System;
using System.Threading.Tasks;
using AutofacContainer = Autofac.IContainer;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AdvancedBudgetManager {
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application {
        public static AutofacContainer? Container { get; private set; }

        private Window? loginWindow;


        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App() {
            this.InitializeComponent();

            IHost serviceProvider = DependencyInjectionConfig.Configure();
            Container = (AutofacContainer)serviceProvider.Services.GetAutofacRoot();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args) {
            if (Container == null) {
                throw new InvalidOperationException("An error occurred when trying to setup the required objects.");
            }

            loginWindow = App.Container.Resolve<LoginWindow>();

            if (loginWindow == null) {
                throw new InvalidOperationException("Unable to initialize the login window!");
            } else {
                loginWindow.Activate();

                FrameworkElement rootElement = (FrameworkElement)loginWindow.Content;

                if (!rootElement.IsLoaded) {
                    TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
                    rootElement.Loaded += (s, e) => tcs.SetResult(null!);

                    await tcs.Task;
                }

                XamlRoot loginWindowRoot = loginWindow.Content.XamlRoot;
            }
        }
    }
}
