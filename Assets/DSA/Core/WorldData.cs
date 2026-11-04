using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    public sealed class WorldData
    {
        private readonly Location[] _locations;
         Dictionary<int,Location> _locationDictionary;
        private readonly Connection[] _connections;
        Dictionary<int, List<Connection>> _connectionDictionary;

        public WorldData(IEnumerable<Location> locations, IEnumerable<Connection> connections)
        {
            if (locations == null) throw new ArgumentNullException(nameof(locations));
            if (connections == null) throw new ArgumentNullException(nameof(connections));
            _locationDictionary = new Dictionary<int,Location>();
            _locations = new List<Location>(locations).ToArray();
            _connectionDictionary=new Dictionary<int, List<Connection>>();
            _connections = new List<Connection>(connections).ToArray();
            
            foreach( Connection connection in connections)
            {
                if (!_connectionDictionary.ContainsKey(connection.FromLocationId))
                {
                    _connectionDictionary.Add(connection.FromLocationId, new List<Connection>());
                }
                _connectionDictionary[connection.FromLocationId].Add(connection);
            }
           
            foreach (var location in locations)
            {
                _locationDictionary.Add(location.Id, location);
            }
        }
        public IReadOnlyDictionary<int, List<Connection>> ConnectionDictionary => _connectionDictionary;
        public IReadOnlyDictionary<int,Location> LocationDictionary => _locationDictionary;
        public IReadOnlyList<Location> Locations => _locations;
        public IReadOnlyList<Connection> Connections => _connections;
    }
}
