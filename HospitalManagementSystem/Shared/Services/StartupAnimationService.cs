using HospitalManagementSystem.Shared.Utilities;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace HospitalManagementSystem.Shared.Services;

public static class StartupAnimationService
{
    private static readonly char[] Blocks = { ' ', '▁', '▂', '▃', '▄', '▅', '▆', '▇', '█' };

    private static readonly string[] ServiceLabels =
    [
        "🏥  Hospital Services",
        "👨‍⚕️  Doctor Records",
        "👤  Patient Records",
        "📅  Appointment System",
        "📡  Notifications"
    ];

    public static async Task PlayAsync()
    {
        Console.Title = "Hospital Management System — Loading";
        ConsoleManager.Clear();

        int width = ConsoleManager.PageWidth;
        int ecgWidth = Math.Min(width - 6, 80);
        int totalFrames = 90;
        int frameDelay = 35;

        int[] wave = BuildPulse();

        var header = new Panel(
            Align.Center(new Markup("[bold cyan1]🏥  HOSPITAL MANAGEMENT SYSTEM  [/][grey]v1.0[/]")))
            .Border(BoxBorder.Double)
            .BorderColor(Color.Cyan1)
            .Padding(1, 0);
        header.Width = width;

        await AnsiConsole.Live(header)
            .AutoClear(false)
            .Overflow(VerticalOverflow.Crop)
            .StartAsync(async ctx =>
            {
                for (int f = 0; f < totalFrames; f++)
                {
                    string ecgLine = RenderECG(wave, f, ecgWidth);

                    int doneCount = Math.Min(ServiceLabels.Length,
                        (int)((double)f / totalFrames * (ServiceLabels.Length + 1) * 1.25));

                    var rows = new List<IRenderable>
                    {
                        new Text(""),
                        Align.Center(new Markup($"[bold green1]{ecgLine}[/]")),
                        new Text("")
                    };

                    for (int i = 0; i < ServiceLabels.Length; i++)
                    {
                        string line;
                        if (i < doneCount)
                            line = $"  [green]✓[/] {ServiceLabels[i]}  [green]Ready[/]";
                        else if (i == doneCount)
                            line = $"  [cyan1]◼[/] {ServiceLabels[i]}  [cyan1]Loading…[/]";
                        else
                            line = $"  [grey35]◻[/] [grey35]{ServiceLabels[i]}[/]  [grey35]Pending[/]";
                        rows.Add(new Markup(line));
                    }

                    if (doneCount >= ServiceLabels.Length)
                    {
                        rows.Add(new Text(""));
                        rows.Add(Align.Center(new Markup("[bold green]All systems operational[/]")));
                    }

                    var svcPanel = new Panel(new Rows(rows))
                        .Border(BoxBorder.Rounded)
                        .BorderColor(Color.Grey35)
                        .Padding(1, 0);
                    svcPanel.Width = width;

                    ctx.UpdateTarget(new Rows(header, svcPanel));
                    await Task.Delay(frameDelay);
                }
            });

        await Task.Delay(200);
        ShowBranding();
    }

    private static int[] BuildPulse()
    {
        var w = new List<int>();

        for (int i = 0; i < 14; i++) w.Add(1);
        w.AddRange([1, 2, 3, 4, 4, 3, 2, 1, 1]);
        for (int i = 0; i < 7; i++) w.Add(1);
        w.AddRange([1, 2, 1, 1, 1, 3, 6, 8, 8, 6, 4, 2, 1, 2, 1]);
        for (int i = 0; i < 6; i++) w.Add(1);
        w.AddRange([1, 2, 3, 4, 5, 5, 4, 3, 2, 1, 1]);
        for (int i = 0; i < 14; i++) w.Add(1);

        return w.ToArray();
    }

    private static string RenderECG(int[] wave, int frame, int width)
    {
        var chars = new char[width];
        for (int i = 0; i < width; i++)
        {
            int idx = (frame + i) % wave.Length;
            chars[i] = Blocks[wave[idx]];
        }
        return new string(chars);
    }

    private static void ShowBranding()
    {
        ConsoleManager.Clear();

        AnsiConsole.Write(
            new FigletText("HMS")
                .Centered()
                .Color(Color.Cyan1));

        AnsiConsole.Write(
            new FigletText("Hospital Management System")
                .Centered()
                .Color(Color.DeepSkyBlue1));

        AnsiConsole.WriteLine();

        var ee = new Panel(
            Align.Center(new Markup("[bold white]Console Application[/]   [grey]Secure • Reliable • Efficient[/]")))
            .Border(BoxBorder.Double)
            .BorderColor(Color.Cyan1)
            .Padding(1, 0);
        ee.Width = ConsoleManager.PageWidth;
        AnsiConsole.Write(ee);

        AnsiConsole.WriteLine();

        var status = new Panel(new Rows(
            new Markup("🏥  [green]Database[/]        [green]●[/] Connected"),
            new Markup("🔐  [green]Auth Service[/]    [green]●[/] Ready"),
            new Markup("📡  [green]Notifications[/]   [green]●[/] Online"),
            new Markup("💾  [green]Cache[/]           [green]●[/] Warmed"),
            new Text(string.Empty),
            new Markup("[grey]Stack: .NET 10 | ADO.NET | SQL Server | Spectre.Console[/]")))
            .Header("[bold cyan] ⚡ SYSTEM STATUS ⚡ [/]")
            .Border(BoxBorder.Square)
            .BorderColor(Color.Cyan1)
            .Padding(1, 1);
        status.Width = ConsoleManager.PageWidth;
        AnsiConsole.Write(status);

        AnsiConsole.WriteLine();
        AnsiConsole.Markup("[orange1]  Press Enter to continue...[/]");
        if (!Console.IsInputRedirected)
        {
            Console.ReadLine();
        }
    }
}
