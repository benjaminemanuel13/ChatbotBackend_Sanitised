namespace ChatbotBackend.Data;

public class AppData
{
    public int Id { get; set; }
    public string AppGuid { get; set; } = string.Empty;
    public string DllName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string VoiceId { get; set; } = string.Empty;
}
