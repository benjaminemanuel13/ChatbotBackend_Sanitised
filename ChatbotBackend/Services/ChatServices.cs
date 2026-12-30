using ChatbotBackend.Data;
using ChatbotBackend.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Primitives;
using System.Collections.Concurrent;
using System.Reflection;

namespace ChatbotBackend.Services;

public sealed class ChatSessionState
{
    public bool AtStart { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public ManualResetEventSlim PauseEvent { get; } = new ManualResetEventSlim(true);

    public string AppCode { get; set; } = string.Empty;
}

public sealed class ChatSessionStateStore
{
    private readonly ConcurrentDictionary<string, ChatSessionState> _states = new();

    public ChatSessionState GetOrCreate(string connectionId) =>
        _states.GetOrAdd(connectionId, _ => new ChatSessionState());

    public void Remove(string connectionId) =>
        _states.TryRemove(connectionId, out _);
}

public interface IChatSendService
{
    bool AtStart { get; set; }

    void Bind(string connectionId);
    string GetInput();
    void Resume();
    void SetMessage(string message);
    string Send();
    void Init(string code, string ConnectionId);

    Task<string> SendAsync(string siteCode, CancellationToken cancellationToken = default);

    string AppCode { get; set; }
}

public interface IChatRecieveService
{
    void Bind(string connectionId);
    void Recieve(string message);
    void Init(string message, string connectionId);
    Task<string> RecieveAsync(string message, CancellationToken cancellationToken = default);
}

public interface IChatSignalService
{
    void Bind(string connectionId);
    void Signal(string message);
    Task<string> SignalAsync(string message, CancellationToken cancellationToken = default);
}

public sealed class ChatSendService : IChatSendService
{
    private readonly AppDataService _db;
    private readonly IHubContext<ChatHub> _hub;
    private readonly ChatSessionStateStore _store;
    private ChatSessionState _state = new();

    private IChatClient _client;
    private IChatSendService _sendService;
    private IChatSignalService _signalService;
    private IChatRecieveService _recieveService;

    private Type? type;
    private object? instance;

    public string AppCode { 
        get => _state.AppCode; 
        set => _state.AppCode = value; 
    }

    public bool AtStart
    {
        get => _state.AtStart;
        set => _state.AtStart = value;
    }

    public ChatSendService(IHubContext<ChatHub> hubContext, AppDataService db, ChatSessionStateStore store, IChatClient client, IChatSignalService signalService, IChatRecieveService recieveService)
    {
        _hub = hubContext;
        _store = store;
        _db = db;

        _client = client;
        _signalService = signalService;
        _recieveService = recieveService;

        _db.Initialise();
    }

    public void Init(string code, string connectionId)
    {
        var record = _db.GetByAppGuid(code);

        var dll = record.DllName;
        var typeName = record.ClassName;

        string dllPath = Directory.GetCurrentDirectory() + @"\References\" + dll;

        Assembly assembly = Assembly.LoadFrom(dllPath);

        type = assembly.GetType(typeName);

        object[] parameters =
        {
            null,
            _client,
            _recieveService.Recieve,
            _signalService.Signal,
            this.GetInput
        };

        object instance = Activator.CreateInstance(
            type,
            parameters
         )!;

        PropertyInfo? initialMessageProperty = type.GetProperty("InitialMessage");
        var initialMessage = initialMessageProperty?.GetValue(instance) as string;

        if (!string.IsNullOrEmpty(initialMessage))
        {
            _recieveService.Init(initialMessage, connectionId);
        }
    }

    public void Bind(string connectionId)
    {
        _state = _store.GetOrCreate(connectionId);
    }

    public string GetInput()
    {
        _state.PauseEvent.Reset();
        _state.PauseEvent.Wait();
        return _state.Message;
    }

    public void Resume()
    {
        _state.PauseEvent.Set();
    }

    public void SetMessage(string message)
    {
        _state.Message = message;
    }

    public string Send()
    {
        return _state.Message;
    }

    public async Task<string> SendAsync(string siteGuid, CancellationToken cancellationToken = default)
    {
        var record = _db.GetByAppGuid(siteGuid);

        var dll = record.DllName;
        var typeName = record.ClassName;

        string dllPath = Directory.GetCurrentDirectory() + @"\References\" + dll;

        Assembly assembly = Assembly.LoadFrom(dllPath);

        var type = assembly.GetType(typeName);

        object[] parameters =
        {
            null,
            _client,
            _recieveService.Recieve,
            _signalService.Signal,
            this.GetInput
        };

        object instance = Activator.CreateInstance(
            type,
            parameters
         )!;

        MethodInfo? method = type.GetMethod("ExecuteAsync");

        var task = (Task<string>)method!.Invoke(
            instance,
            new object[] { Send() }
        );

        return String.Empty;
    }
}

public sealed class ChatRecieveService : IChatRecieveService
{
    private readonly IHubContext<ChatHub> _hubContext;
    private string _connectionId = string.Empty;

    public ChatRecieveService(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public void Bind(string connectionId)
    {
        _connectionId = connectionId;
    }

    public void Init(string message, string connectionId)
    {
        _hubContext.Clients.Client(connectionId)
                .SendAsync("Recieve", message)
                .GetAwaiter().GetResult();
    }

    public void Recieve(string message)
    {
        if (!string.IsNullOrEmpty(_connectionId))
        {
            _hubContext.Clients.Client(_connectionId)
                .SendAsync("Recieve", message)
                .GetAwaiter().GetResult();
        }
    }

    public Task<string> RecieveAsync(string message, CancellationToken cancellationToken = default)
    {
        Recieve(message);
        return Task.FromResult(message);
    }
}

public sealed class ChatSignalService : IChatSignalService
{
    private readonly IHubContext<ChatHub> _hubContext;
    private string _connectionId = string.Empty;

    public ChatSignalService(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public void Bind(string connectionId)
    {
        _connectionId = connectionId;
    }

    public void Signal(string message)
    {
        if (!string.IsNullOrEmpty(_connectionId))
        {
            _hubContext.Clients.Client(_connectionId)
                .SendAsync("Signal", message)
                .GetAwaiter().GetResult();
        }
    }

    public Task<string> SignalAsync(string message, CancellationToken cancellationToken = default)
    {
        Signal(message);
        return Task.FromResult(message);
    }
}
