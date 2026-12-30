using System.Text.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Tolkar svar från OpenRouter och hanterar ogiltig JSON och tomma svar.
/// </summary>
public static class OpenRouterResponseParser
{
    public static ChatReply Parse(int statusCode, string body)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(body);
            JsonElement choice = document.RootElement.GetProperty("choices")[0];

            string? text = choice.GetProperty("message")
                                 .GetProperty("content")
                                 .GetString();

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ChatException("Svaret från AI-tjänsten var tomt.");
            }

            string? finishReason = choice.GetProperty("finish_reason").GetString();

            return new ChatReply(text.Trim(), finishReason);
        }
        catch (JsonException ex)
        {
            throw new ChatException(
                "Svaret från AI-tjänsten kunde inte läsas.",
                inner: ex);
        }
    }
}