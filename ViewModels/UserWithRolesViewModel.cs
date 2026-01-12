using Ghotel.Models;

namespace Ghotel.ViewModels
{
    public class UserWithRolesViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
