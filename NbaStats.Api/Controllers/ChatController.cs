using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;

namespace NbaStats.Api.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chat;

    public ChatController(IChatService chat)
    {
        _chat = chat;
    }

    [HttpPost]
    public async Task<ActionResult<ChatReply>> Ask([FromBody] ChatRequest request, CancellationToken ct)
    {
        var reply = await _chat.AskAsync(request.Messages, ct);
        return Ok(reply);
    }
}