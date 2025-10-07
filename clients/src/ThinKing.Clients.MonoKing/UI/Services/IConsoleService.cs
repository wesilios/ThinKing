using Spectre.Console;
using Spectre.Console.Rendering;

namespace ThinKing.Clients.MonoKing.UI.Services;

/// <summary>
/// Service for console operations and Spectre.Console integration
/// </summary>
public interface IConsoleService
{
    /// <summary>
    /// Clears the console
    /// </summary>
    void Clear();
    
    /// <summary>
    /// Writes a line to the console
    /// </summary>
    void WriteLine(string text);
    
    /// <summary>
    /// Writes markup to the console
    /// </summary>
    void WriteMarkup(string markup);
    
    /// <summary>
    /// Writes a line with markup to the console
    /// </summary>
    void WriteMarkupLine(string markup);
    
    /// <summary>
    /// Renders a renderable object to the console
    /// </summary>
    void Write(IRenderable renderable);
    
    /// <summary>
    /// Prompts the user for input
    /// </summary>
    string Prompt(string prompt);
    
    /// <summary>
    /// Prompts the user for input with validation
    /// </summary>
    T Prompt<T>(IPrompt<T> prompt);
    
    /// <summary>
    /// Shows a selection prompt
    /// </summary>
    T SelectionPrompt<T>(string title, IEnumerable<T> choices);
    
    /// <summary>
    /// Gets the console width
    /// </summary>
    int Width { get; }
    
    /// <summary>
    /// Gets the console height
    /// </summary>
    int Height { get; }
}
