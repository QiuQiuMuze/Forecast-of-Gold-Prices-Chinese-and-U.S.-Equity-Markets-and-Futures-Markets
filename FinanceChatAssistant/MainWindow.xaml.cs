using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace FinanceChatAssistant
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DomainFilter _filter = new();
        private readonly SettingsManager _settings = new();
        private OpenAIClient? _client;
        private string _apiKey = string.Empty;

        public ObservableCollection<ChatMessage> ChatMessages { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            _apiKey = _settings.LoadApiKey();
            ApiKeyBox.Password = _apiKey;

            if (!string.IsNullOrWhiteSpace(_apiKey))
            {
                _client = new OpenAIClient(_apiKey);
                SaveStatus.Text = "Loaded saved key.";
            }
        }

        private async void Send_Click(object sender, RoutedEventArgs e)
        {
            var userText = UserInput.Text.Trim();
            if (string.IsNullOrEmpty(userText))
            {
                return;
            }

            ChatMessages.Add(new ChatMessage { Sender = "User", Message = userText });
            UserInput.Clear();

            if (!_filter.IsAllowed(userText))
            {
                ChatMessages.Add(new ChatMessage
                {
                    Sender = "Assistant",
                    Message = "抱歉，我只知道回答黄金价格、中国/美国股市和期货市场相关的问题。"
                });
                return;
            }

            if (_client == null)
            {
                ChatMessages.Add(new ChatMessage
                {
                    Sender = "Assistant",
                    Message = "请先在设置页填写有效的 OpenAI API Key。"
                });
                return;
            }

            await SendToOpenAIAsync();
        }

        private async Task SendToOpenAIAsync()
        {
            try
            {
                var response = await _client!.SendChatAsync(GetConversationHistory()).ConfigureAwait(true);
                ChatMessages.Add(new ChatMessage { Sender = "Assistant", Message = response });
            }
            catch (Exception ex)
            {
                ChatMessages.Add(new ChatMessage
                {
                    Sender = "Assistant",
                    Message = $"请求失败: {ex.Message}"
                });
            }
        }

        private IEnumerable<ChatMessage> GetConversationHistory()
        {
            // Only forward user/assistant turns
            return ChatMessages.Where(m => m.Sender.Equals("User", StringComparison.OrdinalIgnoreCase) ||
                                           m.Sender.Equals("Assistant", StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private void SaveApiKey_Click(object sender, RoutedEventArgs e)
        {
            _apiKey = ApiKeyBox.Password.Trim();
            if (string.IsNullOrEmpty(_apiKey))
            {
                SaveStatus.Text = "API key cannot be empty.";
                _client = null;
                return;
            }

            _settings.SaveApiKey(_apiKey);
            _client = new OpenAIClient(_apiKey);
            SaveStatus.Text = "API key saved.";
        }

        private void ApiKeyBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            SaveStatus.Text = string.Empty;
        }
    }
}
