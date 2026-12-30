using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using OpenAI;
using OpenAI.Assistants;
using System.ClientModel.Primitives;
using System.ClientModel;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Threading;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Reflection;
using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public class UserOutput { public string Message { get; set; } public string Response { get; set; } public string Query { get; set; } public string Payload { get; set; } }
public class ItemSelection { public int Id { get; set; } public string Name { get; set; } }
public class UserData { public Guid WorkflowId { get; set; } public bool Input { get; set; } public string Data { get; set; } = ""; }
public class SignalData { public string SignalType { get; set; } = ""; public string ValueType { get; set; } = ""; public string Value { get; set; } = ""; }
public class Marker { public string Type { get; set; } = ""; public string Message { get; set; } = ""; }

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genres { get; set; }
}

public class Workman
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Skills { get; set; }
}

public class House
{
    public int Id { get; set; }
    public List<Tenant> Tenants { get; set; } = new();
}

public class Tenant
{
    public int Id { get; set; }
    public int HouseId { get; set; }
    public House House { get; set; }
}

public class UserInput
{
    public string Status { get; set; }
    public string Query { get; set; }
}

public class UserOutputX
{
    public string Status { get; set; }
    public string Query { get; set; }
    public string Payload { get; set; }
}

public class LandlordModelDbContext : DbContext
{
    public LandlordModelDbContext(DbContextOptions<LandlordModelDbContext> options) : base(options) { }

    public DbSet<Book> Book { get; set; }
    public DbSet<Workman> Workman { get; set; }
    public DbSet<House> House { get; set; }
    public DbSet<Tenant> Tenant { get; set; }
}




public class AgentToolContainerAttribute : Attribute
{
    public AgentToolContainerAttribute(string name)
    {
        Name = name;
    }

    public string Name { get; set; }
}

public class AgentToolAttribute : Attribute
{
    public AgentToolAttribute(string name)
    {
        Name = name;
    }

    public string Name { get; set; }
}

public class Email_Agent
{
    private AgentSession? _session;

    public void Initialise(AgentSession session)
    {
        _session = session;
    }

    public async Task<string> Execute(string query)
    {
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");

        var _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
        IChatClient chat = _client.GetChatClient(deployment).AsIChatClient();

        var session = _session;
        var agent = await CreateAgent_Email_Agent_f94420aa(chat, session, query);
        var res = await agent.RunAsync(query, session);
        Console.WriteLine($"[AgentResponse] {res.Text}");

        return res.Text;
    }

    private async Task<AIAgent> CreateAgent_Email_Agent_f94420aa(IChatClient chat, AgentSession session, string? query = null)
    {
        AIAgent initAgent = chat.AsAIAgent();
        AIAgentBuilder builder = initAgent.AsBuilder();

        // Connected tools for agent 'Email Agent'
        var candidateMethods = new List<ToolMethodDescriptor>();
        var compiledToolAssemblies = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);

        var toolAssembly_Tool_7db13785 = CompileToolAssembly("Email Tool", "using System;\r\nusing System.ComponentModel;\r\nusing System.Threading.Tasks;\r\nusing System.Net.Mail;\r\n\r\n[AgentToolContainer(\u0022EmailTools\u0022)]\r\n[Description(\u0022This class handles email operations such as sending emails, validating email addresses, and managing email templates.\u0022)]\r\npublic class EmailHandler\r\n{\r\n    private string smtpServer;\r\n    private string emailUsername;\r\n    private string emailPassword;\r\n\r\n    public EmailHandler()\r\n    {\r\n        // Test\r\n        // Get required data from Environment Variables\r\n        smtpServer = Environment.GetEnvironmentVariable(\u0022SMTP_SERVER\u0022);\r\n        emailUsername = Environment.GetEnvironmentVariable(\u0022EMAIL_USERNAME\u0022);\r\n        emailPassword = Environment.GetEnvironmentVariable(\u0022EMAIL_PASSWORD\u0022);\r\n    }\r\n\r\n    [Description(\u0022Sends an email to the specified recipient with the given subject and body.\u0022)]\r\n    public void SendEmail(string recipient, string subject, string body)\r\n    {\r\n            Console.WriteLine(\u0022[ToolInvoked] SendEmail\u0022);\r\n        try\r\n        {\r\n            var message = new MailMessage();\r\n            message.From = new MailAddress(emailUsername);\r\n            message.To.Add(new MailAddress(recipient));\r\n            message.Subject = subject;\r\n            message.Body = body;\r\n\r\n            using (var client = new SmtpClient(smtpServer))\r\n            {\r\n                client.Credentials = new System.Net.NetworkCredential(emailUsername, emailPassword);\r\n                client.Port = 587; // or use 465 for SSL\r\n                client.EnableSsl = true; // Enable SSL if required\r\n                client.Send(message);\r\n            }\r\n        }\r\n        catch (Exception ex)\r\n        {\r\n            Console.WriteLine($\u0022Error sending email: {ex.Message}\u0022);\r\n        }\r\n    }\r\n\r\n    [Description(\u0022Validates if the provided email address is in a correct format.\u0022)]\r\n    public bool ValidateEmailAddress(string email)\r\n    {\r\n            Console.WriteLine(\u0022[ToolInvoked] ValidateEmailAddress\u0022);\r\n        try\r\n        {\r\n            var addr = new MailAddress(email);\r\n            return addr.Address == email;\r\n        }\r\n        catch\r\n        {\r\n            return false;\r\n        }\r\n    }\r\n\r\n    [Description(\u0022Creates an email template with the specified subject and body.\u0022)]\r\n    public string CreateEmailTemplate(string subject, string body)\r\n    {\r\n            Console.WriteLine(\u0022[ToolInvoked] CreateEmailTemplate\u0022);\r\n        return $\u0022Subject: {subject}\\nBody: {body}\u0022;\r\n    }\r\n}\r\n");
        compiledToolAssemblies["7db13785626f4f529ffe981d3a089b49"] = toolAssembly_Tool_7db13785;
        candidateMethods.AddRange(DescribeToolMethods(toolAssembly_Tool_7db13785, "Email Tool", "7db13785626f4f529ffe981d3a089b49", "Tool"));


        var effectiveMethods = candidateMethods.ToList();
        if (!string.IsNullOrWhiteSpace(query) && candidateMethods.Count > 0)
        {
            Console.WriteLine($"[ToolSelection] Candidate keys: {string.Join(", ", candidateMethods.Select(c => c.ToolNodeId + "|" + c.MethodName))}");
            var toolSelectionPrompt = BuildToolSelectionPrompt(query, candidateMethods);
            var toolSelectionResponse = await chat.GetResponseAsync(toolSelectionPrompt);
            var rawToolSelection = toolSelectionResponse.Text ?? string.Empty;
            Console.WriteLine($"[ToolSelection] AI raw response: {rawToolSelection}");
            var trimmedToolSelection = rawToolSelection.Trim().Replace("```json", "").Replace("```", "").Trim();
            Console.WriteLine($"[ToolSelection] Trimmed response: {trimmedToolSelection}");
            try
            {
                var selectedKeys = JsonSerializer.Deserialize<List<string>>(trimmedToolSelection) ?? new List<string>();
                Console.WriteLine($"[ToolSelection] Parsed keys: {string.Join(", ", selectedKeys)}");
                if (selectedKeys.Count > 0)
                {
                    var keySet = new HashSet<string>(selectedKeys, StringComparer.OrdinalIgnoreCase);
                    var filtered = candidateMethods
                        .Where(c => keySet.Contains(c.ToolNodeId + "|" + c.MethodName))
                        .ToList();
                    Console.WriteLine($"[ToolSelection] Filtered to {filtered.Count} method(s): {string.Join(", ", filtered.Select(c => c.DisplayName))}");
                    if (filtered.Count > 0)
                        effectiveMethods = filtered;
                    else
                        Console.WriteLine("[ToolSelection] WARNING: No candidates matched the returned keys — falling back to all candidates.");
                }
                else
                    Console.WriteLine("[ToolSelection] AI returned empty key list - falling back to all candidates.");
            }
            catch (Exception ex) { Console.WriteLine($"[ToolSelection] Parse error: {ex.Message} - falling back to all candidates."); }
        }

