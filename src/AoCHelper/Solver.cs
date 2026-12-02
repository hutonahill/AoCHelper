using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using Spectre.Console;

namespace AoCHelper;

public static class Solver
{
    private static readonly bool IsInteractiveEnvironment = Environment.UserInteractive && !Console.IsOutputRedirected;

    private sealed record ElapsedTime(double Constructor, double Part1, double Part2);

    /// <summary>
    /// Solves last problem.
    /// It also prints the elapsed time in <see cref="BaseProblem.Solve_1"/> and <see cref="BaseProblem.Solve_2"/> methods.
    /// </summary>
    /// <param name="options"></param>
    public static async Task SolveLast(Action<SolverConfiguration>? options = null)
    {
        var configuration = PopulateConfiguration(options);

        if (IsInteractiveEnvironment && configuration.ClearConsole)
        {
            AnsiConsole.Clear();
        }

        var table = GetTable();

        await AnsiConsole.Live(table)
            .AutoClear(false)
            .Overflow(configuration.VerticalOverflow)
            .Cropping(configuration.VerticalOverflowCropping)
            .StartAsync(async ctx =>
            {
                var lastProblem = LoadAllProblems(configuration.ProblemAssemblies).LastOrDefault();
                if (lastProblem is not null)
                {
                    var sw = new Stopwatch();
                    sw.Start();
                    var potentialProblem = InstantiateProblem(lastProblem);
                    sw.Stop();

                    if (potentialProblem is BaseProblem problem)
                    {
                        await SolveProblem(problem, table, CalculateElapsedMilliseconds(sw), configuration);
                        ctx.Refresh();
                    }
                    else
                    {
                        RenderEmptyProblem(lastProblem, potentialProblem as string, table, CalculateElapsedMilliseconds(sw), configuration);
                    }
                }
            });
    }

    /// <summary>
    /// Solves a problem.
    /// It also prints the elapsed time in <see cref="BaseProblem.Solve_1"/> and <see cref="BaseProblem.Solve_2"/> methods.
    /// </summary>
    /// <typeparam name="TProblem"></typeparam>
    /// <param name="options"></param>
    public static async Task Solve<TProblem>(Action<SolverConfiguration>? options = null)
        where TProblem : BaseProblem, new()
    {
        var configuration = PopulateConfiguration(options);

        if (IsInteractiveEnvironment && configuration.ClearConsole)
        {
            AnsiConsole.Clear();
        }

        var table = GetTable();

        await AnsiConsole.Live(table)
            .AutoClear(false)
            .Overflow(configuration.VerticalOverflow)
            .Cropping(configuration.VerticalOverflowCropping)
            .StartAsync(async ctx =>
            {
                var sw = new Stopwatch();
                sw.Start();
                try
                {
                    TProblem problem = new();
                    sw.Stop();

                    await SolveProblem(problem, table, CalculateElapsedMilliseconds(sw), configuration);
                }
                catch (Exception e)
                {
                    RenderEmptyProblem(typeof(TProblem), e.Message + Environment.NewLine + e.StackTrace, table, CalculateElapsedMilliseconds(sw), configuration);
                }
                ctx.Refresh();
            });
    }

    /// <summary>
    /// Solves those problems whose <see cref="BaseProblem.CalculateIndex"/> method matches one of the provided numbers.
    /// 0 can be used for those problems whose <see cref="BaseProblem.CalculateIndex"/> returns the default value due to not being able to deduct the index.
    /// </summary>
    /// <param name="options"></param>
    /// <param name="problemNumbers"></param>
    public static async Task Solve(Action<SolverConfiguration>? options = null, params uint[] problemNumbers)
        => await Solve(problemNumbers.AsEnumerable(), options);

    /// <summary>
    /// Solves the provided problems.
    /// It also prints the elapsed time in <see cref="BaseProblem.Solve_1"/> and <see cref="BaseProblem.Solve_2"/> methods.
    /// </summary>
    /// <param name="options"></param>
    /// <param name="problems"></param>
    public static async Task Solve(Action<SolverConfiguration>? options = null, params Type[] problems)
        => await Solve(problems.AsEnumerable(), options);

