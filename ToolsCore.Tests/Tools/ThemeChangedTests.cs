using ToolsCore.Tools;

namespace ToolsCore.Tests.Tools;

/// <summary>
/// Farby, ktore si prvok vzal zo schemy sam (<see cref="FormUtils.WhenThemeChanged" />): nastavia sa znova po zmene schemy
/// za behu, len kym prvok existuje a ma handle.
/// </summary>
[STATestClass]
public class ThemeChangedTests
{
    [TestMethod]
    public void ZmenaSchemy_PrvokSHandle_NastaviFarbyZnova()
    {
        using var control = new Control();
        _ = control.Handle;
        var calls = 0;
        control.WhenThemeChanged(() => calls++);

        FormUtils.RefreshTheme();
        FormUtils.RefreshTheme();

        Assert.AreEqual(2, calls);
    }

    [TestMethod]
    public void ZmenaSchemy_PrvokBezHandle_Preskoci()
    {
        using var control = new Control();
        var calls = 0;
        control.WhenThemeChanged(() => calls++);

        FormUtils.RefreshTheme();

        Assert.AreEqual(0, calls, "farby si vezme az v Load");
    }

    [TestMethod]
    public void ZmenaSchemy_ZrusenyPrvok_UzNevola()
    {
        var control = new Control();
        _ = control.Handle;
        var calls = 0;
        control.WhenThemeChanged(() => calls++);
        control.Dispose();

        FormUtils.RefreshTheme();

        Assert.AreEqual(0, calls);
    }
}
