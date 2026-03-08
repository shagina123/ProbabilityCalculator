public interface IProbabilityStrategy
{
    string Type { get; }
    decimal Calculate(decimal first, decimal second);
}