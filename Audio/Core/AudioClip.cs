using OpenTK.Audio.OpenAL;

namespace OurCraft.Audio.Core
{
    //what type of spatial audio settings we prefer
    public enum AudioMode { TwoD, ThreeD }

    //represents an audio clip in openAL
    public sealed class AudioClip : IDisposable
    {
        public int Buffer { get; }
        public float Length { get; }

        internal AudioClip(int buffer, float length)
        {
            Buffer = buffer;
            Length = length;
        }

        public void Dispose() => AL.DeleteBuffer(Buffer);
    }

    //represents basic audio spatial settings
    public struct AudioSpatialSettings
    {
        public float ReferenceDistance = 1.0f;
        public float MaxDistance = 128.0f;
        public float RolloffFactor = 4.0f;

        public AudioSpatialSettings() { }
    }

    //represents a played audio clip
    public sealed class AudioHandle
    {
        internal int Source { get; }

        internal AudioHandle(int source)
        {
            Source = source;
        }
    }
}
