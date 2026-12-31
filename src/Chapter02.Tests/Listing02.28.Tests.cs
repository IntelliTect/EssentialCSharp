
namespace AddisonWesley.Michaelis.EssentialCSharp.Chapter02.Listing02_28.Tests;

[TestClass]
public class ProgramTests
{
    [TestMethod]
    public void Main_IntegerOverFlow_ExceptionThrown()
    {
        Assert.ThrowsExactly<System.OverflowException>(() =>
            IntelliTect.TestTools.Console.ConsoleAssert.Execute("", Program.Main));
    }
}
