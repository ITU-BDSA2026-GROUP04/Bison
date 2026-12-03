using Microsoft.AspNetCore.Identity;

namespace Models;
public class Author : IdentityUser<int>
{
    //public int Id { get; set; } // Doesn't need as IdentityUser already has 'Id'
    //public string Name { get; set; } // IdentityUser already has 'UserName'
    //public string Email { get; set; } // IdentityUser already has 'Email'

    public ICollection<Post> Posts { get; set; } = new List<Post>();

    public int XP {get; set;}  //Maybe XP = 0? - Jón

    public string Level => XP switch
    {
        >= 150 => "PrOrnithologist",
        >= 100 => "Twitcher",
        >= 50  => "Birder",
        >= 20  => "Yabow",
        _      => "New Birdie"
    };

    // How much XP you need to reach the NEXT level.
    public int NextLevelXP => XP switch
    {
        >= 100 => 150,
        >= 50 => 100,
        >= 20 => 50,
        _     => 20
    };
}