        var toolBindings = CreateToolBindings(effectiveMethods, compiledToolAssemblies);
        List<AITool> tools = new List<AITool>();
        var selectedAgentFunctionIds = effectiveMethods
            .Where(m => m.SourceKind == "Agent Function")
            .Select(m => m.ToolNodeId)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var selectedMethod in effectiveMethods.Where(m => m.SourceKind == "Local Tool"))
        {
            if (!toolBindings.TryGetValue(selectedMethod.ToolNodeId, out var toolBinding))
                continue;

            var toolType = toolBinding.ToolType;
            var method = toolType.GetMethod(selectedMethod.MethodName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                ?? toolType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                    .FirstOrDefault(m => string.Equals(m.Name, selectedMethod.MethodName, StringComparison.OrdinalIgnoreCase));
            if (method == null)
                continue;

            var target = method.IsStatic ? null : toolBinding.Instance;
            if (!method.IsStatic && target == null)
                continue;
            var runtimeToolName = BuildRuntimeToolName(selectedMethod);
            var aiFunc = AIFunctionFactory.Create(method, target: target, name: runtimeToolName);
            Console.WriteLine($"[ToolReg] AIFunction registered - Name: {aiFunc.Name}, Description: '{aiFunc.Description}'");
            tools.Add(aiFunc);
        }

        var agentInstructions = "";
        builder.Use(into => ConfigureAgentMiddleware(into, tools, agentInstructions));

        return builder.Build();
    }

    private static AIAgent ConfigureAgentMiddleware(AIAgent into, List<AITool> tools, string? instructions = null)
    {
        Console.WriteLine($"Middleware received agent type: {into.GetType().FullName}");

        if (into is ChatClientAgent chatClientAgent)
        {
            var options = new ChatClientAgentOptions
            {
                ChatOptions = new ChatOptions
                {
                    Tools = tools,
                    AllowMultipleToolCalls = true,
                    ToolMode = tools.Count > 0 ? ChatToolMode.RequireAny : null,
                    Instructions = !string.IsNullOrWhiteSpace(instructions) ? instructions : null
                }
            };

            Console.WriteLine($"Rebuilding ChatClientAgent with tools: {string.Join(", ", tools.Select(t => t.Name))}");

            return chatClientAgent.ChatClient.AsAIAgent(options);
        }

        return into;
    }

    private static Assembly CompileToolAssembly(string toolName, string source)
    {
        var syntaxTree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(source);
        var referencePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var trustedPlatformAssemblies = (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string)?.Split(Path.PathSeparator) ?? Array.Empty<string>();
        foreach (var path in trustedPlatformAssemblies)
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                referencePaths.Add(path);
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location)))
        {
            referencePaths.Add(assembly.Location);
        }

        void AddReferenceFor(Type type)
        {
            var location = type.Assembly.Location;
            if (!string.IsNullOrWhiteSpace(location))
                referencePaths.Add(location);
        }

        AddReferenceFor(typeof(object));
        AddReferenceFor(typeof(Enumerable));
        AddReferenceFor(typeof(Task));
        AddReferenceFor(typeof(DescriptionAttribute));
        AddReferenceFor(typeof(AgentToolAttribute));

        var references = referencePaths
            .Select(path => Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(path))
            .Cast<Microsoft.CodeAnalysis.MetadataReference>()
            .ToList();

        var compilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(
            $"{toolName}_InMemory",
            new[] { syntaxTree },
            references,
            new Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions(Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary));

        using var ms = new MemoryStream();
        var emitResult = compilation.Emit(ms);
        if (!emitResult.Success)
        {
            var errors = string.Join(Environment.NewLine, emitResult.Diagnostics.Select(d => d.ToString()));
            throw new InvalidOperationException($"Failed to compile tool '{toolName}' in memory:{Environment.NewLine}{errors}");
        }

        ms.Position = 0;
        return Assembly.Load(ms.ToArray());
    }

    private static Dictionary<string, ToolRuntimeBinding> CreateToolBindings(IEnumerable<ToolMethodDescriptor> selectedMethods, Dictionary<string, Assembly> compiledToolAssemblies)
    {
        var toolBindings = new Dictionary<string, ToolRuntimeBinding>(StringComparer.OrdinalIgnoreCase);
        foreach (var selectedMethod in selectedMethods.Where(m => m.SourceKind == "Local Tool"))
        {
            if (toolBindings.ContainsKey(selectedMethod.ToolNodeId))
                continue;

            if (!compiledToolAssemblies.TryGetValue(selectedMethod.ToolNodeId, out var assembly))
                continue;

            var toolType = assembly.GetType(selectedMethod.TypeName) 
                ?? assembly.GetTypes().FirstOrDefault(t => t.Name == selectedMethod.TypeName || t.FullName == selectedMethod.TypeName)
                ?? assembly.GetTypes().FirstOrDefault(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                    .Any(m => string.Equals(m.Name, selectedMethod.MethodName, StringComparison.OrdinalIgnoreCase)));
            if (toolType == null)
                continue;

            object? instance = null;
            var hasInstanceMethods = toolType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Any(m => !m.IsSpecialName);

            if (hasInstanceMethods)
            {
                try
                {
                    instance = Activator.CreateInstance(toolType, nonPublic: true);
                }
                catch
                {
                    var parameterlessCtor = toolType.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                        .FirstOrDefault(c => c.GetParameters().Length == 0);
                    if (parameterlessCtor != null)
                        instance = parameterlessCtor.Invoke(null);
                }

                if (instance == null)
                    continue;
            }

            toolBindings[selectedMethod.ToolNodeId] = new ToolRuntimeBinding
            {
                ToolType = toolType,
                Instance = instance
            };
        }

        return toolBindings;
    }

    private static List<ToolMethodDescriptor> DescribeToolMethods(Assembly assembly, string toolName, string toolNodeId, string toolNodeName)
    {
        var methods = new List<ToolMethodDescriptor>();
        foreach (var type in assembly.GetTypes())
        {
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (method.IsSpecialName) continue;

                var description = method.GetCustomAttributes(typeof(DescriptionAttribute), true)
                    .OfType<DescriptionAttribute>()
                    .FirstOrDefault()?.Description ?? string.Empty;

                var agentToolAttribute = method.GetCustomAttributes(true)
                    .FirstOrDefault(a => a.GetType().Name == "AgentToolAttribute");
                var displayName = agentToolAttribute?.GetType().GetProperty("Name")?.GetValue(agentToolAttribute)?.ToString() ?? method.Name;

                methods.Add(new ToolMethodDescriptor
                {
                    ToolNodeId = toolNodeId,
                    ToolNodeName = toolNodeName,
                    ToolName = toolName,
                    TypeName = type.FullName ?? type.Name,
                    MethodName = method.Name,
                    DisplayName = displayName,
                    Description = description,
                    SourceKind = "Local Tool"
                });
            }
        }
        return methods;
    }

    private static string BuildToolSelectionPrompt(string query, List<ToolMethodDescriptor> candidateMethods)
    {
        var candidateSummary = candidateMethods
            .Select(c => new
            {
                Key = c.ToolNodeId + "|" + c.MethodName,
                c.DisplayName,
                c.Description
            });
        var payload = JsonSerializer.Serialize(candidateSummary, new JsonSerializerOptions { WriteIndented = true });
        return $"""
You are a tool selector. Your ONLY job is to return a JSON array of Key strings.

Each candidate below has a Key, DisplayName, and Description.
Select ONLY the specific methods whose Description best matches the user query.
Be precise — do not include unrelated methods.

Rules:
- Return ONLY a raw JSON array of Key strings. No explanation, no markdown, no extra text.
- The Key values in your response MUST be copied exactly as they appear in the candidate list below.
- Do NOT return ToolNodeId alone. You MUST return the full Key which includes both the id and method name separated by |
- Example format: ["abc123def456|Add", "abc123def456|Subtract"]
- If no methods match, return: []

User Query: {query}

Candidate Methods (copy Key values exactly):
{payload}
""";
    }

    private static List<ToolMethodDescriptor> NormalizeSelectedMethods(IEnumerable<ToolMethodDescriptor> selectedMethods, List<ToolMethodDescriptor> candidateMethods)
    {
        var normalized = new List<ToolMethodDescriptor>();
        foreach (var selected in selectedMethods)
        {
            var isAgentFunction = string.Equals(selected.SourceKind, "Agent Function", StringComparison.OrdinalIgnoreCase);
            var match = candidateMethods.FirstOrDefault(c =>
                (!string.IsNullOrWhiteSpace(selected.ToolNodeId) && string.Equals(c.ToolNodeId, selected.ToolNodeId, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(selected.ToolNodeName) && string.Equals(c.ToolNodeName, selected.ToolNodeName, StringComparison.OrdinalIgnoreCase) && (isAgentFunction || string.Equals(c.MethodName, selected.MethodName, StringComparison.OrdinalIgnoreCase))) ||
                (!string.IsNullOrWhiteSpace(selected.ToolName) && string.Equals(c.ToolName, selected.ToolName, StringComparison.OrdinalIgnoreCase) && (isAgentFunction || string.Equals(c.MethodName, selected.MethodName, StringComparison.OrdinalIgnoreCase))) ||
                (!string.IsNullOrWhiteSpace(selected.DisplayName) && string.Equals(c.DisplayName, selected.DisplayName, StringComparison.OrdinalIgnoreCase) && (isAgentFunction || string.Equals(c.MethodName, selected.MethodName, StringComparison.OrdinalIgnoreCase))));

            if (match != null)
            {
                normalized.Add(new ToolMethodDescriptor
                {
                    ToolNodeId = string.IsNullOrWhiteSpace(selected.ToolNodeId) ? match.ToolNodeId : selected.ToolNodeId,
                    ToolNodeName = string.IsNullOrWhiteSpace(selected.ToolNodeName) ? match.ToolNodeName : selected.ToolNodeName,
                    ToolName = string.IsNullOrWhiteSpace(selected.ToolName) ? match.ToolName : selected.ToolName,
                    TypeName = string.IsNullOrWhiteSpace(selected.TypeName) ? match.TypeName : selected.TypeName,
                    MethodName = string.IsNullOrWhiteSpace(selected.MethodName) ? match.MethodName : selected.MethodName,
                    DisplayName = string.IsNullOrWhiteSpace(selected.DisplayName) ? match.DisplayName : selected.DisplayName,
                    Description = string.IsNullOrWhiteSpace(selected.Description) ? match.Description : selected.Description,
                    SourceKind = string.IsNullOrWhiteSpace(selected.SourceKind) ? match.SourceKind : selected.SourceKind,
                });
            }
        }

        if (normalized.Count == 0 && !selectedMethods.Any())
            return candidateMethods;

        return normalized;
    }

    private static string BuildRuntimeToolName(ToolMethodDescriptor method)
    {
        var baseName = !string.IsNullOrWhiteSpace(method.DisplayName)
            ? method.DisplayName
            : !string.IsNullOrWhiteSpace(method.ToolName)
                ? method.ToolName
                : method.MethodName;

        return SanitizeRuntimeToolName($"{baseName}_{method.MethodName}");
    }

    private static string SanitizeRuntimeToolName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "tool";

        var sanitized = new string(value
            .Select(c => char.IsLetterOrDigit(c) ? c : '_')
            .ToArray());

        if (string.IsNullOrWhiteSpace(sanitized))
            return "tool";

        if (!char.IsLetter(sanitized[0]) && sanitized[0] != '_')
            sanitized = $"tool_{sanitized}";

        return sanitized;
    }

    private sealed class ToolMethodDescriptor
    {
        public string ToolNodeId { get; set; } = string.Empty;
        public string ToolNodeName { get; set; } = string.Empty;
        public string ToolName { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
        public string MethodName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SourceKind { get; set; } = string.Empty;
    }

    private sealed class ToolRuntimeBinding
    {
        public Type ToolType { get; set; } = null!;
        public object? Instance { get; set; }
    }
}


