using System.Collections.Concurrent;
using System.Diagnostics;

namespace OurCraft.Utils
{
    //global class for containing times to do operations
    public static class Profiler
    {
        private static readonly ConcurrentDictionary<string, ProfileEntry> entries = new();
        public static IReadOnlyDictionary<string, ProfileEntry> Entries => entries;

        public static void Record(string name, double ms)
        {
            if (!entries.TryGetValue(name, out var entry))
            {
                entry = new ProfileEntry { Name = name };
                entries[name] = entry;
            }

            entry.AddSample(ms);
        }

        public static ProfilerScope Scope(string name)
        {
            return new ProfilerScope(name);
        }

        public static ProfileEntry GetProfileEntry(string name, bool throwError = false)
        {
            if (Entries.TryGetValue(name, out ProfileEntry? profileEntry)) return profileEntry;

            if (throwError)Console.WriteLine($"Profile Entry '{name}' not found!");
            return new ProfileEntry();  
        }
    }

    //helper for seeing time for operation
    public class ProfileEntry
    {
        public string Name = "";
        public double AverageMs;

        public double LastMs;
        public double MaxMs;

        public int Samples;

        public void AddSample(double ms)
        {
            LastMs = ms;
            if (ms > MaxMs) MaxMs = ms;

            Samples++;
            AverageMs += (ms - AverageMs) / Samples;
        }
    }

    //helper for logging profiler times to the profiler class
    public readonly struct ProfilerScope : IDisposable
    {
        private readonly string name;
        private readonly long start;

        public ProfilerScope(string name)
        {
            this.name = name;
            start = Stopwatch.GetTimestamp();
        }

        public void Dispose()
        {
            long end = Stopwatch.GetTimestamp();

            double ms = (end - start) * 1000.0 / Stopwatch.Frequency;
            Profiler.Record(name, ms);
        }
    }
}
