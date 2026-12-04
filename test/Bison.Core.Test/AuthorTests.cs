namespace Bison.Core.Test;
using Models;

public class AuthorTests
{
    [Fact]
    public void New_Author_Starts_As_Newbie()
    {
        // Arrange
        var author = new Author();

        // Act
        var level = author.Level;

        // Assert
        Assert.Equal(0, author.XP);
        Assert.Equal("newbie", level);
    }

    // Checks the level right below and right at each boundary
    [Theory]
    [InlineData(0, "newbie")]
    [InlineData(9, "newbie")]
    [InlineData(10, "bronze spotter")]
    [InlineData(49, "bronze spotter")]
    [InlineData(50, "silver sharer")]
    [InlineData(99, "silver sharer")]
    [InlineData(100, "gold observer")]
    public void Level_Matches_XP(int xp, string expected)
    {
        // Arrange
        var author = new Author { XP = xp };

        // Act
        var level = author.Level;

        // Assert
        Assert.Equal(expected, level);
    }

}