public class ExecutorSwitch : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;
    public ExecutorSwitch(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output; _signal = signal; _input = input; _userData = userData; _allUserData = allUserData; _markers = markers; _workflowId = workflowId; _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput input, IWorkflowContext context, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(input);
    }
}

public class ExecutorCarpetCleaning : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorCarpetCleaning(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("For Carpet Cleaning:");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Carpet Cleaning:" });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Carpet Cleaning:" });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorOvenCleaning : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorOvenCleaning(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("For Oven Cleaning:");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Oven Cleaning:" });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Oven Cleaning:" });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorCategorise : Executor<UserOutput, UserOutput>
{
    private readonly IChatClient client;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorCategorise(IChatClient client, string id, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(id)
    {
        this.client = client;
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    protected override ProtocolBuilder ConfigureProtocol(ProtocolBuilder protocolBuilder)
    {
        return base.ConfigureProtocol(protocolBuilder);
    }

    [MessageHandler]
    public async override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {

        var promptTemplate = @"Categorize the following user input into exactly one of these categories using theCategory Details and return the Label:Category Details, Labelthe user wants Carpet Cleaning, 1the user wants oven cleaning, 2the user wants Upholstery cleaning, 3the user wants Hard Floor cleaning, 4the user wants Commercial Cleaning, 5Return the category label only and no other details.No json or anything.Input: \""###USERINPUT###\""";
        var prompt = promptTemplate.Replace("###USERINPUT###", message.Message ?? message.Query ?? string.Empty);

        var res = await client.GetResponseAsync(prompt, cancellationToken: cancellationToken);

        var response = new UserOutput()
        {
            Query = message.Query,
            Message = message.Message,
            Response = res.Text?.Trim(),
        };


        return response;
    }
}

public class ExecutorUpholsteryCleaning : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorUpholsteryCleaning(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("For Upholstery Cleaning:");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Upholstery Cleaning:" });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Upholstery Cleaning:" });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorHardFloorCleaning : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorHardFloorCleaning(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("For Hard Floor Cleaning:");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Hard Floor Cleaning:" });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Hard Floor Cleaning:" });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorCommercialCleaning : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorCommercialCleaning(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("For Commercial Cleaning:");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Commercial Cleaning:" });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "For Commercial Cleaning:" });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorTypeOfOven : Executor<UserOutput, UserOutput>
{
    private class _TreeNode_ExecutorTypeOfOven { public string Id {get;set;} = ""; public string Prompt {get;set;} = ""; public List<_TreeNode_ExecutorTypeOfOven> Children {get;set;} = new(); }
    private static readonly string _treeJson = "{\"Id\":\"7bbd8655-040e-47f8-aca7-1c6339e9410b\",\"Prompt\":\"Do you want any of the following cleaned?\",\"Children\":[{\"Id\":\"9dc5cc9b-266e-4981-98f9-53fd304e5185\",\"Prompt\":\"Single Oven\",\"Children\":[{\"Id\":\"f66aa33d-1376-4ea3-b2c8-85ae2aa0dd21\",\"Prompt\":\"Number of ovens\",\"Children\":[]}]},{\"Id\":\"49c6c043-28c2-4eef-bbcc-911cc2251472\",\"Prompt\":\"Double Oven\",\"Children\":[{\"Id\":\"8565bbb2-ae48-44d8-90b8-973d4467d388\",\"Prompt\":\"Number of ovens\",\"Children\":[]}]},{\"Id\":\"ce74fd79-8560-4d7d-bdbf-5b5cf1e565dd\",\"Prompt\":\"Range\",\"Children\":[{\"Id\":\"cc22087a-4bc1-44fd-a632-9d5c35b12f2f\",\"Prompt\":\"Number of ovens\",\"Children\":[]}]},{\"Id\":\"920963c4-5fe8-4939-b657-aab4b3b1c438\",\"Prompt\":\"Combi Microwave\",\"Children\":[{\"Id\":\"796bf5b5-a083-4048-bb8f-dabb1aee3d46\",\"Prompt\":\"Number of ovens\",\"Children\":[]}]},{\"Id\":\"1ef50050-9ec5-4879-9d9f-01ddcd90c841\",\"Prompt\":\"Standalone Microwave\",\"Children\":[{\"Id\":\"ab8a3084-addf-48db-8422-e5e8db7680e9\",\"Prompt\":\"Number of ovens\",\"Children\":[]}]}]}";
    private readonly AzureOpenAIClient _client;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorTypeOfOven(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        {
            var _signalData = new SignalData { SignalType = "Image", ValueType = "Raw", Value = "ovenCleaning.jpeg" };
            _signal(System.Text.Json.JsonSerializer.Serialize(_signalData));
        }


        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var root = System.Text.Json.JsonSerializer.Deserialize<_TreeNode_ExecutorTypeOfOven>(_treeJson, options)!;
        string lastResponse = "";

        // Track which first-level children have already been selected
        var usedFirstLevelIds = new System.Collections.Generic.HashSet<string>();

        // Outer loop: keep presenting the first-level options minus already-chosen ones
        while (true)
        {
            var availableFirstLevel = (root.Children ?? new System.Collections.Generic.List<_TreeNode_ExecutorTypeOfOven>())
                .Where(c => !usedFirstLevelIds.Contains(c.Id))
                .ToList();

            // Nothing left to choose from — move on
            if (availableFirstLevel.Count == 0)
                break;

            // Show the root prompt then the remaining first-level options
            var firstChoices = new System.Text.StringBuilder();
            firstChoices.AppendLine(root.Prompt);
            for (int i = 0; i < availableFirstLevel.Count; i++)
                firstChoices.AppendLine($"{i + 1}. {availableFirstLevel[i].Prompt}");
            var cancelOption = availableFirstLevel.Count + 1;
            firstChoices.AppendLine($"{cancelOption}. None/Cancel");
            { var _om = firstChoices.ToString(); _output(_om); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _om }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _om }); }
            _output("");

            // Ask until a valid first-level choice (or cancel) is made
            _TreeNode_ExecutorTypeOfOven? firstLevelChoice = null;
            while (firstLevelChoice == null)
            {
                var userInput = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = userInput }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = userInput });
                lastResponse = userInput;

                if (int.TryParse(userInput.Trim(), out int directIdx))
                {
                    if (directIdx == cancelOption)
                        goto done;
                    if (directIdx >= 1 && directIdx <= availableFirstLevel.Count)
                    {
                        firstLevelChoice = availableFirstLevel[directIdx - 1];
                        continue;
                    }
                }

                // Use AI to match text to a first-level option
                var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
                var chatClient = _client.GetChatClient(deployment!);
                var childList = string.Join(", ", availableFirstLevel.Select((c, i) => $"{i + 1}: {c.Prompt}"));
                var aiPrompt = $"The user said: \"{userInput}\". Given these options: {childList}, {cancelOption}: None/Cancel. The user may be typing a value that answers the question described in one of the options (e.g. a number like 4 or 5 in response to a question asking for a number). Match their input to the most appropriate option. Reply with only the menu number of the best matching option, or {cancelOption} if nothing matches or they want to cancel.";
                var aiMessages = new System.Collections.Generic.List<OpenAI.Chat.ChatMessage>
                {
                    OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a routing assistant. Each option describes a question or topic, and may include accepted answer values in brackets (e.g. '(4 or 5)' or '(small, medium or large)'). The user's input may be a direct answer to one of those questions rather than a menu number. Identify which option their input best matches and reply with only that option's menu number."),
                    OpenAI.Chat.ChatMessage.CreateUserMessage(aiPrompt)
                };
                var aiResponse = await chatClient.CompleteChatAsync(aiMessages, cancellationToken: cancellationToken);
                var aiText = aiResponse.Value.Content[0].Text?.Trim() ?? "0";
                if (int.TryParse(aiText, out int aiIdx))
                {
                    if (aiIdx == cancelOption)
                        goto done;
                    if (aiIdx >= 1 && aiIdx <= availableFirstLevel.Count)
                    {
                        firstLevelChoice = availableFirstLevel[aiIdx - 1];
                        continue;
                    }
                }
                { var _em = "Sorry, that didn't match any option. Please try again."; _output(_em); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _em }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _em }); }
                _output("");
            }

            // Record which first-level category was selected
            { var _slm = firstLevelChoice.Prompt; _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _slm }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _slm }); }

            // Mark this first-level item as used
            usedFirstLevelIds.Add(firstLevelChoice.Id);

            // Drill down through the chosen branch
            lastResponse = await AskSubQuestions(firstLevelChoice, _client, _output, _input, _userData, _allUserData, _workflowId, lastResponse, cancellationToken);
        }
        done:

        return new UserOutput { Message = lastResponse, Response = lastResponse, Query = message.Query };
    }

    private static async System.Threading.Tasks.Task<string> AskSubQuestions(
        _TreeNode_ExecutorTypeOfOven node,
        AzureOpenAIClient client,
        Action<string> output,
        Func<string> input,
        List<UserData> userData,
        List<UserData> allUserData,
        Guid workflowId,
        string lastResponse,
        CancellationToken cancellationToken)
    {
        if (node.Children == null || node.Children.Count == 0)
            return lastResponse;

        foreach (var child in node.Children)
        {
            if (child.Children == null || child.Children.Count == 0)
            {
                { var _qm = child.Prompt; output(_qm); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _qm }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _qm }); }
                bool answered = false;
                while (!answered)
                {
                    var reply = input(); userData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply });
                    if (string.Equals(reply.Trim(), "cancel", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none/cancel", StringComparison.OrdinalIgnoreCase))
                        return lastResponse;
                    var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
                    var chatClient = client.GetChatClient(deployment!);
                    var validatePrompt = $"The question asked was: \"{child.Prompt}\". The user replied: \"{reply}\". Does this answer make sense for the question (including any values shown in brackets)? Reply YES or NO only.";
                    var validateMessages = new System.Collections.Generic.List<OpenAI.Chat.ChatMessage>
                    {
                        OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a validation assistant. Decide if the user's answer is a sensible response to the question. Reply YES or NO only."),
                        OpenAI.Chat.ChatMessage.CreateUserMessage(validatePrompt)
                    };
                    var validateResponse = await chatClient.CompleteChatAsync(validateMessages, cancellationToken: cancellationToken);
                    var validateText = validateResponse.Value.Content[0].Text?.Trim() ?? "NO";
                    if (validateText.StartsWith("YES", StringComparison.OrdinalIgnoreCase))
                    {
                        lastResponse = reply;
                        answered = true;
                    }
                    else
                    {
                        { var _rm = "That doesn't seem right. " + child.Prompt; output(_rm); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _rm }); }
                    }
                }
            }
            else
            {
                bool branchAnswered = false;
                while (!branchAnswered)
                {
                    { var _bm = child.Prompt; output(_bm); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _bm }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _bm }); }
                    var reply = input(); userData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply });
                    lastResponse = reply;
                    if (string.Equals(reply.Trim(), "cancel", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none/cancel", StringComparison.OrdinalIgnoreCase))
                        return lastResponse;
                    var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
                    var chatClient = client.GetChatClient(deployment!);
                    var childList = string.Join("; ", child.Children.Select(c => c.Prompt));
                    var aiPrompt = $"The question asked was: \"{child.Prompt}\". The valid answers are: {childList}. The user replied: \"{reply}\". Does this answer match one of the valid answers (including any values shown in brackets)? If yes reply with only the exact matching answer text. If no, reply INVALID.";
                    var aiMessages = new System.Collections.Generic.List<OpenAI.Chat.ChatMessage>
                    {
                        OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a validation assistant. Each valid answer may include accepted values in brackets. Match the user reply to the best answer and return its exact text, or INVALID."),
                        OpenAI.Chat.ChatMessage.CreateUserMessage(aiPrompt)
                    };
                    var aiResponse = await chatClient.CompleteChatAsync(aiMessages, cancellationToken: cancellationToken);
                    var aiText = aiResponse.Value.Content[0].Text?.Trim() ?? "INVALID";
                    if (!string.Equals(aiText, "INVALID", StringComparison.OrdinalIgnoreCase))
                    {
                        var matched = child.Children.FirstOrDefault(c =>
                            string.Equals(c.Prompt, aiText, StringComparison.OrdinalIgnoreCase) ||
                            c.Prompt.Contains(aiText, StringComparison.OrdinalIgnoreCase) ||
                            aiText.Contains(c.Prompt, StringComparison.OrdinalIgnoreCase));
                        if (matched != null)
                        {
                            branchAnswered = true;
                            userData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = matched.Prompt }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = matched.Prompt });
                            lastResponse = await AskSubQuestions(matched, client, output, input, userData, allUserData, workflowId, lastResponse, cancellationToken);
                        }
                        else
                        {
                            { var _im = "That doesn't seem right. " + child.Prompt; output(_im); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im }); }
                        }
                    }
                    else
                    {
                        { var _im2 = "That doesn't seem right. " + child.Prompt; output(_im2); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im2 }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im2 }); }
                    }
                }
            }
        }
        return lastResponse;
    }
}
public class ExecutorOvenExtras : Executor<UserOutput, UserOutput>
{
    private class _TreeNode_ExecutorOvenExtras { public string Id {get;set;} = ""; public string Prompt {get;set;} = ""; public List<_TreeNode_ExecutorOvenExtras> Children {get;set;} = new(); }
    private static readonly string _treeJson = "{\"Id\":\"1082a8c0-85e0-4813-9460-ab5be92073b9\",\"Prompt\":\"Do you also need any of the following cleaned?\",\"Children\":[{\"Id\":\"1c3859ac-f7dc-4ae9-97ae-80524183c4e0\",\"Prompt\":\"Hob\",\"Children\":[{\"Id\":\"8d6d7691-2dab-4908-82a7-287e8f73521d\",\"Prompt\":\"Is your Hub Gas, Ceramic or Electric?\",\"Children\":[{\"Id\":\"91a9be6c-aa23-45b0-a34d-54934c49c144\",\"Prompt\":\"Gas\",\"Children\":[{\"Id\":\"140ab859-550f-42e9-b4c0-62c80e0ac9a2\",\"Prompt\":\"Number of burners? (4, 5 or 6\\u002B)\",\"Children\":[]}]},{\"Id\":\"aebac278-0986-464a-8d81-b0d8f17bd5e3\",\"Prompt\":\"Ceramic\",\"Children\":[]},{\"Id\":\"7e76bacc-bb4d-4e0b-96a1-13d8334aa5d3\",\"Prompt\":\"Electric\",\"Children\":[]}]}]},{\"Id\":\"8840263a-a182-48d7-b03a-cdb8110756c5\",\"Prompt\":\"Extractor Fan\",\"Children\":[{\"Id\":\"27da41b8-2544-482b-b40d-7b814b08d2fb\",\"Prompt\":\"Size (small, medium or large)\",\"Children\":[]}]}]}";
    private readonly AzureOpenAIClient _client;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorOvenExtras(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {

        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var root = System.Text.Json.JsonSerializer.Deserialize<_TreeNode_ExecutorOvenExtras>(_treeJson, options)!;
        string lastResponse = "";

        // Track which first-level children have already been selected
        var usedFirstLevelIds = new System.Collections.Generic.HashSet<string>();

        // Outer loop: keep presenting the first-level options minus already-chosen ones
        while (true)
        {
            var availableFirstLevel = (root.Children ?? new System.Collections.Generic.List<_TreeNode_ExecutorOvenExtras>())
                .Where(c => !usedFirstLevelIds.Contains(c.Id))
                .ToList();

            // Nothing left to choose from — move on
            if (availableFirstLevel.Count == 0)
                break;

            // Show the root prompt then the remaining first-level options
            var firstChoices = new System.Text.StringBuilder();
            firstChoices.AppendLine(root.Prompt);
            for (int i = 0; i < availableFirstLevel.Count; i++)
                firstChoices.AppendLine($"{i + 1}. {availableFirstLevel[i].Prompt}");
            var cancelOption = availableFirstLevel.Count + 1;
            firstChoices.AppendLine($"{cancelOption}. None/Cancel");
            { var _om = firstChoices.ToString(); _output(_om); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _om }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _om }); }
            _output("");

