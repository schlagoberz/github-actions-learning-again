using AwesomeAssertions;

namespace TaxCalculator.Tests;

public class UmsatzsteuerRechnerTests
{
    [Theory]
    [InlineData(1, Umsatzsteuersatz.Null, 1)]
    [InlineData(1, Umsatzsteuersatz.Ermaessigt, 1.07)]
    [InlineData(1, Umsatzsteuersatz.Regel, 1.19)]
    public void BerechneBrutto_should_calculate_the_brutto_figure_based_on_nett_and_tax_rate(
        double netto,
        Umsatzsteuersatz steuersatz,
        double expectedBrutto
    )
    {
        UmsatzsteuerRechner.BerechneBrutto(netto, steuersatz).Should().Be(expectedBrutto);
    }

    [Fact]
    public void BerechneBrutto_should_throw_argument_out_of_range_exception_if_netto_negative()
    {
        var action = () => UmsatzsteuerRechner.BerechneBrutto(-1, Umsatzsteuersatz.Regel);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }
}
