public class BothProbabilityStrategy : IProbabilityStrategy
{
    public string Type => "Both";

    public decimal Calculate(decimal first, decimal second)
    {
        return first + second - (first * second);
    }
}