            // Ask until a valid first-level choice (or cancel) is made
            _TreeNode_ExecutorOvenExtras? firstLevelChoice = null;
            while (firstLevelChoice == null)
            {
                var userInput = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = userInput }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = userInput });
                lastResponse = userInput;

                if (int.TryParse(userInput.Trim(), out int directIdx))
                {
                    if (directIdx == cancelOption)
                        goto done;
                    if (directIdx >= 1 && directIdx <= availableFirstLevel.Count)
                    {
                        firstLevelChoice = availableFirstLevel[directIdx - 1];
                        continue;
                    }
                }

                // Use AI to match text to a first-level option
                var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
                var chatClient = _client.GetChatClient(deployment!);
                var childList = string.Join(", ", availableFirstLevel.Select((c, i) => $"{i + 1}: {c.Prompt}"));
                var aiPrompt = $"The user said: \"{userInput}\". Given these options: {childList}, {cancelOption}: None/Cancel. The user may be typing a value that answers the question described in one of the options (e.g. a number like 4 or 5 in response to a question asking for a number). Match their input to the most appropriate option. Reply with only the menu number of the best matching option, or {cancelOption} if nothing matches or they want to cancel.";
                var aiMessages = new System.Collections.Generic.List<OpenAI.Chat.ChatMessage>
                {
                    OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a routing assistant. Each option describes a question or topic, and may include accepted answer values in brackets (e.g. '(4 or 5)' or '(small, medium or large)'). The user's input may be a direct answer to one of those questions rather than a menu number. Identify which option their input best matches and reply with only that option's menu number."),
                    OpenAI.Chat.ChatMessage.CreateUserMessage(aiPrompt)
                };
                var aiResponse = await chatClient.CompleteChatAsync(aiMessages, cancellationToken: cancellationToken);
                var aiText = aiResponse.Value.Content[0].Text?.Trim() ?? "0";
                if (int.TryParse(aiText, out int aiIdx))
                {
                    if (aiIdx == cancelOption)
                        goto done;
                    if (aiIdx >= 1 && aiIdx <= availableFirstLevel.Count)
                    {
                        firstLevelChoice = availableFirstLevel[aiIdx - 1];
                        continue;
                    }
                }
                { var _em = "Sorry, that didn't match any option. Please try again."; _output(_em); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _em }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _em }); }
                _output("");
            }

            // Record which first-level category was selected
            { var _slm = firstLevelChoice.Prompt; _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _slm }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _slm }); }

            // Mark this first-level item as used
            usedFirstLevelIds.Add(firstLevelChoice.Id);

            // Drill down through the chosen branch
            lastResponse = await AskSubQuestions(firstLevelChoice, _client, _output, _input, _userData, _allUserData, _workflowId, lastResponse, cancellationToken);
        }
        done:

        return new UserOutput { Message = lastResponse, Response = lastResponse, Query = message.Query };
    }

    private static async System.Threading.Tasks.Task<string> AskSubQuestions(
        _TreeNode_ExecutorOvenExtras node,
        AzureOpenAIClient client,
        Action<string> output,
        Func<string> input,
        List<UserData> userData,
        List<UserData> allUserData,
        Guid workflowId,
        string lastResponse,
        CancellationToken cancellationToken)
    {
        if (node.Children == null || node.Children.Count == 0)
            return lastResponse;

        foreach (var child in node.Children)
        {
            if (child.Children == null || child.Children.Count == 0)
            {
                { var _qm = child.Prompt; output(_qm); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _qm }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _qm }); }
                bool answered = false;
                while (!answered)
                {
                    var reply = input(); userData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply });
                    if (string.Equals(reply.Trim(), "cancel", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none/cancel", StringComparison.OrdinalIgnoreCase))
                        return lastResponse;
                    var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
                    var chatClient = client.GetChatClient(deployment!);
                    var validatePrompt = $"The question asked was: \"{child.Prompt}\". The user replied: \"{reply}\". Does this answer make sense for the question (including any values shown in brackets)? Reply YES or NO only.";
                    var validateMessages = new System.Collections.Generic.List<OpenAI.Chat.ChatMessage>
                    {
                        OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a validation assistant. Decide if the user's answer is a sensible response to the question. Reply YES or NO only."),
                        OpenAI.Chat.ChatMessage.CreateUserMessage(validatePrompt)
                    };
                    var validateResponse = await chatClient.CompleteChatAsync(validateMessages, cancellationToken: cancellationToken);
                    var validateText = validateResponse.Value.Content[0].Text?.Trim() ?? "NO";
                    if (validateText.StartsWith("YES", StringComparison.OrdinalIgnoreCase))
                    {
                        lastResponse = reply;
                        answered = true;
                    }
                    else
                    {
                        { var _rm = "That doesn't seem right. " + child.Prompt; output(_rm); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _rm }); }
                    }
                }
            }
            else
            {
                bool branchAnswered = false;
                while (!branchAnswered)
                {
                    { var _bm = child.Prompt; output(_bm); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _bm }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _bm }); }
                    var reply = input(); userData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = reply });
                    lastResponse = reply;
                    if (string.Equals(reply.Trim(), "cancel", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(reply.Trim(), "none/cancel", StringComparison.OrdinalIgnoreCase))
                        return lastResponse;
                    var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
                    var chatClient = client.GetChatClient(deployment!);
                    var childList = string.Join("; ", child.Children.Select(c => c.Prompt));
                    var aiPrompt = $"The question asked was: \"{child.Prompt}\". The valid answers are: {childList}. The user replied: \"{reply}\". Does this answer match one of the valid answers (including any values shown in brackets)? If yes reply with only the exact matching answer text. If no, reply INVALID.";
                    var aiMessages = new System.Collections.Generic.List<OpenAI.Chat.ChatMessage>
                    {
                        OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a validation assistant. Each valid answer may include accepted values in brackets. Match the user reply to the best answer and return its exact text, or INVALID."),
                        OpenAI.Chat.ChatMessage.CreateUserMessage(aiPrompt)
                    };
                    var aiResponse = await chatClient.CompleteChatAsync(aiMessages, cancellationToken: cancellationToken);
                    var aiText = aiResponse.Value.Content[0].Text?.Trim() ?? "INVALID";
                    if (!string.Equals(aiText, "INVALID", StringComparison.OrdinalIgnoreCase))
                    {
                        var matched = child.Children.FirstOrDefault(c =>
                            string.Equals(c.Prompt, aiText, StringComparison.OrdinalIgnoreCase) ||
                            c.Prompt.Contains(aiText, StringComparison.OrdinalIgnoreCase) ||
                            aiText.Contains(c.Prompt, StringComparison.OrdinalIgnoreCase));
                        if (matched != null)
                        {
                            branchAnswered = true;
                            userData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = matched.Prompt }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = true, Data = matched.Prompt });
                            lastResponse = await AskSubQuestions(matched, client, output, input, userData, allUserData, workflowId, lastResponse, cancellationToken);
                        }
                        else
                        {
                            { var _im = "That doesn't seem right. " + child.Prompt; output(_im); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im }); }
                        }
                    }
                    else
                    {
                        { var _im2 = "That doesn't seem right. " + child.Prompt; output(_im2); userData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im2 }); allUserData.Add(new UserData { WorkflowId = workflowId, Input = false, Data = _im2 }); }
                    }
                }
            }
        }
        return lastResponse;
    }
}
public class ExecutorInput : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorInput(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(message);
    }
}
public class ExecutorUserDetails : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly AzureOpenAIClient _client;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;
    private readonly int _workflowNumber;
    private readonly int _workflowTotal;

    public ExecutorUserDetails(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, int workflowNumber, int workflowTotal, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowNumber = workflowNumber;
        _workflowTotal = workflowTotal;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        if (_workflowNumber < _workflowTotal) return message;
            { var _od = "Please enter you details."; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
        var _lastAnswer = string.Empty;

        {
            var _q = "Full Name";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "1st Line Of Address";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Postcode";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Email Address";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Telephone Number";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        return new UserOutput { Message = _lastAnswer, Query = message?.Query };
    }
}

public class ExecutorFinalOutput : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorFinalOutput(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("Thank you for your enquiry, we will be in touch with your quote.");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "Thank you for your enquiry, we will be in touch with your quote." });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "Thank you for your enquiry, we will be in touch with your quote." });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorNumberRooms : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly string _question;
    private readonly AzureOpenAIClient _client;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorNumberRooms(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        _question = "Please tell me the number of rooms that needs cleaning.";
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    private async Task<bool> CheckSense(string question, string answer, CancellationToken cancellationToken)
    {
        var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
        var chatClient = _client.GetChatClient(deployment!);
        var prompt = $"Does the following answer make sense for the given question? Answer only YES or NO.\n\nQuestion: {question}\nAnswer: {answer}";
        var messages = new List<OpenAI.Chat.ChatMessage>
        {
            OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a validation assistant. Reply only with YES or NO."),
            OpenAI.Chat.ChatMessage.CreateUserMessage(prompt)
        };
        var response = await chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
        var verdict = response.Value.Content[0].Text?.Trim() ?? string.Empty;
        return verdict.StartsWith("YES", StringComparison.OrdinalIgnoreCase);
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        {
            var _signalData = new SignalData { SignalType = "Image", ValueType = "Raw", Value = "carpetUpholstery.jpeg" };
            _signal(System.Text.Json.JsonSerializer.Serialize(_signalData));
        }

        string answer = string.Empty;
        while (true)
        {
            { var _od = _question; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("\"\"");
            answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = answer });
            if (await CheckSense(_question, answer, cancellationToken))
                break;
            { var _od = "Sorry, your answer doesn't make sense. Please try again."; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("\"\"");
        }
        return new UserOutput { Message = answer, Query = message?.Query };
    }
}

