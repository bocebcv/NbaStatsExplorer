using System.ComponentModel.DataAnnotations;

namespace NbaStats.Application.Models;

// One message of the conversation. Role is "user" or "assistant".
public record ChatTurn(string Role, string Text);

public record ChatReply(string Text);

public class ChatRequest
{
    // The whole conversation so far, so the model understands follow-up questions.
    [Required, MinLength(1), MaxLength(20)]
    public List<ChatTurn> Messages { get; set; } = [];
}