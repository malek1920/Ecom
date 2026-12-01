using Ecom.Core.Entities;
using Ecom.Core.interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace Ecom.infrastructure.Repositries
{
    // Version simplifiée pour le projet étudiant : le panier est gardé en mémoire
    // (IMemoryCache) au lieu de Redis -> aucune installation supplémentaire.
    // Le panier est perdu si on redémarre l'API, ce qui est acceptable en développement.
    public class CustomerBasketRepositry : ICustomerBasketRepositry
    {
        private readonly IMemoryCache _cache;
        public CustomerBasketRepositry(IMemoryCache cache)
        {
            _cache = cache;
        }

        // Le cache est partagé par toutes les requêtes. Les verrous bornés le sont aussi.
        private static readonly SemaphoreSlim[] Locks = Enumerable.Range(0, 128)
            .Select(_ => new SemaphoreSlim(1, 1)).ToArray();
        private static SemaphoreSlim Gate(string id) => Locks[(uint)StringComparer.Ordinal.GetHashCode(id) % Locks.Length];

        private static string Key(string id) => $"basket:{id}";

        public async Task<bool> DeleteBasketAsync(string id)
        {
            var gate = Gate(id);
            await gate.WaitAsync();
            try { _cache.Remove(Key(id)); return true; }
            finally { gate.Release(); }
        }

        public Task<CustomerBasket> GetBasketAsync(string id)
        {
            if (!string.IsNullOrEmpty(id) && _cache.TryGetValue(Key(id), out string json) && !string.IsNullOrEmpty(json))
            {
                return Task.FromResult(JsonSerializer.Deserialize<CustomerBasket>(json));
            }
            return Task.FromResult<CustomerBasket>(null);
        }

        public async Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket)
        {
            var gate = Gate(basket.Id);
            await gate.WaitAsync();
            try
            {
                _cache.Set(Key(basket.Id), JsonSerializer.Serialize(basket), TimeSpan.FromDays(3));
                return await GetBasketAsync(basket.Id);
            }
            finally { gate.Release(); }
        }
        public async Task<T> CheckoutAsync<T>(string id, Func<CustomerBasket, Task<T>> createOrder)
        {
            var gate = Gate(id);
            await gate.WaitAsync();
            try
            {
                var order = await createOrder(await GetBasketAsync(id));
                _cache.Remove(Key(id));
                return order;
            }
            finally { gate.Release(); }
        }
    }
}
