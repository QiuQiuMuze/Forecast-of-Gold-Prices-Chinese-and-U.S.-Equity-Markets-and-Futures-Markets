namespace FinanceChatAssistant
{
    /// <summary>
    /// Simple chat message view model used for binding and API serialization.
    /// </summary>
    public class ChatMessage
    {
        public string Sender { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
