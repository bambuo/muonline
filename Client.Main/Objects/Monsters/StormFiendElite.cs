using Client.Main.Content;
using Client.Main.MathTypes;
using System.Numerics;
using GameTime = Microsoft.Xna.Framework.GameTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Main.Objects.Monsters
{
    public class StormFiendElite : MonsterObject
    {
        public StormFiendElite()
        {
            RenderShadow = true;
        }

        public override async Task Load()
        {
            Model = await BMDLoader.Instance.Prepare($"Monster/Monster437.bmd");
            await base.Load();
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
    }
}
