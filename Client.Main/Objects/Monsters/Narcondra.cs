using Client.Main.Content;
using Client.Main.MathTypes;
using System.Numerics;
using GameTime = Microsoft.Xna.Framework.GameTime;
using System.Threading.Tasks;

namespace Client.Main.Objects.Monsters
{
    [NpcInfo(576, "Narcondra")]
    public class NarCondra : MonsterObject
    {
        public NarCondra()
        {
        }

        public override async Task Load()
        {
            Model = await BMDLoader.Instance.Prepare($"Monster/Monster217.bmd");
            await base.Load();
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            BlendMesh = 4;
        }
    }
}
