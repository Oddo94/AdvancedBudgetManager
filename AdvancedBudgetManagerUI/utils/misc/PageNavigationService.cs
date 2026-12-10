using AdvancedBudgetManager.utils.enums;
using Autofac;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;

namespace AdvancedBudgetManager.utils.misc {
    public class PageNavigationService : IPageNavigationService {
        private Frame frame = new Frame();
        private readonly ILifetimeScope rootScope;

        public PageNavigationService(ILifetimeScope rootScope) {
            this.rootScope = rootScope;
        }

        public void Initialize(Frame frame) {
            this.frame = frame;
        }

        public void Show(PageKey pageKey) {
            ILifetimeScope scope = rootScope.BeginLifetimeScope();
            Page page = scope.ResolveKeyed<Page>(pageKey);

            frame.Content = page;

            Debug.WriteLine($"Content: {frame.Content?.GetType().Name}");
            Debug.WriteLine($"Visibility: {frame.Visibility}");
            Debug.WriteLine($"IsLoaded: {frame.IsLoaded}");
            Debug.WriteLine($"ActualWidth: {frame.ActualWidth}");
            Debug.WriteLine($"ActualHeight: {frame.ActualHeight}");
        }
    }
}
