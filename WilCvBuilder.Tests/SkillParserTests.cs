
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

    [Fact]
    public void Parse_ReturnsEmptyListForNull()
    {
        //Act
        var result = SkillParser.Parse(null);

        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Parse_CapsAtThirtyEntries()
    {
        //Arrange
        var fortySkills = string.Join(",", Enumerable.Range(1, 40).Select(i => "Skill" + i));

        //Act
        var result = SkillParser.Parse(fortySkills);

        //Assert
        Assert.Equal(30, result.Count);
    }
}