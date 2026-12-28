using System.ComponentModel.DataAnnotations;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Tests;

public class ProfileSlugValidationTests
{
    // IsSlugValid helper goes here
    private static bool IsSlugValid(string? slug)
    {
        var model = new ProfileViewModel { Slug = slug };
        var context = new ValidationContext(model) { MemberName = nameof(ProfileViewModel.Slug) };
        return Validator.TryValidateProperty(model.Slug, context, new List<ValidationResult>());
    }

    // your tests go here
    [Theory]
    [InlineData("nandi-test")]
    [InlineData("abc123")]
    public void Slug_AcceptsLowercaseDigitsAndHyphens(string slug)
    {
        //Assert
        Assert.True(IsSlugValid(slug));

    }

    [Theory]
    [InlineData("Nandi-Test")]
    [InlineData("nandi test")]
    [InlineData("nandi_test")]
    public void Slug_RejectsBadValues(string slug)
    {
        // Assert
        Assert.False(IsSlugValid(slug));
    }

    [Fact]
    public void Slug_RejectsMoreThan40Characters()
    {
        // Arrange
        var slug = new string('a', 41);

        // Act & Assert
        Assert.False(IsSlugValid(slug));
    }
}