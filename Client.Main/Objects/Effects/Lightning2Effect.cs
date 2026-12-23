using Client.Main.MathTypes;
using System.Numerics;
using GameTime = Microsoft.Xna.Framework.GameTime;
using Microsoft.Xna.Framework.Graphics;

namespace Client.Main.Objects.Effects
{
    public class Lightning2Effect : SpriteObject
    {
        public override string TexturePath => $"Effect/lightning2.jpg";

        public Lightning2Effect()
        {
            BlendState = BlendState.Additive;
            LightEnabled = true;
            Light = Vector3.One;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
    }
}
