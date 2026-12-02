namespace AoCHelper;

public abstract class BaseProblem
{
    protected virtual string ClassPrefix { get; } = "Problem";

    /// <summary>
    /// Expected input file dir path.
    /// </summary>
    protected virtual string InputFileDirPath { get; } = "Inputs";

    /// <summary>
    /// Expected input file extension.
    /// </summary>
    protected virtual string InputFileExtension { get; } = ".txt";

    /// <summary>
    /// Problem's index.
    /// Two digit number, (expect a leading '0' when appropriated).
    /// </summary>
    /// <summary>
    /// Extracts problem's index from the class name.
    /// Supported formats: <see cref="ClassPrefix"/>{Index}, <see cref="ClassPrefix"/>_{Index}.
    /// In case of unsupported class name format, <see cref="InputFilePath"/> needs to be overriden to point to the right input file.
    /// </summary>
    /// <returns>Problem's index or uint.MaxValue if unsupported class name.</returns>
    public virtual uint CalculateIndex()
    {
        var typeName = GetType().Name;

        return uint.TryParse(typeName[(typeName.IndexOf(ClassPrefix) + ClassPrefix.Length)..].TrimStart('_'), out var index)
            ? index
            : default;
    }

    /// <summary>
    /// Expected input file path.
    /// By default, <see cref="InputFileDirPath"/>/<see cref="CalculateIndex"/>.<see cref="InputFileExtension"/>.
    /// Overriding it makes <see cref="ClassPrefix"/>, <see cref="InputFileDirPath"/>, <see cref="InputFileExtension"/> and <see cref="CalculateIndex"/> irrelevant
    /// </summary>
    public virtual string InputFilePath
    {
        get
        {
            var index = CalculateIndex().ToString("D2");

            return Path.Combine(InputFileDirPath, $"{index}.{InputFileExtension.TrimStart('.')}");
        }
    }
    
    /// <summary>
    /// Put your solution for Problem One here.
    /// </summary>
    /// <returns>The answer for Problem 1</returns>
    public abstract ValueTask<string> Solve_1();
    
    /// <summary>
    /// This value should default to null.
    /// 
    /// <br/>
    /// 
    /// Once you find a solution to Problem 1, put it here so you can optimize
    /// without worrying your solution changed your answer.
    /// </summary>
    public abstract string? Answer_1 { get; }
    
    /// <summary>
    /// Put your solution for
    /// </summary>
    /// <returns></returns>
    public abstract ValueTask<string> Solve_2();
    
    /// <summary>
    /// This value should default to null.
    /// 
    /// <br/>
    /// 
    /// Once you find a solution to Problem 2, put it here so you can optimize
    /// without worrying your solution has changed your answer.
    /// </summary>
    public abstract string? Answer_2 { get; }
}
