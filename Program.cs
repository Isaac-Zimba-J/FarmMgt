using FarmMgt.UI;

try
{
    new ConsoleMenu().Run();
}
catch (EndOfStreamException)
{
    // Input was closed (Ctrl+D / Ctrl+Z): leave quietly.
    Console.WriteLine("\nGoodbye!");
}
