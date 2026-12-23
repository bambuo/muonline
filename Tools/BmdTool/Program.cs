using System.Numerics;
using System.Text;
using Client.Data;
using Client.Data.BMD;

namespace BmdTool;

/// <summary>
/// BMD asset pipeline helper: LEA decrypt to plaintext BMD, re-encrypt,
/// and structure inspection. Plaintext BMD keeps the game payload layout
/// but uses a version byte that skips decryption (neither 12 nor 15),
/// so external tools (Blender importer/exporter) can operate on it
/// without implementing LEA.
/// </summary>
public static class Program
{
    private const byte PLAINTEXT_VERSION = 13;
    private const byte ENCRYPTED_VERSION = 15;

    public static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: BmdTool <decrypt|encrypt|info> <file> [outfile]");
            return 1;
        }

        try
        {
            switch (args[0].ToLowerInvariant())
            {
                case "decrypt":
                    if (args.Length < 3)
                    {
                        Console.Error.WriteLine("decrypt needs an outfile argument");
                        return 1;
                    }
                    DecryptFile(args[1], args[2]);
                    return 0;
                case "encrypt":
                    if (args.Length < 3)
                    {
                        Console.Error.WriteLine("encrypt needs an outfile argument");
                        return 1;
                    }
                    EncryptFile(args[1], args[2]);
                    return 0;
                case "info":
                    PrintInfo(args[1]);
                    return 0;
                case "bindpose":
                    PrintBindPose(args[1]);
                    return 0;
                default:
                    Console.Error.WriteLine($"unknown command: {args[0]}");
                    return 1;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"error: {ex.Message}");
            return 1;
        }
    }

    private static byte[] ReadAndValidate(string path)
    {
        var buffer = File.ReadAllBytes(path);
        if (buffer.Length < 8 || Encoding.ASCII.GetString(buffer, 0, 3) != "BMD")
            throw new InvalidDataException($"not a BMD file: {path}");
        return buffer;
    }

    private static void DecryptFile(string inPath, string outPath)
    {
        var buffer = ReadAndValidate(inPath);
        if (buffer[3] != ENCRYPTED_VERSION)
            throw new NotSupportedException($"expected version {ENCRYPTED_VERSION}, got {buffer[3]}");

        var size = BitConverter.ToInt32(buffer, 4);
        var enc = new byte[size];
        Array.Copy(buffer, 8, enc, 0, size);

        var dec = LEACrypto.Decrypt(enc);

        var plain = new byte[4 + size];
        plain[0] = (byte)'B';
        plain[1] = (byte)'M';
        plain[2] = (byte)'D';
        plain[3] = PLAINTEXT_VERSION;
        Array.Copy(dec, 0, plain, 4, size);
        File.WriteAllBytes(outPath, plain);
        Console.WriteLine($"decrypted {inPath} -> {outPath} ({plain.Length} bytes plain)");
    }

    private static void EncryptFile(string inPath, string outPath)
    {
        var buffer = ReadAndValidate(inPath);
        if (buffer[3] != PLAINTEXT_VERSION)
            throw new NotSupportedException($"expected plaintext version {PLAINTEXT_VERSION}, got {buffer[3]}");

        var payload = new byte[buffer.Length - 4];
        Array.Copy(buffer, 4, payload, 0, payload.Length);

        var enc = LEACrypto.Encrypt(payload);

        var outBuf = new byte[8 + enc.Length];
        outBuf[0] = (byte)'B';
        outBuf[1] = (byte)'M';
        outBuf[2] = (byte)'D';
        outBuf[3] = ENCRYPTED_VERSION;
        Array.Copy(BitConverter.GetBytes(enc.Length), 0, outBuf, 4, 4);
        Array.Copy(enc, 0, outBuf, 8, enc.Length);
        File.WriteAllBytes(outPath, outBuf);
        Console.WriteLine($"encrypted {inPath} -> {outPath} ({outBuf.Length} bytes)");
    }

    /// <summary>
    /// Replicates ModelObject.GenerateBoneMatrix for action 0 frame 0 and
    /// applies the game's skinning math (Vector3.Transform(vertex,
    /// world[bone])) — this is the authoritative bind-pose ground truth
    /// the Blender importer has to reproduce.
    /// </summary>
    private static void PrintBindPose(string path)
    {
        var bmd = new BMDReader().Load(path).GetAwaiter().GetResult();

        var world = new Matrix4x4[bmd.Bones.Length];
        for (var i = 0; i < bmd.Bones.Length; i++)
        {
            var bone = bmd.Bones[i];
            if (ReferenceEquals(bone, BMDTextureBone.Dummy) || bone.Matrixes == null ||
                bone.Matrixes.Length == 0 || bmd.Actions.Length == 0)
            {
                world[i] = Matrix4x4.Identity;
                continue;
            }

            var bm = bone.Matrixes[0];
            if (bm.Position == null || bm.Quaternion == null ||
                bm.Position.Length == 0 || bm.Quaternion.Length == 0)
            {
                world[i] = Matrix4x4.Identity;
                continue;
            }

            var local = Matrix4x4.CreateFromQuaternion(bm.Quaternion[0]);
            local.Translation = bm.Position[0];
            world[i] = bone.Parent >= 0 && bone.Parent < i
                ? local * world[bone.Parent]
                : local;
        }

        var sb = new StringBuilder();
        sb.AppendLine("{");
        sb.AppendLine("  \"bones\": [");
        for (var i = 0; i < bmd.Bones.Length; i++)
        {
            var t = world[i].Translation;
            var name = ReferenceEquals(bmd.Bones[i], BMDTextureBone.Dummy)
                ? "Dummy" : bmd.Bones[i].Name;
            sb.AppendLine($"    {{ \"index\": {i}, \"name\": \"{name}\", \"pos\": [{t.X:R}, {t.Y:R}, {t.Z:R}] }}{(i + 1 < bmd.Bones.Length ? "," : "")}");
        }
        sb.AppendLine("  ],");

        var minV = new Vector3(float.MaxValue);
        var maxV = new Vector3(float.MinValue);
        sb.AppendLine("  \"meshes\": [");
        for (var m = 0; m < bmd.Meshes.Length; m++)
        {
            var mesh = bmd.Meshes[m];
            var samples = new List<string>();
            var take = Math.Min(mesh.Vertices.Length, 24);
            for (var v = 0; v < mesh.Vertices.Length; v++)
            {
                var vert = mesh.Vertices[v];
                var node = vert.Node;
                var w = node >= 0 && node < world.Length ? world[node] : Matrix4x4.Identity;
                var p = Vector3.Transform(vert.Position, w);
                minV = Vector3.Min(minV, p);
                maxV = Vector3.Max(maxV, p);
                if (v < take)
                    samples.Add($"[{p.X:R}, {p.Y:R}, {p.Z:R}]");
            }
            sb.AppendLine($"    {{ \"index\": {m}, \"sampleVertices\": [{string.Join(", ", samples)}] }}{(m + 1 < bmd.Meshes.Length ? "," : "")}");
        }
        sb.AppendLine("  ],");
        sb.AppendLine($"  \"vertexBounds\": {{ \"min\": [{minV.X:R}, {minV.Y:R}, {minV.Z:R}], \"max\": [{maxV.X:R}, {maxV.Y:R}, {maxV.Z:R}] }}");
        sb.AppendLine("}");
        Console.Write(sb.ToString());
    }

    private static void PrintInfo(string path)
    {
        var bmd = new BMDReader().Load(path).GetAwaiter().GetResult();

        var sb = new StringBuilder();
        sb.AppendLine("{");
        sb.AppendLine($"  \"version\": {bmd.Version},");
        sb.AppendLine($"  \"name\": \"{bmd.Name}\",");
        sb.AppendLine($"  \"meshCount\": {bmd.Meshes.Length},");
        sb.AppendLine($"  \"boneCount\": {bmd.Bones.Length},");
        sb.AppendLine($"  \"actionCount\": {bmd.Actions.Length},");

        sb.AppendLine("  \"actions\": [");
        for (var i = 0; i < bmd.Actions.Length; i++)
        {
            var a = bmd.Actions[i];
            var comma = i + 1 < bmd.Actions.Length ? "," : "";
            sb.AppendLine($"    {{ \"index\": {i}, \"numKeys\": {a.NumAnimationKeys}, \"lockPositions\": {a.LockPositions.ToString().ToLowerInvariant()} }}{comma}");
        }
        sb.AppendLine("  ],");

        sb.AppendLine("  \"bones\": [");
        for (var i = 0; i < bmd.Bones.Length; i++)
        {
            var b = bmd.Bones[i];
            var isDummy = ReferenceEquals(b, BMDTextureBone.Dummy);
            var name = isDummy ? "Dummy" : b.Name;
            var parent = isDummy ? -1 : b.Parent;
            var comma = i + 1 < bmd.Bones.Length ? "," : "";
            sb.AppendLine($"    {{ \"index\": {i}, \"name\": \"{name}\", \"parent\": {parent} }}{comma}");
        }
        sb.AppendLine("  ],");

        sb.AppendLine("  \"meshes\": [");
        for (var i = 0; i < bmd.Meshes.Length; i++)
        {
            var m = bmd.Meshes[i];
            var comma = i + 1 < bmd.Meshes.Length ? "," : "";
            sb.AppendLine($"    {{ \"index\": {i}, \"texture\": {m.Texture}, \"numVertices\": {m.Vertices.Length}, \"numNormals\": {m.Normals.Length}, \"numTexCoords\": {m.TexCoords.Length}, \"numTriangles\": {m.Triangles.Length}, \"texturePath\": \"{m.TexturePath}\" }}{comma}");
        }
        sb.AppendLine("  ]");
        sb.AppendLine("}");
        Console.Write(sb.ToString());
    }
}