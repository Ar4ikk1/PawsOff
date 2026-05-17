using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;
using System.Collections.Generic;

namespace PawsOff.UI.TexturesFlyweight
{
    public class SpriteFlyweightFactory
    {
        private Dictionary<string, ISpriteFlyweight> _flyweights = new Dictionary<string, ISpriteFlyweight>();
        private ContentManager _contentManager;

        public SpriteFlyweightFactory(ContentManager contentManager)
        {
            _contentManager = contentManager;
        }

        public ISpriteFlyweight GetFlyweight(string assetKey)
        {
            if (!_flyweights.ContainsKey(assetKey))
            {
                Texture2D texture = _contentManager.Load<Texture2D>(assetKey);
                _flyweights[assetKey] = new SharedSpriteFlyweight(texture);
            }
            return _flyweights[assetKey];
        }

        public void PreloadTextures(string[] assetKeys)
        {
            foreach (var key in assetKeys)
            {
                GetFlyweight(key);
            }
        }
    }
}
