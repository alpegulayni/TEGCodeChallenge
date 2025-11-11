using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEGChallenge.Domain.Entities
{
    public sealed class Venue 
    {
        public long Id { get; private set; }
        public string Name { get; private set; } = null!;
        public int Capacity { get; private set; }
        public string Location { get; private set; } = null!;

        public ICollection<Event> Events { get; } = new List<Event>();

        private Venue() { }

        public static Venue Create(long id, string name, int capacity, string location)
            => new()
            {
                Id = id,
                Name = name.Trim(),
                Capacity = capacity,
                Location = location.Trim()
            };

        public void UpdateFrom(string name, int capacity, string location)
        {
            Name = name.Trim();
            Capacity = capacity;
            Location = location.Trim();
        }
    }
}
