using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Gatehouse.Server.Tools;

[McpServerToolType]
public sealed class HelloTool
{
    private const int MaxNameLength = 100;

    [McpServerTool(Name = "gatehouse_hello", Title = "Say hello", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Greets a person by name. Use it to check that the Gatehouse server is reachable.")]
    public static string Hello(
        [Description("The name of the person to greet, for example Riley.")]
        [StringLength(MaxNameLength, MinimumLength = 1)]
        string name)
    {
        // The JSON can contain null or "" even though the C# type says string.
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new McpException("The name argument is required and cannot be empty.");
        }

        var trimmed = name.Trim();
        if (trimmed.Length > MaxNameLength)
        {
            throw new McpException($"The name argument can be at most {MaxNameLength} characters.");
        }

        return $"Hello, {trimmed}! Gatehouse is up and running.";
    }
}