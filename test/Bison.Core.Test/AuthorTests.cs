namespace Bison.Core.Test;
using Models;

public class AuthorTests
{
    [Fact]
    public void Level_Is_Bronze_At_10XP()
    {
        // set up the thing you're testing
        var author = new Author { XP = 10 };

        // do the thing
        var level = author.Level;

        // check the result is what you expect
        Assert.Equal("bronze spotter", level);
    }
    // [Theory]
    // [InlineData(0, "newbie")]
    // [InlineData(10, "bronze spotter")]
    // public void Level_Matches_XP(int xp, string expected)
    // {
    //     // Arrange / Act / Assert, using xp and expected instead of fixed values
    // }   
}