public class ProbabilityService : IProbabilityService
{
    private readonly IEnumerable<IProbabilityStrategy> _strategies;

    public ProbabilityService(IEnumerable<IProbabilityStrategy> strategies)
    {
        _strategies = strategies;
    }

    public decimal CalculateProbability(decimal first, decimal second, string type)
    {
        var strategy = _strategies.FirstOrDefault(s => s.Type.Equals(type, StringComparison.OrdinalIgnoreCase));

        if (strategy == null)
            throw new ArgumentException("Invalid probability type");

        return strategy.Calculate(first, second);
    }
}