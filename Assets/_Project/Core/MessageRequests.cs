namespace Airborne.Core.Messaging
{
    using System;

    public static class MessageRequests
    {
        public static event Action<string, string> MessageRequested;

        public static void RequestMessage(string message, string secondaryMessage = null)
        {
            MessageRequested?.Invoke(message, secondaryMessage);
        }
    }
}
