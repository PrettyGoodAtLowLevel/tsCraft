using OpenTK.Audio.OpenAL;

namespace OurCraft.Audio.Core
{
    //contains data on wav files
    public sealed class WavData
    {
        public byte[] Data = null!;
        public ALFormat Format;
        public int SampleRate;
        public int Channels;
        public int BytesPerSample;
    }

    //loads a wav file, found code online so its not my own, but I did modify it to fit my needs
    public static class WavLoader
    {
        public static WavData Load(string path)
        {
            using FileStream stream = File.OpenRead(path);
            using BinaryReader reader = new(stream);

            //riff
            string riff = new(reader.ReadChars(4));
            if (riff != "RIFF") throw new Exception($"Not a RIFF file. Found '{riff}'.");
            uint fileSize = reader.ReadUInt32();

            //wave
            string wave = new(reader.ReadChars(4));
            if (wave != "WAVE") throw new Exception($"Not a WAVE file. Found '{wave}'.");

            short channels = 0;
            int sampleRate = 0;
            short bitsPerSample = 0;
            short audioFormat = 0;
            byte[]? audioData = null;

            while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
            {
                string chunkId = new(reader.ReadChars(4));
                uint chunkSize = reader.ReadUInt32();
                long chunkDataStart = reader.BaseStream.Position;

                switch (chunkId)
                {
                    case "fmt ":
                        {
                            if (chunkSize < 16) throw new Exception($"Invalid fmt chunk size: {chunkSize}");

                            audioFormat = reader.ReadInt16();
                            channels = reader.ReadInt16();
                            sampleRate = reader.ReadInt32();
                            reader.ReadInt32(); //byte rate
                            reader.ReadInt16(); //block align
                            bitsPerSample = reader.ReadInt16();

                            if (audioFormat != 1)
                              throw new Exception($"Unsupported WAV format: {audioFormat}. " + "Only PCM WAV files are supported.");

                            //skip any additional fmt data
                            reader.BaseStream.Position = chunkDataStart + chunkSize;
                            break;
                        }

                    case "data":
                        {
                            if (chunkSize > int.MaxValue) throw new Exception("WAV data chunk is too large.");
                            audioData = reader.ReadBytes((int)chunkSize);
                            break;
                        }

                    default:
                        {
                            //ignore metadata/unknown chunks
                            reader.BaseStream.Position = chunkDataStart + chunkSize;
                            break;
                        }
                }

                //wav chunks are word aligned.
                if ((chunkSize & 1) != 0) reader.BaseStream.Position++;
            }

            if (audioData == null) throw new Exception("WAV file contains no data chunk.");
            if (channels != 1 && channels != 2) throw new Exception($"Unsupported channel count: {channels}. " + "Only mono and stereo WAV files are supported.");
            if (bitsPerSample != 8 && bitsPerSample != 16) throw new Exception($"Unsupported bit depth: {bitsPerSample}. " + "Only 8-bit and 16-bit WAV files are supported.");
            if (sampleRate <= 0) throw new Exception($"Invalid sample rate: {sampleRate}.");

            ALFormat format;
            if (channels == 1) format = bitsPerSample == 8 ? ALFormat.Mono8 : ALFormat.Mono16;       
            else format = bitsPerSample == 8 ? ALFormat.Stereo8 : ALFormat.Stereo16;
            
            return new WavData
            { Data = audioData, Format = format, SampleRate = sampleRate,
            Channels = channels, BytesPerSample = bitsPerSample / 8 };
        }
    }
}