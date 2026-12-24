using System.IO;

namespace Client.Data.BMD
{
    public class BMDTextureMesh
    {
        public BMDTextureVertex[] Vertices { get; set; } = [];
        public BMDTextureNormal[] Normals { get; set; } = [];
        public BMDTexCoord[] TexCoords { get; set; } = [];
        public BMDTriangle[] Triangles { get; set; } = [];
        public short Texture { get; set; } = 0;
        public string TexturePath { get; set; } = string.Empty;

        // 从 JSON 配置读取的自定义混合模式。
        public string? BlendingMode { get; set; }
    }
}
