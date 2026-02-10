using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OpenAI;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;



public class ChatGPTManager : MonoBehaviour
{
    public OnResponseEvent OnResponse;
    //public InputField inputField;
    public TMP_InputField inputField;

    [System.Serializable]
    public class OnResponseEvent : UnityEvent<string> { }
    private OpenAIApi openAI = new OpenAIApi();
    private List<ChatMessage> messages = new List<ChatMessage>();

    public async void AskChatGPT(string newText)
    {
        // Neue Nachricht vom Benutzer erstellen
        ChatMessage newMessage = new ChatMessage();
        newMessage.Content = newText;
        //newMessage.Content = inputField.text;

        newMessage.Role = "user";
        messages.Add(newMessage);

        // Anfrage für Chat-Vervollständigung vorbereiten
        CreateChatCompletionRequest request = new CreateChatCompletionRequest();
        request.Messages = messages;
        request.Model = "gpt-4";

        // Anfrage an OpenAI senden und Antwort erhalten
        var response = await openAI.CreateChatCompletion(request);


        // Antwort überprüfen und zur Nachrichtenliste hinzufügen
        if (response.Choices != null && response.Choices.Count > 0)
        {
            var chatResponse = response.Choices[0].Message;
            messages.Add(chatResponse);

            // Antwortinhalt in der Konsole anzeigen
            Debug.Log(chatResponse.Content);

            OnResponse.Invoke(chatResponse.Content);
        }
    }
    public void AskChatGPTFromInput()
{
    string newText = inputField.text;
    AskChatGPT(newText);
}

}