public class ExecutorExtraJobDetails : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly AzureOpenAIClient _client;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorExtraJobDetails(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
            { var _od = "Please give me some more details"; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
        var _lastAnswer = string.Empty;

        {
            var _q = "Are there any Stains, Pet Accidents or Odours?";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Is it a general clean or deep clean?";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Have you tried to clean this yourself?";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "What is the timescale? (urgent, this week or flexible)";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        return new UserOutput { Message = _lastAnswer, Query = message?.Query };
    }
}

public class ExecutorExtraUpholsteryDetails : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly AzureOpenAIClient _client;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorExtraUpholsteryDetails(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        {
            var _signalData = new SignalData { SignalType = "Image", ValueType = "Raw", Value = "carpetUpholstery.jpeg" };
            _signal(System.Text.Json.JsonSerializer.Serialize(_signalData));
        }

            { var _od = "Please give me some extra details."; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
        var _lastAnswer = string.Empty;

        {
            var _q = "Which items need cleaning?";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Any stains, spills or pet odours?";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "The reason for the clean.";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Have you tried to clean it yourself?";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Timescale (urgent, this week or flexable)";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        return new UserOutput { Message = _lastAnswer, Query = message?.Query };
    }
}

public class ExecutorHardDetails : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly AzureOpenAIClient _client;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorHardDetails(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        {
            var _signalData = new SignalData { SignalType = "Image", ValueType = "Raw", Value = "hardFlooring.jpg" };
            _signal(System.Text.Json.JsonSerializer.Serialize(_signalData));
        }

            { var _od = "Please give me some more details."; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
        var _lastAnswer = string.Empty;

        {
            var _q = "Type of flooring (tile, stone, wood, LVT etc)";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Approximate area size";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Reason for the clean (general, grout, sealing, stains etc)";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Ideal timescale (urgent, this week, flexable)";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        return new UserOutput { Message = _lastAnswer, Query = message?.Query };
    }
}

public class ExecutorCommercialDetails : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly AzureOpenAIClient _client;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorCommercialDetails(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
            { var _od = "Please give me some more details."; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
        var _lastAnswer = string.Empty;

        {
            var _q = "Business Postcode";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Type of premises";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Approximate Size";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Services required";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Cleaning frequency required";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Preferred cleaning times";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        {
            var _q = "Ideal timescale (urgent, this week, flexible)";
            string _answer = string.Empty;
            while (true)
            {
            { var _od = _q; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("");
            _answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = _answer });
                _lastAnswer = _answer;
                break;
            }
        }

        return new UserOutput { Message = _lastAnswer, Query = message?.Query };
    }
}

public class ExecutorHardSubQuote : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorHardSubQuote(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(message);
    }
}
public class ExecutorCommercialSubQuote : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorCommercialSubQuote(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(message);
    }
}
public class ExecutorUpholsterySubQuote : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorUpholsterySubQuote(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(message);
    }
}
public class ExecutorDoQuoteDecision : Executor<UserOutput, UserOutput>
{
    private readonly AzureOpenAIClient _client;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;
    private const string _question = "Do you wish to continue (accept this quote)?";