    /// <summary>
    /// Solves the provided problems.
    /// It also prints the elapsed time in <see cref="BaseProblem.Solve_1"/> and <see cref="BaseProblem.Solve_2"/> methods.
    /// </summary>
    /// <param name="problems"></param>
    /// <param name="options"></param>
    public static async Task Solve(IEnumerable<Type> problems, Action<SolverConfiguration>? options = null)
    {
        var configuration = PopulateConfiguration(options);

        if (IsInteractiveEnvironment && configuration.ClearConsole)
        {
            AnsiConsole.Clear();
        }

        var totalElapsedTime = new List<ElapsedTime>();
        var table = GetTable();

        await AnsiConsole.Live(table)
            .AutoClear(false)
            .Overflow(configuration.VerticalOverflow)
            .Cropping(configuration.VerticalOverflowCropping)
            .StartAsync(async ctx =>
            {
                var sw = new Stopwatch();
                foreach (var problemType in LoadAllProblems(configuration.ProblemAssemblies).Where(problemType => problems.Contains(problemType)))
                {
                    sw.Restart();
                    var potentialProblem = InstantiateProblem(problemType);
                    sw.Stop();
                    if (potentialProblem is BaseProblem problem)
                    {
                        totalElapsedTime.Add(await SolveProblem(problem, table, CalculateElapsedMilliseconds(sw), configuration));
                        ctx.Refresh();
                    }
                    else
                    {
                        totalElapsedTime.Add(RenderEmptyProblem(problemType, potentialProblem as string, table, CalculateElapsedMilliseconds(sw), configuration));
                    }
                }
            });

        RenderOverallResultsPanel(totalElapsedTime, configuration);
    }

    /// <summary>
    /// Solves those problems whose <see cref="BaseProblem.CalculateIndex"/> method matches one of the provided numbers.
    /// 0 can be used for those problems whose <see cref="BaseProblem.CalculateIndex"/> returns the default value due to not being able to deduct the index.
    /// This method might not work correctly if any of the problems in the assembly throws an exception in its constructor.
    /// </summary>
    /// <param name="problemNumbers"></param>
    /// <param name="options"></param>
    public static async Task Solve(IEnumerable<uint> problemNumbers, Action<SolverConfiguration>? options = null)
    {
        var configuration = PopulateConfiguration(options);

        if (IsInteractiveEnvironment && configuration.ClearConsole)
        {
            AnsiConsole.Clear();
        }

        var totalElapsedTime = new List<ElapsedTime>();
        var table = GetTable();

        await AnsiConsole.Live(table)
            .AutoClear(false)
            .Overflow(configuration.VerticalOverflow)
            .Cropping(configuration.VerticalOverflowCropping)
            .StartAsync(async ctx =>
            {
                var sw = new Stopwatch();
                foreach (Type problemType in LoadAllProblems(configuration.ProblemAssemblies))
                {
                    sw.Restart();
                    // Since we're trying to instantiate them all, we don't want to show unrelated errors or render unrelated problem rows
                    // However, without the index, calculated once the constructor success, we can't separate those unrelated errors from
                    // our desired problems' ones. So there's a limitation when using this method if other constructors are failing
                    var potentialProblem = Activator.CreateInstance(problemType);
                    sw.Stop();

                    if (potentialProblem is BaseProblem problem && problemNumbers.Contains(problem.CalculateIndex()))
                    {
                        totalElapsedTime.Add(await SolveProblem(problem, table, CalculateElapsedMilliseconds(sw), configuration));
                        ctx.Refresh();
                    }
                }
            });

        RenderOverallResultsPanel(totalElapsedTime, configuration);
    }

