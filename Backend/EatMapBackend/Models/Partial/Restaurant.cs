
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models
{
    public partial class Restaurant
    {
        // EF Core doesn't map this property to the database
        [NotMapped]
        private readonly List<object> _domainEvents = new List<object>();

        [NotMapped]
        public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

        public void Publish()
        {
            if (IsActive == "Active")
            {
                // Optional: throw an exception or just ignore
                return;
            }
            IsActive = "Active";
            _domainEvents.Add(new RestaurantVisibilityChangedDomainEvent(this.RestaurantId, true));
        }

        public void Unpublish()
        {
            if (IsActive == "Inactive")
            {
                // Optional: throw an exception or just ignore
                return;
            }
            IsActive = "Inactive";
            _domainEvents.Add(new RestaurantVisibilityChangedDomainEvent(this.RestaurantId, false));
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }

    // Define the Domain Event
    public class RestaurantVisibilityChangedDomainEvent
    {
        public int RestaurantId { get; }
        public bool IsPublished { get; }

        public RestaurantVisibilityChangedDomainEvent(int restaurantId, bool isPublished)
        {
            RestaurantId = restaurantId;
            IsPublished = isPublished;
        }
    }
}
