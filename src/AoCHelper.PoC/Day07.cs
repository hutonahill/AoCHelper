namespace AoCHelper.PoC;

public class Day07 : BaseDay
{
    public override ValueTask<string> Solve_1()
    {
        return new("Solution 7.1");
    }
    
    public override string? Answer_1 => null;
    
    public override ValueTask<string> Solve_2()
    {
        throw new SolvingException("Exception in 7 part 2");
    }
    
    public override string? Answer_2 { get; }
}
