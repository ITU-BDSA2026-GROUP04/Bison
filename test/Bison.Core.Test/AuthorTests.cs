namespace Bison.Core.Test;
using Models;

public class AuthorTests
{
    [Fact]
    public void New_Author_Starts_As_New_Birdie()
    {
        // Arrange
        var author = new Author();

        // Act
        var level = author.Level;

        // Assert
        Assert.Equal(0, author.XP);
        Assert.Equal("New Birdie", level);
    }

    // Checks the level right below and right at each boundary
    [Theory]
    [InlineData(0, "New Birdie")]
    [InlineData(19, "New Birdie")]
    [InlineData(20, "Yabow")]
    [InlineData(49, "Yabow")]
    [InlineData(50, "Birder")]
    [InlineData(99, "Birder")]
    [InlineData(100, "Twitcher")]
    [InlineData(149, "Twitcher")]
    [InlineData(150, "PrOrnithologist")]
    public void Level_Matches_XP(int xp, string expected)
    {
        // Arrange
        var author = new Author { XP = xp };

        // Act
        var level = author.Level;

        // Assert
        Assert.Equal(expected, level);
    }
    
    // How much XP is needed for the next level
    [Theory]
    [InlineData(0, 20)]
    [InlineData(19, 20)]
    [InlineData(20, 50)]
    [InlineData(49, 50)]
    [InlineData(50, 100)]
    [InlineData(99, 100)]
    [InlineData(100, 150)]
    [InlineData(149, 150)]
    public void NextLevelXP_Matches_XP(int xp, int expected)
    {
        // Arrange
        var author = new Author { XP = xp };

        // Act
        var next = author.NextLevelXP;

        // Assert
        Assert.Equal(expected, next);
    }
}
