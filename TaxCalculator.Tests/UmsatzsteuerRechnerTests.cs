using AwesomeAssertions;

namespace TaxCalculator.Tests;

public class UmsatzsteuerRechnerTests
{
    [Theory]
    [InlineData(1, UmsatzsteuersatzTyp.Null, 1)]
    [InlineData(1, UmsatzsteuersatzTyp.Ermaessigt, 1.07)]
    [InlineData(1, UmsatzsteuersatzTyp.Regel, 1.19)]
    public async Task BerechneBrutto_should_calculate_the_brutto_figure_based_on_nett_and_tax_rate(
        double netto,
        UmsatzsteuersatzTyp steuersatz,
        double expectedBrutto
    )
    {
        var provider = new RemoteSteuersatzProvider();
        var rechner = new UmsatzsteuerRechner(provider);

        (await rechner.BerechneBruttoAsync(netto, steuersatz)).Should().Be(expectedBrutto);
    }

    [Fact]
    public async Task BerechneBrutto_should_throw_argument_out_of_range_exception_if_netto_negative()
    {
        var provider = new RemoteSteuersatzProvider();
        var rechner = new UmsatzsteuerRechner(provider);

        var action = async () => await rechner.BerechneBruttoAsync(-1, UmsatzsteuersatzTyp.Regel);

        await action.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }
}
