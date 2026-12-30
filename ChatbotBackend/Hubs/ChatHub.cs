using Microsoft.AspNetCore.SignalR;
using ChatbotBackend.Services;
using Markdig;

namespace ChatbotBackend.Hubs;

public class ChatHub : Hub
{
    private readonly IChatSendService _chatSendService;
    private readonly IChatRecieveService _chatRecieveService;
    private readonly IChatSignalService _chatSignalService;
    private readonly ChatSessionStateStore _store;
    private readonly ILogger<ChatHub> _logger;

    private string appCode = string.Empty;

    public ChatHub(
        IChatSendService chatSendService,
        IChatRecieveService chatRecieveService,
        IChatSignalService chatSignalService,
        ChatSessionStateStore store,
        ILogger<ChatHub> logger)
    {
        _chatSendService = chatSendService;
        _chatRecieveService = chatRecieveService;
        _chatSignalService = chatSignalService;
        _store = store;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public async Task Send(string message)
    {
        _chatSendService.Bind(Context.ConnectionId);
        _chatRecieveService.Bind(Context.ConnectionId);
        _chatSignalService.Bind(Context.ConnectionId);

        try
        {
            _chatSendService.SetMessage(message);

            if (_chatSendService.AtStart)
            {
                _chatSendService.AtStart = false;
                _chatSendService.SendAsync(_chatSendService.AppCode, CancellationToken.None);
            }

            _chatSendService.Resume();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ChatHub.Send failed.");
            await Clients.Caller.SendAsync(nameof(Receive), $"Server error: {ex.Message}", CancellationToken.None);
        }
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        _store.Remove(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }

    public async Task Receive(string message)
    {
        await Clients.Caller.SendAsync(nameof(Receive), message, CancellationToken.None);
    }

    public async Task Signal(string message)
    {
        await Clients.Caller.SendAsync(nameof(Signal), message, CancellationToken.None);
    }

    public async Task Setup(string siteCode)
    {
        appCode = siteCode;

        var item = _store.GetOrCreate(Context.ConnectionId);
        item.AppCode = siteCode;

        _chatSendService.Init(siteCode, Context.ConnectionId);
    }
}
