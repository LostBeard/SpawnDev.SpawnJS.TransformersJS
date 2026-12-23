using System.Text.Json;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// A message of a chat.
    /// <code>
    /// ChatMessage[] chat = [ChatMessage.System("You are a helpful assistant."), ChatMessage.User("Hello!")];
    /// </code>
    /// </summary>
    /// <remarks>Derive from this class to add properties that a chat template uses.</remarks>
    [SpawnJSPoco]
    public class ChatMessage
    {
        /// <summary>
        /// Creates an empty message.
        /// </summary>
        public ChatMessage() { }

        /// <summary>
        /// Creates a message.
        /// </summary>
        /// <param name="role">Who wrote it: <c>"system"</c>, <c>"user"</c>, <c>"assistant"</c> or <c>"tool"</c>.</param>
        /// <param name="content">The text, or parts for models that also take images or audio.</param>
        public ChatMessage(string role, Union<string, ChatContent[]> content)
        {
            Role = role;
            Content = content;
        }

        /// <summary>Who wrote the message: <c>"system"</c>, <c>"user"</c>, <c>"assistant"</c> or <c>"tool"</c>.</summary>
        [JsonPropertyName("role")]
        public string Role { get; set; } = "";

        /// <summary>The text, or parts for models that also take images or audio.</summary>
        [JsonPropertyName("content")]
        public Union<string, ChatContent[]>? Content { get; set; } = "";

        /// <summary>The tool calls of an assistant message, to send back to the model with their results.</summary>
        [JsonPropertyName("tool_calls"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ChatToolCall[]? ToolCalls { get; set; }

        /// <summary>The name of the tool that a tool message is the result of, for chat templates that use it.</summary>
        [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Name { get; set; }

        /// <summary>The text of the message. The text parts are joined when the content has parts.</summary>
        [JsonIgnore]
        public string Text => Content?.Match(text => text, parts => string.Concat(parts.Select(part => part.Text))) ?? "";

        /// <summary>Instructions for the model that apply to the whole chat.</summary>
        public static ChatMessage System(string text) => new("system", text);

        /// <summary>A message from the user.</summary>
        public static ChatMessage User(string text) => new("user", text);

        /// <summary>A message from the user with images or audio.</summary>
        public static ChatMessage User(params ChatContent[] content) => new("user", content);

        /// <summary>A message the model wrote earlier.</summary>
        public static ChatMessage Assistant(string text) => new("assistant", text);

        /// <summary>The result of a tool call.</summary>
        public static ChatMessage Tool(string result, string? name = null) => new("tool", result) { Name = name };

        /// <summary>The text of the message.</summary>
        public override string ToString() => Text;
    }

    /// <summary>
    /// A part of a <see cref="ChatMessage"/>: text, or the place of an image, audio or video. The media itself is passed to the <see cref="Processor"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ChatContent
    {
        /// <summary>The kind of part: <c>"text"</c>, <c>"image"</c>, <c>"audio"</c> or <c>"video"</c>.</summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = "text";

        /// <summary>The text of a text part.</summary>
        [JsonPropertyName("text"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Text { get; set; }

        /// <summary>A text part.</summary>
        public static ChatContent FromText(string text) => new() { Type = "text", Text = text };

        /// <summary>The place of an image.</summary>
        public static ChatContent Image => new() { Type = "image" };

        /// <summary>The place of a recording.</summary>
        public static ChatContent Audio => new() { Type = "audio" };

        /// <summary>The place of a video.</summary>
        public static ChatContent Video => new() { Type = "video" };

        /// <summary>A text part.</summary>
        public static implicit operator ChatContent(string text) => FromText(text);
    }

    /// <summary>
    /// A tool the model can call.
    /// </summary>
    [SpawnJSPoco]
    public class ChatTool
    {
        /// <summary>
        /// Creates an empty tool.
        /// </summary>
        public ChatTool() { }

        /// <summary>
        /// Creates a function tool.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="description">What it does and when to use it.</param>
        /// <param name="parameters">The JSON schema of its parameters.</param>
        public ChatTool(string name, string description, JsonElement parameters = default) => Function = new() { Name = name, Description = description, Parameters = parameters };

        /// <summary>The kind of tool.</summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = "function";

        /// <summary>The function.</summary>
        [JsonPropertyName("function")]
        public ChatFunction Function { get; set; } = new();
    }

    /// <summary>
    /// The description of a function that a model can call.
    /// </summary>
    [SpawnJSPoco]
    public class ChatFunction
    {
        /// <summary>The name of the function.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        /// <summary>What the function does and when to use it.</summary>
        [JsonPropertyName("description"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Description { get; set; }

        /// <summary>The JSON schema of the parameters: <c>JsonDocument.Parse("""{ "type": "object", "properties": { ... } }""").RootElement</c></summary>
        [JsonPropertyName("parameters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public JsonElement Parameters { get; set; }
    }

    /// <summary>
    /// A call of a tool that a model asked for.
    /// </summary>
    [SpawnJSPoco]
    public class ChatToolCall
    {
        /// <summary>The kind of tool.</summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = "function";

        /// <summary>The function and arguments.</summary>
        [JsonPropertyName("function")]
        public ChatFunctionCall Function { get; set; } = new();
    }

    /// <summary>
    /// The function and arguments of a <see cref="ChatToolCall"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ChatFunctionCall
    {
        /// <summary>The name of the function.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        /// <summary>The arguments, as a JSON object.</summary>
        [JsonPropertyName("arguments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public JsonElement Arguments { get; set; }
    }
}
