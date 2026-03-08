public class CombinedProbabilityStrategy : IProbabilityStrategy
{
    public string Type => "CombinedWith";
    public decimal Calculate(decimal first, decimal second)
    {
        return (first * second);
    }
}