public class Real
{
    private const decimal DolarRate = 5.56m;
    private const decimal EuroRate = 6.09m;
    private const decimal EuroToDolarRate = 0.91m;

    public decimal RealToDolar(decimal amount) => amount / DolarRate;

    public decimal DolarToReal(decimal amount) => amount * DolarRate;

    public decimal RealToEuro(decimal amount) => amount / EuroRate;

    public decimal EuroToReal(decimal amount) => amount * EuroRate;

    public decimal DolarToEuro(decimal amount) => amount * EuroToDolarRate;

    public decimal EuroToDolar(decimal amount) => amount / EuroToDolarRate;
}