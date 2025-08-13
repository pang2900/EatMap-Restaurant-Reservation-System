using System.Collections.Generic;

namespace EatMapBackend.Models
{
    public partial class Menu
    {
        public virtual ICollection<ItemOption> ItemOptions { get; set; }

        public Menu()
        {
            ItemOptions = new HashSet<ItemOption>();
        }
    }
}