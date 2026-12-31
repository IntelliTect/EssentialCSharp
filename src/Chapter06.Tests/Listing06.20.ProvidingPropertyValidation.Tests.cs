
namespace AddisonWesley.Michaelis.EssentialCSharp.Chapter06.Listing06_20.Tests;

[TestClass]
public class ProgramTests
{
    [TestMethod]
    public void Initialize_NullForFirstName_ThrowsArgumentNullException()
    {
        Employee employee = new();
        // Null-forgiving operator used with null for testing.
        Assert.ThrowsExactly<ArgumentNullException>(
            () => employee.Initialize(null!, "Montoya"));
    }
    
    [TestMethod]
    public void Initialize_NullForLastName_ThrowsArgumentNullException()
    {
        Employee employee = new();
        // Null-forgiving operator used with null for testing.
        Assert.ThrowsExactly<ArgumentNullException>(
            () => employee.Initialize("Inigo", null!));
    }
    
    [TestMethod]
    public void Initialize_FirstNameWithTrailingNewLine_FirstNameTrimmed()
    {
        Employee employee = new();
        employee.Initialize("Inigo\n", "Montoya");
        
        Assert.AreEqual("Inigo", employee.FirstName);
    }
    
    [TestMethod]
    public void Initialize_LastNameWithTrailingNewLine_LastNameTrimmed()
    {
        Employee employee = new();
        employee.Initialize("Inigo", "Montoya\n");
        
        Assert.AreEqual("Montoya", employee.LastName);
    }
    
    [TestMethod]
    public void Initialize_BlankForFirstName_ThrowsArgumentException()
    {
        Employee employee = new();
        Assert.ThrowsExactly<ArgumentException>(
            () => employee.Initialize("", "Montoya"));
    }
    
    [TestMethod]
    public void Initialize_BlankForLastName_ThrowsArgumentException()
    {
        Employee employee = new();
        Assert.ThrowsExactly<ArgumentException>(
            () => employee.Initialize("Inigo", ""));
    }
}
