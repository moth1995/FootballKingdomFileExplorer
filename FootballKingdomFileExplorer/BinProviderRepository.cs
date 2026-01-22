using System.Collections.Generic;

namespace FootballKingdomFileExplorer
{
    public sealed class BinProviderRegistry
    {
        private readonly Dictionary<string, IBinProvider> _map = new Dictionary<string, IBinProvider>();

        public void Add(IBinProvider p)
        {
            _map[p.Key] = p;
        }

        public IBinProvider Get(string key)
        {
            _map.TryGetValue(key, out IBinProvider p);
            return p;
        }
        public List<IBinProvider> GetAll()
        {
            return new List<IBinProvider>(_map.Values);
        }
        public void Remove(string key) 
        {
            _map.Remove(key);
        }
        public int Count()
        {
            return _map.Count;
        }
    }
}
