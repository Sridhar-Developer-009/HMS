namespace HospitalManagementSystem.Shared.Exceptions;

/// <summary>
/// Internal control-flow exception used by console input screens.
/// Typing # in any input prompt returns directly to the application main menu.
/// </summary>
public sealed class MainMenuException : Exception
{
    public MainMenuException() : base("User requested to return to the main menu.") { }
}