    public ExecutorDoQuoteDecision(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
        var chatClient = _client.GetChatClient(deployment!);

        var userInput = message.Message ?? message.Query ?? string.Empty;
        var prompt = $"Given the following question: \"{_question}\"\n\nEvaluate whether the following input answers YES (true) or NO (false) to that question.\n\nInput: \"{userInput}\"\n\nReply with only the single word: true or false.";

        var chatMessages = new List<OpenAI.Chat.ChatMessage>
        {
            OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a decision assistant. Evaluate whether the user input answers the question with yes or no. Reply only with the single word: true or false."),
            OpenAI.Chat.ChatMessage.CreateUserMessage(prompt)
        };

        var completion = await chatClient.CompleteChatAsync(chatMessages, cancellationToken: cancellationToken);
        var verdict = completion.Value.Content[0].Text?.Trim().ToLowerInvariant() ?? "false";
        var result = verdict.StartsWith("true") ? "true" : "false";

        return new UserOutput { Message = message.Message, Query = message.Query, Response = result };
    }
}

public class ExecutorNoContinueOutput : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorNoContinueOutput(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("Thank you for your enquiry");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "Thank you for your enquiry" });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "Thank you for your enquiry" });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorAskQuote : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly string _question;
    private readonly AzureOpenAIClient _client;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;
    private readonly int _workflowNumber;
    private readonly int _workflowTotal;

    public ExecutorAskQuote(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, int workflowNumber, int workflowTotal, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowNumber = workflowNumber;
        _workflowTotal = workflowTotal;
        _workflowData = workflowData;
        _question = "Do you wish to continue with a Quote?";
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        _client = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
    }

    private async Task<bool> CheckSense(string question, string answer, CancellationToken cancellationToken)
    {
        var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
        var chatClient = _client.GetChatClient(deployment!);
        var prompt = $"Does the following answer make sense for the given question? Answer only YES or NO.\n\nQuestion: {question}\nAnswer: {answer}";
        var messages = new List<OpenAI.Chat.ChatMessage>
        {
            OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a validation assistant. Reply only with YES or NO."),
            OpenAI.Chat.ChatMessage.CreateUserMessage(prompt)
        };
        var response = await chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
        var verdict = response.Value.Content[0].Text?.Trim() ?? string.Empty;
        return verdict.StartsWith("YES", StringComparison.OrdinalIgnoreCase);
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        if (_workflowNumber < _workflowTotal) return message;
        string answer = string.Empty;
        while (true)
        {
            { var _od = _question; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("\"\"");
            answer = _input(); _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = answer }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = answer });
            if (await CheckSense(_question, answer, cancellationToken))
                break;
            { var _od = "Sorry, your answer doesn't make sense. Please try again."; _output(_od); _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = _od }); }
            _output("\"\"");
        }
        return new UserOutput { Message = answer, Query = message?.Query };
    }
}

