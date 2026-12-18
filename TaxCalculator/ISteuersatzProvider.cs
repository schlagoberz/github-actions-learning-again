namespace TaxCalculator;

public interface ISteuersatzProvider
{
    Task<double> GetUmsatzsteuersatzAsync(UmsatzsteuersatzTyp typ);
}
