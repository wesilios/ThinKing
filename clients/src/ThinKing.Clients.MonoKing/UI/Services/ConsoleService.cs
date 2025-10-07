using Spectre.Console;
using Spectre.Console.Rendering;

namespace ThinKing.Clients.MonoKing.UI.Services;

/// <summary>
/// Implementation of console service using Spectre.Console
/// </summary>
public class ConsoleService : IConsoleService
{
    public int Width => Console.WindowWidth;
    public int Height => Console.WindowHeight;

    public void Clear()
    {
        AnsiConsole.Clear();
    }

    public void WriteLine(string text)
    {
        AnsiConsole.WriteLine(text);
    }

    public void WriteMarkup(string markup)
    {
        AnsiConsole.Markup(markup);
    }

    public void WriteMarkupLine(string markup)
    {
        AnsiConsole.MarkupLine(markup);
    }

    public void Write(IRenderable renderable)
    {
        AnsiConsole.Write(renderable);
    }

    public string Prompt(string prompt)
    {
        return AnsiConsole.Ask<string>(prompt);
    }

    public T Prompt<T>(IPrompt<T> prompt)
    {
        return AnsiConsole.Prompt(prompt);
    }

    public T SelectionPrompt<T>(string title, IEnumerable<T> choices)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
                .Title(title)
                .AddChoices(choices));
    }
}
