using NbaStats.Application.Models;

namespace NbaStats.Application.Abstractions;

public interface IChatService
{
    Task<ChatReply> AskAsync(IReadOnlyList<ChatTurn> messages, CancellationToken ct = default);
}