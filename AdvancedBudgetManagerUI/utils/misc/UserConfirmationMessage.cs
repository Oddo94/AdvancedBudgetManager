using CommunityToolkit.Mvvm.Messaging.Messages;

namespace AdvancedBudgetManager.utils.misc {
    public class UserConfirmationMessage : AsyncRequestMessage<bool> {
        private string title;
        private string content;

        public UserConfirmationMessage(string title, string content) {
            this.title = title;
            this.content = content;
        }

        public string Title {
            get { return this.title; }
            set { this.title = value; }
        }

        public string Content {
            get { return this.content; }
            set { this.content = value; }
        }
    }
}
