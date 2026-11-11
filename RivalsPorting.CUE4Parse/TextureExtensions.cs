using CUE4Parse_Conversion.Options;
using CUE4Parse_Conversion.Textures;
using CUE4Parse.UE4.Assets.Exports.Texture;

namespace RivalsPorting.CUE4Parse.Extensions;

/// <summary>UI-friendly decode helpers after CUE4Parse moved texture decode behind <see cref="ExportOptions"/>.</summary>
public static class TextureExtensions
{
    extension(UTexture texture)
    {
        public CTexture? Decode(ExportOptions? options = null)
            => TextureDecoder.Decode(texture, options ?? new ExportOptions());

        public CTexture? Decode(int maxMipSize, ExportOptions? options = null)
            => TextureDecoder.Decode(texture, maxMipSize, options ?? new ExportOptions());

        public CTexture? Decode(FTexture2DMipMap mip, ExportOptions? options = null)
        {
            var opts = options ?? new ExportOptions();
            var mips = texture.PlatformData.Mips;
            for (var i = 0; i < mips.Length; i++)
            {
                if (ReferenceEquals(mips[i], mip))
                    return texture.DecodeMip(i, opts);
            }

            for (var i = 0; i < mips.Length; i++)
            {
                var candidate = mips[i];
                if (candidate.SizeX == mip.SizeX && candidate.SizeY == mip.SizeY && mips[i].EnsureValidBulkData(texture.MipDataProvider, i))
                    return texture.DecodeMip(i, opts);
            }

            return texture.Decode(opts);
        }
    }

    extension(UTexture2DArray texture)
    {
        public CTexture[]? DecodeTextureArray(FTexture2DMipMap? mip = null, ExportOptions? options = null)
        {
            var opts = options ?? new ExportOptions();
            return mip != null ? texture.DecodeTextureArray(mip, opts) : texture.DecodeTextureArray(opts);
        }
    }
}
