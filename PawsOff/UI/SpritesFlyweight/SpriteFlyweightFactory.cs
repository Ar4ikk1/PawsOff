using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;

namespace PawsOff.UI.TexturesFlyweight;

public class SpriteFlyweightFactory
{
    private readonly ContentManager _contentManager;
    private readonly Dictionary<string, ISpriteFlyweight> _flyweights = new();

    public SpriteFlyweightFactory(ContentManager contentManager)
    {
        _contentManager = contentManager;
    }

    public ISpriteFlyweight GetFlyweight(string assetKey)
    {
        if (!_flyweights.ContainsKey(assetKey))
        {
            var texture = _contentManager.Load<Texture2D>(assetKey);
            _flyweights[assetKey] = new SharedSpriteFlyweight(texture);
        }

        return _flyweights[assetKey];
    }

    public void PreloadTextures(string[] assetKeys)
    {
        foreach (var key in assetKeys) GetFlyweight(key);
    }
}