    /// <summary>
    /// Solves all problems in the assembly.
    /// It also prints the elapsed time in <see cref="BaseProblem.Solve_1"/> and <see cref="BaseProblem.Solve_2"/> methods.
    /// </summary>
    /// <param name="options"></param>
    public static async Task SolveAll(Action<SolverConfiguration>? options = null)
    {
        var configuration = PopulateConfiguration(options);

        if (IsInteractiveEnvironment && configuration.ClearConsole)
        {
            AnsiConsole.Clear();
        }

        var totalElapsedTime = new List<ElapsedTime>();
        var table = GetTable();

        await AnsiConsole.Live(table)
            .AutoClear(false)
            .Overflow(configuration.VerticalOverflow)
            .Cropping(configuration.VerticalOverflowCropping)
            .StartAsync(async ctx =>
            {
                var sw = new Stopwatch();
                foreach (Type problemType in LoadAllProblems(configuration.ProblemAssemblies))
                {
                    sw.Restart();
                    var potentialProblem = InstantiateProblem(problemType);
                    sw.Stop();

                    if (potentialProblem is BaseProblem problem)
                    {
                        totalElapsedTime.Add(await SolveProblem(problem, table, CalculateElapsedMilliseconds(sw), configuration));
                        ctx.Refresh();
                    }
                    else
                    {
                        totalElapsedTime.Add(RenderEmptyProblem(problemType, potentialProblem as string, table, CalculateElapsedMilliseconds(sw), configuration));
                    }
                }
            });

        RenderOverallResultsPanel(totalElapsedTime, configuration);
    }

