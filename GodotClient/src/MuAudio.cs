// GodotClient/src/MuAudio.cs
// Audio pipeline for the Godot client. The original MU layout is plain
// files: Data/Music/*.mp3 for the BGM and Data/Sound/*.wav for effects —
// this data set carries neither, so every entry point degrades gracefully
// (a log line, no crash). MP3 loads through Godot's native decoder; WAV is
// decoded by the small RIFF/PCM reader below into an AudioStreamWav.

using System.IO;
using System.Collections.Generic;
using Godot;

namespace MuGodotClient
{
    public static class MuAudio
    {
        private const int SfxVoiceCount = 8;
        private static AudioStreamPlayer _bgm;
        private static readonly List<AudioStreamPlayer> _sfxPlayers = new(SfxVoiceCount);
        private static readonly Dictionary<string, AudioStreamWav> _wavCache = new(System.StringComparer.OrdinalIgnoreCase);
        private static int _nextSfxVoice;
        private static Node _host;

        public static void Init(Node host)
        {
            _host = host;
            _bgm = new AudioStreamPlayer { Bus = "Master" };
            host.AddChild(_bgm);
            _sfxPlayers.Clear();
            for (int i = 0; i < SfxVoiceCount; i++)
            {
                var player = new AudioStreamPlayer { Bus = "Master", Name = $"SfxVoice{i}" };
                host.AddChild(player);
                _sfxPlayers.Add(player);
            }
            _nextSfxVoice = 0;
        }

        /// <summary>Starts (or switches) the background music; loops forever.</summary>
        public static void PlayBgm(string path)
        {
            if (!EnsurePlayer(ref _bgm))
                return;
            if (!File.Exists(path))
            {
                GD.Print($"audio: bgm missing, skipped ({Path.GetFileName(path)})");
                return;
            }

            var stream = LoadMp3(path);
            if (stream == null)
            {
                GD.PrintErr($"audio: bgm failed to decode ({path})");
                return;
            }
            stream.Loop = true;
            _bgm.Stream = stream;
            _bgm.VolumeDb = -6f;
            _bgm.Play();
            GD.Print($"audio: bgm playing ({Path.GetFileName(path)})");
        }

        /// <summary>播放一次性音效，使用多声道池避免挥砍声与命中声互相截断。</summary>
        public static void PlaySfx(string path, float volumeDb = -3f)
        {
            if (!File.Exists(path) || _host == null || !GodotObject.IsInstanceValid(_host))
                return;

            if (!_wavCache.TryGetValue(path, out AudioStreamWav stream))
            {
                stream = LoadWav(path);
                if (stream == null)
                {
                    GD.Print($"audio: sfx skipped ({Path.GetFileName(path)})");
                    return;
                }
                _wavCache[path] = stream;
            }

            var player = SelectSfxVoice();
            if (player == null)
                return;
            player.Stream = stream;
            player.VolumeDb = volumeDb;
            player.Play();
        }

        private static AudioStreamPlayer SelectSfxVoice()
        {
            if (_sfxPlayers.Count == 0)
                return null;
            for (int i = 0; i < _sfxPlayers.Count; i++)
            {
                int index = (_nextSfxVoice + i) % _sfxPlayers.Count;
                var candidate = _sfxPlayers[index];
                if (!GodotObject.IsInstanceValid(candidate))
                    continue;
                if (!candidate.Playing)
                {
                    _nextSfxVoice = (index + 1) % _sfxPlayers.Count;
                    return candidate;
                }
            }
            var fallback = _sfxPlayers[_nextSfxVoice % _sfxPlayers.Count];
            _nextSfxVoice = (_nextSfxVoice + 1) % _sfxPlayers.Count;
            return GodotObject.IsInstanceValid(fallback) ? fallback : null;
        }

        private static bool EnsurePlayer(ref AudioStreamPlayer player)
        {
            if (player != null && GodotObject.IsInstanceValid(player))
                return true;
            if (_host == null || !GodotObject.IsInstanceValid(_host))
                return false;
            player = new AudioStreamPlayer();
            _host.AddChild(player);
            return true;
        }

        private static AudioStreamMP3 LoadMp3(string path)
        {
            try
            {
                using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
                var bytes = file.GetBuffer((long)file.GetLength());
                return AudioStreamMP3.LoadFromBuffer(bytes);
            }
            catch (System.Exception ex)
            {
                GD.PrintErr($"audio: mp3 load error: {ex.Message}");
                return null;
            }
        }

        /// <summary>Minimal RIFF/WAVE reader: PCM 8/16-bit, mono or stereo.</summary>
        private static AudioStreamWav LoadWav(string path)
        {
            try
            {
                var data = File.ReadAllBytes(path);
                if (data.Length < 44 || data[0] != 'R' || data[1] != 'I' || data[2] != 'F' || data[3] != 'F')
                    return null;

                int channels = 1, sampleRate = 22050, bits = 16;
                byte[] pcm = null;
                int pos = 12;
                while (pos + 8 <= data.Length)
                {
                    string chunk = System.Text.Encoding.ASCII.GetString(data, pos, 4);
                    int size = data[pos + 4] | (data[pos + 5] << 8) | (data[pos + 6] << 16) | (data[pos + 7] << 24);
                    int body = pos + 8;
                    if (chunk == "fmt ")
                    {
                        channels = data[body + 2] | (data[body + 3] << 8);
                        sampleRate = data[body + 4] | (data[body + 5] << 8) | (data[body + 6] << 16) | (data[body + 7] << 24);
                        bits = data[body + 14] | (data[body + 15] << 8);
                    }
                    else if (chunk == "data")
                    {
                        pcm = data[body..System.Math.Min(body + size, data.Length)];
                        break;
                    }
                    pos = body + size + (size & 1);
                }
                if (pcm == null || bits is not (8 or 16) || channels is not (1 or 2))
                    return null;

                // AudioStreamWav wants 16-bit samples; expand 8-bit unsigned.
                byte[] samples = bits == 16 ? pcm : Expand8To16(pcm);
                return new AudioStreamWav
                {
                    Data = samples,
                    Format = AudioStreamWav.FormatEnum.Format16Bits,
                    MixRate = sampleRate,
                    Stereo = channels == 2,
                };
            }
            catch (System.Exception ex)
            {
                GD.PrintErr($"audio: wav load error: {ex.Message}");
                return null;
            }
        }

        private static byte[] Expand8To16(byte[] pcm)
        {
            var result = new byte[pcm.Length * 2];
            for (int i = 0; i < pcm.Length; i++)
            {
                short value = (short)((pcm[i] - 128) << 8);
                result[i * 2] = (byte)value;
                result[i * 2 + 1] = (byte)(value >> 8);
            }
            return result;
        }
    }
}
