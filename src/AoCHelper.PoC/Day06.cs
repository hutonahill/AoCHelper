namespace AoCHelper.PoC;

public class Day06 : BaseDay
{
    public override ValueTask<string> Solve_1()
    {
        throw new SolvingException("Exception in 6 part 1");
    }
    
    public override string? Answer_1 => null;
    
    public override ValueTask<string> Solve_2()
    {
        Thread.Sleep(123);
        return new("Solution 6.2");
    }
    
    public override string? Answer_2 { get; }
}