    /// <summary>
    /// Loads all <see cref="BaseProblem"/> in the given assemblies
    /// </summary>
    /// <param name="assemblies"></param>
    /// <returns></returns>
    internal static IEnumerable<Type> LoadAllProblems(List<Assembly> assemblies)
    {
        return assemblies.SelectMany(a => a.GetTypes())
            .Where(type => typeof(BaseProblem).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
            .OrderBy(t => t.FullName, StringComparer.Ordinal);
    }

    private static SolverConfiguration PopulateConfiguration(Action<SolverConfiguration>? options)
    {
        var configuration = new SolverConfiguration();
        options?.Invoke(configuration);

        return configuration;
    }

    private static object? InstantiateProblem(Type problemType)
    {
        try
        {
            return Activator.CreateInstance(problemType);
        }
        catch (Exception e)
        {
            return e.InnerException?.Message + Environment.NewLine + e.InnerException?.StackTrace;
        }
    }

    private static async Task<ElapsedTime> SolveProblem(BaseProblem problem, Table table, double constructorElapsedTime, SolverConfiguration configuration)
    {
        var problemIndex = problem.CalculateIndex();
        var problemTitle = problemIndex != default
            ? $"Day {problemIndex}"
            : $"{problem.GetType().Name}";

        if (configuration.ShowConstructorElapsedTime)
        {
            RenderRow(table, problemTitle, $"{problem.GetType().Name}()", "-----------", constructorElapsedTime, null, configuration);
        }

        (string solution1, double elapsedMillisecondsPart1, bool? correct1) = await SolvePart(isPart1: true, problem, configuration.TestHowManyTimes);
        RenderRow(table, problemTitle, "Part 1", solution1, elapsedMillisecondsPart1, correct1, configuration);

        (string solution2, double elapsedMillisecondsPart2, bool? correct2) = await SolvePart(isPart1: false, problem, configuration.TestHowManyTimes);
        RenderRow(table, problemTitle, "Part 2", solution2, elapsedMillisecondsPart2, correct2, configuration);

        if (configuration.ShowTotalElapsedTimePerDay)
        {
            RenderRow(table, problemTitle, "[bold]Total[/]", "-----------", constructorElapsedTime + elapsedMillisecondsPart1 + elapsedMillisecondsPart2, null, configuration);
        }

        table.AddEmptyRow();

        return new ElapsedTime(constructorElapsedTime, elapsedMillisecondsPart1, elapsedMillisecondsPart2);
    }

    private static ElapsedTime RenderEmptyProblem(Type problemType, string? exceptionString, Table table, double constructorElapsedTime, SolverConfiguration configuration)
    {
        var problemTitle = problemType.Name;

        RenderRow(table, problemTitle, $"{problemTitle}()", exceptionString ?? "Unhandled exception during constructor", constructorElapsedTime, null, configuration);

        const double elapsedMillisecondsPart1 = 0;
        const double elapsedMillisecondsPart2 = 0;
        RenderRow(table, problemTitle, "Part 1", "-----------", elapsedMillisecondsPart1, null, configuration);
        RenderRow(table, problemTitle, "Part 2", "-----------", elapsedMillisecondsPart2, null, configuration);

        if (configuration.ShowTotalElapsedTimePerDay)
        {
            RenderRow(table, problemTitle, "[bold]Total[/]", "-----------", constructorElapsedTime + elapsedMillisecondsPart1 + elapsedMillisecondsPart2, null, configuration);
        }

        table.AddEmptyRow();

        return new ElapsedTime(constructorElapsedTime, elapsedMillisecondsPart1, elapsedMillisecondsPart2);
    }

    private static async Task<(string solution, double elapsedTime, bool? correct)> SolvePart(bool isPart1, BaseProblem problem, uint numIterations)
    {
        if (numIterations == 0) {
            numIterations = 1;
        }
        
        Stopwatch stopwatch = new();
        string solution = "ERROR: solver was never run!";
        
        bool? correct = null;
        
        var tools = problemProvider(problem, isPart1);
        
        double totalTime = 0;
        
        if (tools.foundSolution != null) {
            try {
                stopwatch.Start();
                correct = await tools.solve() == tools.foundSolution;
            }
            catch (NotImplementedException) {
                solution = "[[Not implemented]]";
                
                return (solution, totalTime, correct);
                
            }
            catch (Exception e) {
                solution = e.Message + Environment.NewLine + e.StackTrace;
                return (solution, totalTime, correct);
            }
            finally {
                stopwatch.Stop();
                
            }
        }
        
        totalTime = 0;
        
        uint actualIterations = 0;
        
        for (int i = 0; i < numIterations; i++) {
            tools = problemProvider(problem, isPart1);
            
            try {
                stopwatch.Reset();
                stopwatch.Start();
                actualIterations++;
                solution = await tools.solve();
            }
            catch (NotImplementedException) {
                solution = "[[Not implemented]]";
                i = (int)numIterations;
            }
            catch (Exception e) {
                solution = e.Message + Environment.NewLine + e.StackTrace;
                i = (int)numIterations;
            }
            finally {
                stopwatch.Stop();
                totalTime += CalculateElapsedMilliseconds(stopwatch);
                
            }
        }
        
        double time = totalTime / actualIterations;
        

        return (solution, totalTime/actualIterations, correct);
    }
    
    /// <summary>
    /// Creates a fresh BaseProblem instance to allow us to confidently run the solution multiple
    /// times to get a more accurate average.
    /// </summary>
    /// <param name="problem">an instance of the object to be duplicated.</param>
    /// <param name="isPart1">Weather we are doing part 1 or part 2</param>
    /// <returns>The correct solver and the found solution </returns>
    /// <exception cref="UnreachableException"></exception>
    private static (Func<ValueTask<string>> solve, string? foundSolution) problemProvider(BaseProblem problem, bool isPart1) {
        if (Activator.CreateInstance(problem.GetType()) is BaseProblem newProblem) {
            Func<ValueTask<string>> solve = isPart1
                ? newProblem.Solve_1
                : newProblem.Solve_2;
            
            string? foundSolution = isPart1
                ? newProblem.Answer_1
                : newProblem.Answer_2;
            
            return (solve, foundSolution);
        }
        
        throw new InvalidOperationException(
            "pulled a type from an object and got an object that is not an instance of that type."
        );
    }

    /// <summary>
    /// http://geekswithblogs.net/BlackRabbitCoder/archive/2012/01/12/c.net-little-pitfalls-stopwatch-ticks-are-not-timespan-ticks.aspx
    /// </summary>
    /// <param name="stopwatch"></param>
    /// <returns></returns>
    private static double CalculateElapsedMilliseconds(Stopwatch stopwatch)
    {
        return 1000 * stopwatch.ElapsedTicks / (double)Stopwatch.Frequency;
    }

    private static string FormatTime(double elapsedMilliseconds, SolverConfiguration configuration, bool useColor = true)
    {
        var customFormatSpecifier = configuration?.ElapsedTimeFormatSpecifier;

        var message = customFormatSpecifier is null
            ? elapsedMilliseconds switch
            {
                < 1 => $"{elapsedMilliseconds:F} ms",
                < 1_000 => $"{Math.Round(elapsedMilliseconds)} ms",
                < 60_000 => $"{0.001 * elapsedMilliseconds:F} s",
                _ => $"{Math.Floor(elapsedMilliseconds / 60_000)} min {Math.Round(0.001 * (elapsedMilliseconds % 60_000))} s",
            }
            : elapsedMilliseconds switch
            {
                < 1 => $"{elapsedMilliseconds.ToString(customFormatSpecifier, CultureInfo.InvariantCulture)} ms",
                < 1_000 => $"{elapsedMilliseconds.ToString(customFormatSpecifier, CultureInfo.InvariantCulture)} ms",
                < 60_000 => $"{(0.001 * elapsedMilliseconds).ToString(customFormatSpecifier, CultureInfo.InvariantCulture)} s",
                _ => $"{elapsedMilliseconds / 60_000} min {(0.001 * (elapsedMilliseconds % 60_000)).ToString(customFormatSpecifier)} s",
            };

        if (useColor)
        {
            var color = elapsedMilliseconds switch
            {
                < 1 => Color.Blue,
                < 10 => Color.Green1,
                < 100 => Color.Lime,
                < 500 => Color.GreenYellow,
                < 1_000 => Color.Yellow1,
                < 10_000 => Color.OrangeRed1,
                _ => Color.Red1
            };

            return $"[{color}]{message}[/]";
        }
        else
        {
            return message;
        }
    }

    private static Table GetTable()
    {
        return new Table()
            .AddColumns(
                "[bold]Day[/]",
                "[bold]Part[/]",
                "[bold]Solution[/]",
                "[bold]Elapsed time[/]")
            .RoundedBorder()
            .BorderColor(Color.Grey);
    }

    private static void RenderRow(Table table, string problemTitle, string part, string solution, double elapsedMilliseconds, bool? correct, SolverConfiguration configuration)
    {
        var formattedTime = FormatTime(elapsedMilliseconds, configuration);
        
        string escapedSolution = solution.EscapeMarkup();
        
        if (correct != null) {
            escapedSolution += (bool)correct
                ? "[green]✓[/]"
                : "[red]✗[/]";
        }

        table.AddRow(problemTitle, part, escapedSolution, formattedTime);
    }

    private static void RenderOverallResultsPanel(List<ElapsedTime> totalElapsedTime, SolverConfiguration configuration)
    {
        if (configuration?.ShowOverallResults != true || totalElapsedTime.Count <= 1)
        {
            return;
        }

        var totalConstructors = totalElapsedTime.Sum(t => t.Constructor);
        var totalPart1 = totalElapsedTime.Sum(t => t.Part1);
        var totalPart2 = totalElapsedTime.Sum(t => t.Part2);
        var total = totalPart1 + totalPart2 + (configuration.ShowConstructorElapsedTime ? totalConstructors : 0);

        var grid = new Grid()
            .AddColumn(new GridColumn().NoWrap().PadRight(4))
            .AddColumn()
            .AddRow()
            .AddRow($"[bold]Total ({totalElapsedTime.Count} days[/])", FormatTime(total, configuration, useColor: false));

        if (configuration.ShowConstructorElapsedTime)
        {
            grid.AddRow("Total constructors", FormatTime(totalConstructors, configuration, useColor: false));
        }

        grid
            .AddRow("Total parts 1", FormatTime(totalPart1, configuration, useColor: false))
            .AddRow("Total parts 2", FormatTime(totalPart2, configuration, useColor: false))
            .AddRow()
            .AddRow("[bold]Mean (per day)[/]", FormatTime(total / totalElapsedTime.Count, configuration));

        if (configuration.ShowConstructorElapsedTime)
        {
            grid.AddRow("Mean constructors", FormatTime(totalElapsedTime.Average(t => t.Constructor), configuration));
        }

        grid
            .AddRow("Mean parts 1", FormatTime(totalElapsedTime.Average(t => t.Part1), configuration))
            .AddRow("Mean parts 2", FormatTime(totalElapsedTime.Average(t => t.Part2), configuration));

        AnsiConsole.Write(
                new Panel(grid)
                    .Header("[b] Overall results [/]", Justify.Center));
    }
}
