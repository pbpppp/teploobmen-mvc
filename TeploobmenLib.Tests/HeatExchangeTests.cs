using TeploobmenLib;
using Xunit;

namespace TeploobmenLib.Tests;

public class HeatExchangeTests
{
    private static InputModel Variant14() => new()
    {
        H0 = 4.0,
        TMaterialIn = 10.0,
        TGasIn = 700.0,
        Wg = 0.73,
        Cg = 1.08,
        Gm = 1.66,
        Cm = 1.49,
        AlphaV = 2430.0,
        D = 2.3
    };

    [Fact]
    public void Variant14_ReturnsExpectedOutletTemperatures()
    {
        var result = new TeploobmenLib().Calculate(Variant14());

        Assert.Equal(696.9, result.MaterialOut, 1);
        Assert.Equal(181.4, result.GasOut, 1);
        Assert.Equal(0.755, result.M, 3);
        Assert.Equal(12.33, result.Y0, 2);
        Assert.Equal(1699.0, result.HeatFluxKw, 0);
    }

    [Fact]
    public void Variant14_EnergyBalanceIsSatisfied()
    {
        var result = new TeploobmenLib().Calculate(Variant14());

        double materialHeat = result.Wm * (result.MaterialOut - result.Input.TMaterialIn);
        double gasHeat = result.WgFlow * (result.Input.TGasIn - result.GasOut);

        Assert.True(Math.Abs(materialHeat - gasHeat) < 1.0);
        Assert.Equal(materialHeat, result.HeatFluxKw, 3);
    }

    [Fact]
    public void Profiles_HaveBoundaryTemperatures()
    {
        var result = new TeploobmenLib().Calculate(Variant14());

        Assert.Equal(10.0, result.TMaterial[0], 6);
        Assert.Equal(700.0, result.TGas[^1], 6);
        Assert.Equal(9, result.Heights.Count);
        Assert.Equal(0.0, result.Heights[0], 6);
        Assert.Equal(4.0, result.Heights[^1], 6);
    }

    [Fact]
    public void MEqualsOne_GivesConstantTemperatureDifference()
    {
        var input = Variant14();
        double area = Math.PI * input.D * input.D / 4.0;
        input.Gm = input.Wg * area * input.Cg / input.Cm;

        var result = new TeploobmenLib().Calculate(input);

        Assert.Equal(1.0, result.M, 9);
        double first = result.DeltaT[0];
        Assert.All(result.DeltaT, value => Assert.Equal(first, value, 6));
    }

    [Fact]
    public void MGreaterThanOne_GasCoolsToMaterialInlet()
    {
        var input = Variant14();
        input.Gm = 3.0;

        var result = new TeploobmenLib().Calculate(input);

        Assert.True(result.M > 1.0);
        Assert.InRange(result.GasOut, 10.0, 25.0);
        Assert.InRange(result.MaterialOut, 10.0, 700.0);
    }

    [Fact]
    public void Calculate_InvalidHeight_Throws()
    {
        var input = Variant14();
        input.H0 = 0.0;

        Assert.Throws<ArgumentException>(() => new TeploobmenLib().Calculate(input));
    }

    [Fact]
    public void Calculate_PreservesInputAndResultFlag()
    {
        var input = Variant14();
        var result = new TeploobmenLib().Calculate(input);

        Assert.Same(input, result.Input);
        Assert.True(result.HasResult);
        Assert.NotNull(result.Note);
    }
}
