using System.Windows.Forms;
using BazaarHub.Forms;

namespace BazaarHub.Models
{
    /// <summary>
    /// Abstract base class for every user account in BazaarHub.
    /// Each role overrides Role and CreateDashboard() polymorphically.
    /// </summary>
    public abstract class User
    {
        public int UserId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public string Email { get; private set; }

        public abstract string Role { get; }

        protected User(int userId, string fullName, string username, string email)
        {
            UserId = userId;
            FullName = fullName;
            Username = username;
            Email = email;
        }

        // Polymorphism: every subclass creates and returns its own dashboard form.
        public abstract Form CreateDashboard();

        public override string ToString()
        {
            return FullName + " (" + Role + ")";
        }
    }

    public sealed class SuperAdmin : User
    {
        public SuperAdmin(int id, string name, string username, string email)
            : base(id, name, username, email) { }

        public override string Role
        {
            get { return "SuperAdmin"; }
        }

        public override Form CreateDashboard()
        {
            return new SuperAdminForm(this);
        }
    }

    public sealed class ShopOwner : User
    {
        public int ShopId { get; private set; }
        public string ShopName { get; private set; }
        public string Location { get; private set; }

        public ShopOwner(int id, string name, string username, string email,
            int shopId, string shopName, string location)
            : base(id, name, username, email)
        {
            ShopId = shopId;
            ShopName = shopName;
            Location = location;
        }

        public override string Role
        {
            get { return "ShopOwner"; }
        }

        public override Form CreateDashboard()
        {
            return new ShopOwnerForm(this);
        }
    }

    public sealed class Customer : User
    {
        public Customer(int id, string name, string username, string email)
            : base(id, name, username, email) { }

        public override string Role
        {
            get { return "Customer"; }
        }

        public override Form CreateDashboard()
        {
            return new CustomerForm(this);
        }
    }
}
