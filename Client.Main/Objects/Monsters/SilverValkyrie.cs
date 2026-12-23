using Client.Main.Content;
using Client.Main.Controllers;
using Client.Main.Models;
using Client.Main.MathTypes;
using System.Numerics;
using System.Threading.Tasks;

namespace Client.Main.Objects.Monsters
{
    [NpcInfo(52, "Silver Valkyrie")]
    public class SilverValkyrie : Valkyrie // Inherits from Valkyrie
    {
        public SilverValkyrie()
        {
            Scale = 1.4f; // Set according to C++ Setting_Monster
        }
        // Sounds are inherited from Valkyrie
    }
}