public class Executor_CreateEmail : Executor<UserOutput, UserOutput>
{
    private readonly IChatClient _client;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    private static readonly (string Key, string Prompt, string InjectionType)[] _extractions = new[]
    {
        ("emailBody", "I want you to generate an email that summarises and makes more readable  from the context supplied:", "Prompt"),
        ("emailSubject", "TESTING", "Direct"),
        ("emailAddress", "info@alphacleaningservices.co.uk", "Direct"),
    };

    public Executor_CreateEmail(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
        var azureClient = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
        _client = azureClient.GetChatClient(deployment).AsIChatClient();
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var context_data = string.Join("\n", _allUserData.Select(u => u.Data));

        foreach (var extraction in _extractions)
        {
            if (extraction.InjectionType == "Direct")
            {
                _workflowData[extraction.Key] = extraction.Prompt;
            }
            else
            {
                var prompt = $"{extraction.Prompt}\n\nContext:\n{context_data}";
                var result = await _client.GetResponseAsync(prompt, cancellationToken: cancellationToken);
                var value = result.Text?.Trim() ?? string.Empty;
                _workflowData[extraction.Key] = value;
            }
        }

        return message;
    }
}

public class Email_Agent_AgentExecutor : Executor<UserOutput, UserOutput>
{
    private readonly IChatClient _client;
    private readonly AgentSession? _session;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;
    private const string _prompt = "I want you to send an email to \"###EMAILADDRESS###\" using the subject ###SUBJECT### and email body as \"###EMAILBODY###\"";
    private const string _exitCriteria = "";
    private const string _initialMessage = "";

    public Email_Agent_AgentExecutor(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
        var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
        var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
        var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
        var azureClient = new AzureOpenAIClient(new Uri(endpoint!), new AzureKeyCredential(apiKey!));
        _client = azureClient.GetChatClient(deployment).AsIChatClient();
        var initAgent = _client.AsAIAgent();
        _session = initAgent.CreateSessionAsync().Result;
    }

    [MessageHandler]
    public override async ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var agentInstance = new Email_Agent();
        agentInstance.Initialise(_session);

        if (!string.IsNullOrWhiteSpace(_initialMessage))
        {
            _output(_initialMessage);
            _output("");
        }

        var resolvedPrompt = _prompt;
        if (resolvedPrompt.Contains("###EMAILADDRESS###") && _workflowData.TryGetValue("emailAddress", out var _rep_emailaddress))
            resolvedPrompt = resolvedPrompt.Replace("###EMAILADDRESS###", _rep_emailaddress);
        if (resolvedPrompt.Contains("###SUBJECT###") && _workflowData.TryGetValue("emailSubject", out var _rep_emailsubject))
            resolvedPrompt = resolvedPrompt.Replace("###SUBJECT###", _rep_emailsubject);
        if (resolvedPrompt.Contains("###EMAILBODY###") && _workflowData.TryGetValue("emailBody", out var _rep_emailbody))
            resolvedPrompt = resolvedPrompt.Replace("###EMAILBODY###", _rep_emailbody);

        var agentResponse = await agentInstance.Execute(resolvedPrompt);
        var lastResponse = agentResponse ?? string.Empty;
        _output(lastResponse);
        _output("");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = lastResponse }); _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = lastResponse });

        return new UserOutput { Message = lastResponse, Response = lastResponse, Query = message.Query };
    }
}

public class ExecutorPhotosUpload : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorPhotosUpload(string name, Action<string> output, Action<string> signal, Func<string> input, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _input = input;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        {
            var _signalData = new SignalData { SignalType = "File Upload" };
            _signal(System.Text.Json.JsonSerializer.Serialize(_signalData));
        }

        _output("Please upload your files and tell me when you are done");
        _output("");
        var userResponse = _input();
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = userResponse });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = true, Data = userResponse });
        return ValueTask.FromResult(message);
    }
}
public class Cleaning
{
    private readonly LandlordModelDbContext _data;
    private readonly IChatClient _client;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;

    public Cleaning(LandlordModelDbContext data, IChatClient client, Action<string> output, Action<string> signal, Func<string> input)
    {
        _data = data;
        _client = client;
        _output = output;
        _signal = signal;
        _input = input;
    }

    public async Task<string> ExecuteAsync(string input)
    {
        var items = await SplitQueryIntoItemsAsync(input);
        var results = new List<string>();
        var _workflowNumber = 0;
        var workflowData = new Dictionary<string, string>();
        var allUserData = new List<UserData>();
        foreach (var item in items)
        {
            ++_workflowNumber;
            var result = await RunSingleAsync(item, _workflowNumber, items.Count, workflowData, allUserData);
            results.Add(result);
        }
        return string.Join("\n", results);
    }

