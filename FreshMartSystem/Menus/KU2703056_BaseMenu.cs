using FreshMartSystem.Utilities;

namespace FreshMartSystem.Menus;

/// <summary>
/// Abstract parent of all menus (abstraction).
/// It owns the menu loop; each child menu provides its own options
/// and decides what each choice does (polymorphism).
/// </summary>
public abstract class KU2703056_BaseMenu
{
    /// <summary>Heading shown at the top of the menu.</summary>
    protected abstract string Title { get; }

    /// <summary>Text for option 0, for example "Exit", "Back" or "Logout".</summary>
    protected abstract string ExitLabel { get; }

    /// <summary>The highest numbered option (option 0 is always the exit).</summary>
    protected abstract int MaxChoice { get; }

    /// <summary>Prints options 1 to MaxChoice.</summary>
    protected abstract void ShowOptions();

    /// <summary>Runs the action for a choice between 1 and MaxChoice.</summary>
    protected abstract void HandleChoice(int choice);

    /// <summary>
    /// The shared menu loop. Runs until the user chooses 0.
    /// (Template Method pattern: the steps are fixed here, the details vary in the child.)
    /// </summary>
    public void Run()
    {
        bool running = true;

        while (running)
        {
            KU2703056_ConsoleHelper.PrintHeader(Title);
            ShowOptions();
            Console.WriteLine($"  0. {ExitLabel}");
            Console.WriteLine();

            int choice = KU2703056_ConsoleHelper.ReadInt("Enter your choice: ", 0, MaxChoice);

            if (choice == 0)
                running = false;
            else
                HandleChoice(choice);
        }
    }
}
