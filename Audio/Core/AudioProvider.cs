using OpenTK.Audio.OpenAL;
using OpenTK.Mathematics;

namespace OurCraft.Audio.Core
{
    //allows us to use openAL's spatial audio system using .wav files
    public static class AudioProvider
    {
        private static readonly List<int> activeSources = new();

        public static float MasterVolume { get; set; } = 1.0f;
        public static AudioSpatialSettings SpatialSettings { get; set; }

        private static ALDevice device;
        private static ALContext context;
        private static bool initialized;

        //initialze
        public static void Initialize()
        {
            if (initialized) return;

            //open default audio device.
            device = ALC.OpenDevice(null);
            if (device == ALDevice.Null) throw new Exception("Failed to open OpenAL audio device.");

            //create OpenAL context
            context = ALC.CreateContext(device, Array.Empty<int>());

            if (context == ALContext.Null)
            {
                ALC.CloseDevice(device);
                throw new Exception("Failed to create OpenAL context.");
            }

            //make context current.
            if (!ALC.MakeContextCurrent(context))
            {
                ALC.DestroyContext(context);
                ALC.CloseDevice(device);

                throw new Exception("Failed to make OpenAL context current.");
            }

            //basic OpenAL settings.
            AL.DistanceModel(ALDistanceModel.InverseDistance);

            //default listener.      
            initialized = true;
            SetListener(Vector3.Zero, -Vector3.UnitZ, Vector3.UnitY);
        }

        //loading audio
        public static AudioClip LoadWav(string path)
        {
            EnsureInitialized();
            WavData wav = WavLoader.Load(path);

            int buffer = AL.GenBuffer();
            AL.BufferData(buffer, wav.Format, wav.Data, wav.SampleRate);
            ALError error = AL.GetError();

            if (error != ALError.NoError)
            {
                AL.DeleteBuffer(buffer);
                throw new Exception($"Failed to upload audio buffer '{path}': {error}");
            }

            float length = (float)wav.Data.Length / (wav.SampleRate * wav.BytesPerSample * wav.Channels);
            return new AudioClip(buffer, length);
        }

        //play sound
        public static AudioHandle Play(AudioClip clip, AudioMode mode = AudioMode.TwoD, Vector3 position = default, float volume = 1.0f, float pitch = 1.0f, bool loop = false)
        {
            EnsureInitialized();
            int source = AL.GenSource();

            AL.Source(source, ALSourcei.Buffer, clip.Buffer);
            AL.Source(source, ALSourcef.Gain, volume * MasterVolume);
            AL.Source(source, ALSourcef.Pitch, pitch);
            AL.Source(source, ALSourceb.Looping, loop);

            //source is relative to the listener
            if (mode == AudioMode.TwoD)
            {
                AL.Source(source, ALSourceb.SourceRelative, true);
                AL.Source(source, ALSource3f.Position, 0.0f, 0.0f, 0.0f);
            }
            //source uses world-space coordinates
            else
            {
                AL.Source(source, ALSourceb.SourceRelative, false);
                AL.Source(source, ALSource3f.Position, position.X, position.Y, position.Z);

                //3D attenuation
                AL.Source(source, ALSourcef.ReferenceDistance, SpatialSettings.ReferenceDistance);
                AL.Source(source, ALSourcef.MaxDistance, SpatialSettings.MaxDistance);
                AL.Source(source, ALSourcef.RolloffFactor, SpatialSettings.RolloffFactor);
            }

            AL.SourcePlay(source);
            activeSources.Add(source);
            return new AudioHandle(source);
        }

        //stops a current audio from playing
        public static void StopSound(AudioHandle handle)
        {
            EnsureInitialized();
            if (handle == null) return;

            AL.SourceStop(handle.Source);
        }

        //pauses a current audio
        public static void Pause(AudioHandle handle)
        {
            EnsureInitialized();
            AL.SourcePause(handle.Source);
        }

        //unpausesa current audio
        public static void Resume(AudioHandle handle)
        {
            EnsureInitialized();
            AL.SourcePlay(handle.Source);
        }

        //checks if a clip is playing currently
        public static bool IsPlaying(AudioHandle handle)
        {
            EnsureInitialized();

            AL.GetSource(handle.Source, ALGetSourcei.SourceState, out int state);
            return (ALSourceState)state == ALSourceState.Playing;
        }

        //set source position
        public static void SetSourcePosition(AudioHandle handle, Vector3 position)
        {
            EnsureInitialized();
            AL.Source(handle.Source, ALSource3f.Position, position.X, position.Y, position.Z);
        }

        //set source volume
        public static void SetSourceVolume(AudioHandle handle, float vol)
        {
            EnsureInitialized();
            AL.Source(handle.Source, ALSourcef.Gain, vol * MasterVolume);
        }

        //set source pitch
        public static void SetSourcePitch(AudioHandle handle, float pitch)
        {
            EnsureInitialized();
            AL.Source(handle.Source, ALSourcef.Pitch, pitch);
        }

        //set audio listener
        public static void SetListener(Vector3 position, Vector3 forward, Vector3 up)
        {
            EnsureInitialized();
            AL.Listener(ALListener3f.Position, position.X, position.Y, position.Z);

            float[] orientation = [forward.X, forward.Y, forward.Z, up.X, up.Y, up.Z];
            AL.Listener(ALListenerfv.Orientation, orientation);
        }

        //updates all audio
        public static void Update()
        {
            EnsureInitialized();

            for (int i = activeSources.Count - 1; i >= 0; i--)
            {
                int source = activeSources[i];
                AL.GetSource(source, ALGetSourcei.SourceState, out int state);

                if ((ALSourceState)state == ALSourceState.Stopped)
                {
                    AL.DeleteSource(source);
                    activeSources.RemoveAt(i);
                }
            }
        }

        //delete
        public static void Dispose()
        {
            if (!initialized) return;

            //delete all active sources.
            foreach (int source in activeSources) AL.DeleteSource(source);
            activeSources.Clear();

            //release OpenAL context.
            ALC.MakeContextCurrent(ALContext.Null);
            ALC.DestroyContext(context);
            ALC.CloseDevice(device);

            context = ALContext.Null;
            device = ALDevice.Null;
            initialized = false;
        }

        //helpers
        private static void EnsureInitialized()
        {
            if (!initialized)
                throw new InvalidOperationException("AudioManager has not been initialized.");
        }
    }
}