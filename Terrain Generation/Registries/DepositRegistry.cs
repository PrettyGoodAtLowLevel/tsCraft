using OurCraft.Terrain_Generation.Data;

namespace OurCraft.Terrain_Generation.Registries
{
    //contains all ores in a ore map
    public static class DepositRegistry
    {
        static readonly Dictionary<string, Deposit> depositMap = [];

        //put all deposits you want to load here
        public static void InitDeposits(string rootFolder)
        {
            string[] files = Directory.GetFiles(rootFolder, "*.json", SearchOption.AllDirectories);

            foreach (string file in files)
            {
                Deposit.RegisterDeposit(file);
            }
        }

        public static Deposit GetDeposit(string name)
        {
            if (depositMap.TryGetValue(name, out var deposit)) return deposit;

            Console.WriteLine($"[OreRegistry] Warning: Deposit '{name}' not found!");
            return new Deposit(); //empty deposit
        }

        public static void AddDeposit(Deposit deposit, string name)
        {
            depositMap.TryAdd(name, deposit);
        }

        public static IEnumerable<Deposit> GetAllDeposits()
        {
            return depositMap.Values;
        }
    }
}