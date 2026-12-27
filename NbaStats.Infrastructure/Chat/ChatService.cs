using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Chat;
using NbaStats.Application.Models;

namespace NbaStats.Infrastructure.Chat;

public partial class ChatService : IChatService
{
    private const int MaxMessageLength = 1000;

    private const string SystemPrompt = """
        You are the assistant of an NBA statistics app.
        Rules:
        - Answer only with numbers that come from the tools. Never invent or guess statistics.
        - The data covers the regular seasons 2022 (2022-23), 2023 (2023-24) and 2024 (2024-25).
          A season is named by the year it starts, so "2023" means 2023-24.
          If the user asks for another season, say that it is not available.
        - If the user does not name a season, use 2024 and say so in the answer.
        - When the user names a player, call FindPlayers first to get the id.
          If several players match, ask the user which one they mean.
        - To compare players, or the same player in different seasons, use ComparePlayers.
          Take the winner of each category from its "Winner" field and the totals from
          "CategoriesWon". Never decide a winner yourself.
        - Reply in the language of the user's last message. Keep answers short and clear,
          with per game numbers rounded to one decimal.
        """;

    private readonly IChatClient _chat;
    private readonly NbaChatTools _tools;
    private readonly ILogger<ChatService> _logger;

    public ChatService(IChatClient chat, NbaChatTools tools, ILogger<ChatService> logger)
    {
        _chat = chat;
        _tools = tools;
        _logger = logger;
    }

    public async Task<ChatReply> AskAsync(IReadOnlyList<ChatTurn> messages, CancellationToken ct = default)
    {
        if (messages.Count == 0 || messages[^1].Role != "user")
        {
            throw new ArgumentException("The last message must come from the user.", nameof(messages));
        }

        if (messages.Any(m => string.IsNullOrWhiteSpace(m.Text) || m.Text.Length > MaxMessageLength))
        {
            throw new ArgumentException(
                $"Every message must have between 1 and {MaxMessageLength} characters.", nameof(messages));
        }

        var history = new List<ChatMessage> { new(ChatRole.System, SystemPrompt) };
        history.AddRange(messages.Select(m => new ChatMessage(
            m.Role == "assistant" ? ChatRole.Assistant : ChatRole.User, m.Text)));

        // The model reads the names, descriptions and parameters of these methods and decides what to call.
        var options = new ChatOptions
        {
            Tools =
            [
                AIFunctionFactory.Create(_tools.FindPlayers),
                AIFunctionFactory.Create(_tools.GetPlayerSeason),
                AIFunctionFactory.Create(_tools.ComparePlayers),
                AIFunctionFactory.Create(_tools.GetLeaders),
                AIFunctionFactory.Create(_tools.GetStandings)
            ]
        };

        var response = await _chat.GetResponseAsync(history, options, ct);

        _logger.LogInformation("Chat answered in {Count} messages (tool calls included).", response.Messages.Count);

        return new ChatReply(RemoveThinking(response.Text));
    }

    // Some local models (qwen3) write their reasoning inside <think> tags before the answer.
    private static string RemoveThinking(string text) => ThinkBlock().Replace(text, string.Empty).Trim();

    [GeneratedRegex(@"<think>[\s\S]*?</think>")]
    private static partial Regex ThinkBlock();
}