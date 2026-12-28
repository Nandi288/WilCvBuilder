using WilCvBuilder.Web.Services;

namespace WilCvBuilder.Tests;

public class SkillParserTests
{
    [Fact]
    public void Parse_TrimsItemsAndDropsEmptyEntries()
    {
        // Arrange
        var input = "C# ,  SQL,, React ,";

        // Act
        var result = SkillParser.Parse(input);

        // Assert
        Assert.Equal(new[] { "C#", "SQL", "React" }, result);
    }

    [Fact]
    public void Parse_RemoveDuplicatesIgnoringCase()
    {
        //Arrange
        var input = "c# , C# , SQL";

        //Act
        var result = SkillParser.Parse(input);

        //Assert
        Assert.Equal(2, result.Count);
    }
}