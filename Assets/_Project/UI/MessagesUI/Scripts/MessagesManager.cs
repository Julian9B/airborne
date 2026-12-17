namespace Airborne.UI.Messages
{
    using Airborne.Core.Messaging;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;

    public class MessagesManager : MonoBehaviour
    {
        public static MessagesManager instance;

        [SerializeField] Transform messageParent;
        [SerializeField] GameObject messagePrefab;
        [SerializeField] GameObject secondaryMessagePrefab;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            MessageRequests.MessageRequested += HandleMessageRequested;
        }

        private void OnDestroy()
        {
            MessageRequests.MessageRequested -= HandleMessageRequested;

            if (instance == this)
            {
                instance = null;
            }
        }

        private void HandleMessageRequested(string message, string secondaryMessage)
        {
            if (secondaryMessage == null)
            {
                CreateMessage(message);
                return;
            }

            CreateMessage(message, secondaryMessage);
        }

        public void CreateMessage (string message)
        {
            GameObject newMessage = Instantiate(messagePrefab, messageParent);

            Button messageButton = newMessage.GetComponent<Button>();
            TMP_Text label = messageButton.transform.Find("MessageLabel").GetComponent<TextMeshProUGUI>();
            label.text = message;
        }

        public void CreateMessage(string message, string secondaryMessage)
        {
            GameObject newMessage = Instantiate(secondaryMessagePrefab, messageParent);

            Button messageButton = newMessage.GetComponent<Button>();
            TMP_Text label = messageButton.transform.Find("MessageLabel").GetComponent<TextMeshProUGUI>();
            label.text = message;
            TMP_Text secondaryLabel = messageButton.transform.Find("SecondaryMessageLabel").GetComponent<TextMeshProUGUI>();
            secondaryLabel.text = secondaryMessage;
        }
    }
}