    private async Task<List<string>> SplitQueryIntoItemsAsync(string query)
    {
        try
        {
            var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
            var apiKey   = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
            var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
            var splitClient = new AzureOpenAIClient(new Uri(endpoint!), new Azure.AzureKeyCredential(apiKey!));
            var chatClient  = splitClient.GetChatClient(deployment!);
            var splitMessages = new List<OpenAI.Chat.ChatMessage>
            {
                OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a query splitter. The user will provide a query that may contain multiple distinct service or product items joined by words like 'and', 'plus', 'also', ',', etc. Your job is to split the query into individual items. Reply with one item per line, with no numbering, bullet points, or extra text. If the query contains only one item, reply with just that item."),
                OpenAI.Chat.ChatMessage.CreateUserMessage(query)
            };
            var splitResponse = await chatClient.CompleteChatAsync(splitMessages);
            var splitText = splitResponse.Value.Content[0].Text?.Trim() ?? query;
            var lines = splitText.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            return lines.Count > 0 ? lines : new List<string> { query };
        }
        catch
        {
            // If AI splitting fails, treat the whole query as one item
            return new List<string> { query };
        }
    }

    private async Task<string> RunSingleAsync(string input, int workflowNumber, int workflowTotal, Dictionary<string, string> workflowData, List<UserData> allUserData)
    {
        var userData = new List<UserData>();
        var markers = new List<Marker>();
        // allUserData is shared across all RunSingleAsync calls
        var workflowId = Guid.Parse("e3efc384-12bb-4491-b1ba-dc1f3327aa1d");

        var exec_switch = new ExecutorSwitch("exec_switch", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_carpetcleaning = new ExecutorCarpetCleaning("exec_carpetcleaning", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_ovencleaning = new ExecutorOvenCleaning("exec_ovencleaning", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_categorise = new ExecutorCategorise(_client, "exec_categorise", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_upholsterycleaning = new ExecutorUpholsteryCleaning("exec_upholsterycleaning", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_hardfloorcleaning = new ExecutorHardFloorCleaning("exec_hardfloorcleaning", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_commercialcleaning = new ExecutorCommercialCleaning("exec_commercialcleaning", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_typeofoven = new ExecutorTypeOfOven("exec_typeofoven", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_ovenextras = new ExecutorOvenExtras("exec_ovenextras", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_input = new ExecutorInput("exec_input", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_userdetails = new ExecutorUserDetails("exec_userdetails", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowNumber, workflowTotal, workflowData);
        var exec_finaloutput = new ExecutorFinalOutput("exec_finaloutput", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_numberrooms = new ExecutorNumberRooms("exec_numberrooms", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_extrajobdetails = new ExecutorExtraJobDetails("exec_extrajobdetails", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_extraupholsterydetails = new ExecutorExtraUpholsteryDetails("exec_extraupholsterydetails", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_harddetails = new ExecutorHardDetails("exec_harddetails", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_commercialdetails = new ExecutorCommercialDetails("exec_commercialdetails", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_hardsubquote = new ExecutorHardSubQuote("exec_hardsubquote", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_commercialsubquote = new ExecutorCommercialSubQuote("exec_commercialsubquote", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_upholsterysubquote = new ExecutorUpholsterySubQuote("exec_upholsterysubquote", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_doquotedecision = new ExecutorDoQuoteDecision("exec_doquotedecision", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_nocontinueoutput = new ExecutorNoContinueOutput("exec_nocontinueoutput", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_askquote = new ExecutorAskQuote("exec_askquote", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowNumber, workflowTotal, workflowData);
        var exec__createemail = new Executor_CreateEmail("exec__createemail", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_send_email = new Email_Agent_AgentExecutor("exec_send_email", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);
        var exec_photosupload = new ExecutorPhotosUpload("exec_photosupload", _output, _signal, _input, userData, allUserData, markers, workflowId, workflowData);

        var builder = new WorkflowBuilder((ExecutorBinding)exec_input);
        builder.AddEdge((ExecutorBinding)exec_input, (ExecutorBinding)exec_categorise);
        builder.AddEdge((ExecutorBinding)exec_categorise, (ExecutorBinding)exec_switch);
        builder.AddSwitch((ExecutorBinding)exec_switch, sw =>
            sw.AddCase<UserOutput>((answer) => answer.Response == "1", (ExecutorBinding)exec_carpetcleaning)
            .AddCase<UserOutput>((answer) => answer.Response == "2", (ExecutorBinding)exec_ovencleaning)
            .AddCase<UserOutput>((answer) => answer.Response == "3", (ExecutorBinding)exec_upholsterycleaning)
            .AddCase<UserOutput>((answer) => answer.Response == "4", (ExecutorBinding)exec_hardfloorcleaning)
            .AddCase<UserOutput>((answer) => answer.Response == "5", (ExecutorBinding)exec_commercialcleaning));

        builder.AddEdge((ExecutorBinding)exec_carpetcleaning, (ExecutorBinding)exec_numberrooms);
        builder.AddEdge((ExecutorBinding)exec_numberrooms, (ExecutorBinding)exec_extrajobdetails);
        builder.AddEdge((ExecutorBinding)exec_extrajobdetails, (ExecutorBinding)exec_askquote);
        builder.AddEdge((ExecutorBinding)exec_askquote, (ExecutorBinding)exec_doquotedecision);
        builder.AddSwitch((ExecutorBinding)exec_doquotedecision, sw =>
            sw.AddCase<UserOutput>((answer) => answer.Response == "true", (ExecutorBinding)exec_userdetails)
            .AddCase<UserOutput>((answer) => answer.Response == "false", (ExecutorBinding)exec_nocontinueoutput));

        builder.AddEdge((ExecutorBinding)exec_userdetails, (ExecutorBinding)exec_photosupload);
        builder.AddEdge((ExecutorBinding)exec_photosupload, (ExecutorBinding)exec__createemail);
        builder.AddEdge((ExecutorBinding)exec__createemail, (ExecutorBinding)exec_send_email);
        builder.AddEdge((ExecutorBinding)exec_send_email, (ExecutorBinding)exec_finaloutput);
        builder.AddEdge((ExecutorBinding)exec_ovencleaning, (ExecutorBinding)exec_typeofoven);
        builder.AddEdge((ExecutorBinding)exec_typeofoven, (ExecutorBinding)exec_ovenextras);
        builder.AddEdge((ExecutorBinding)exec_ovenextras, (ExecutorBinding)exec_askquote);
        builder.AddEdge((ExecutorBinding)exec_upholsterycleaning, (ExecutorBinding)exec_extraupholsterydetails);
        builder.AddEdge((ExecutorBinding)exec_extraupholsterydetails, (ExecutorBinding)exec_upholsterysubquote);
        builder.AddEdge((ExecutorBinding)exec_upholsterysubquote, (ExecutorBinding)exec_askquote);
        builder.AddEdge((ExecutorBinding)exec_hardfloorcleaning, (ExecutorBinding)exec_harddetails);
        builder.AddEdge((ExecutorBinding)exec_harddetails, (ExecutorBinding)exec_hardsubquote);
        builder.AddEdge((ExecutorBinding)exec_hardsubquote, (ExecutorBinding)exec_askquote);
        builder.AddEdge((ExecutorBinding)exec_commercialcleaning, (ExecutorBinding)exec_commercialdetails);
        builder.AddEdge((ExecutorBinding)exec_commercialdetails, (ExecutorBinding)exec_commercialsubquote);
        builder.AddEdge((ExecutorBinding)exec_commercialsubquote, (ExecutorBinding)exec_askquote);
        var workflow = builder.Build();
        var run = await InProcessExecution.RunAsync(workflow, new UserOutput { Message = input, Query = input });

        var output = "";
        foreach (var evt in run.NewEvents ?? Enumerable.Empty<WorkflowEvent>())
        {
            if (evt is WorkflowOutputEvent outputEvt && outputEvt.Data is UserOutput userOut)
            {
                output = userOut.Message;
                _output($"[Workflow] Output: {output}");
                _output("");
                break;
            }
        }

        return output;
    }
}
