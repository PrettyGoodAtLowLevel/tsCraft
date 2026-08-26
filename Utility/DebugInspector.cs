using System.Text;

namespace OurCraft.Utility
{
    //allows to see the internals of an object
    public static class DebugInspector
    {
        private const int MaxDepth = 10;

        public static string Inspect(object obj)
        {
            var visited = new HashSet<object>();
            var sb = new StringBuilder();
            InspectObject(obj, sb, 0, visited);
            return sb.ToString();
        }

        private static void InspectObject(object obj, StringBuilder sb, int depth, HashSet<object> visited)
        {
            if (obj == null)
            {
                sb.AppendLine($"{Indent(depth)}null");
                return;
            }

            if (depth > MaxDepth)
            {
                sb.AppendLine($"{Indent(depth)}... (max depth reached)");
                return;
            }

            Type t = obj.GetType();
            sb.AppendLine($"{Indent(depth)}{t.Name}");

            // Prevent infinite loops
            if (!IsPrimitive(t))
            {
                if (visited.Contains(obj))
                {
                    sb.AppendLine($"{Indent(depth)}(already visited)");
                    return;
                }
                visited.Add(obj);
            }

            // Fields
            foreach (var field in t.GetFields())
            {
                object value = SafeGet(() => field.GetValue(obj));
                sb.AppendLine($"{Indent(depth + 1)}{field.Name} = {Format(value)}");

                if (IsComplex(value))
                    InspectObject(value, sb, depth + 2, visited);
            }

            // Properties
            foreach (var prop in t.GetProperties())
            {
                if (!prop.CanRead) continue;

                object value = SafeGet(() => prop.GetValue(obj));
                sb.AppendLine($"{Indent(depth + 1)}{prop.Name} = {Format(value)}");

                if (IsComplex(value))
                    InspectObject(value, sb, depth + 2, visited);
            }
        }

        private static object SafeGet(Func<object> getter)
        {
            try { return getter(); }
            catch { return "(unavailable)"; }
        }

        private static bool IsPrimitive(Type t)
        {
            return t.IsPrimitive || t == typeof(string) || t.IsEnum;
        }

        private static bool IsComplex(object obj)
        {
            if (obj == null) return false;
            Type t = obj.GetType();
            return !IsPrimitive(t);
        }

        private static string Format(object obj)
        {
            if (obj == null) return "null";
            return obj.ToString();
        }

        private static string Indent(int depth)
        {
            return new string(' ', depth * 2);
        }
    }
}
