using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;

namespace MovieRental.Services
{
    public class CustomerLinkService : ICustomerLinkService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRentalRepository<Customer> _customers;
        private readonly IRentalRepository<MembershipType> _memberships;
        private readonly IUnitOfWork<RentalDbContext> _uow;

        public CustomerLinkService(
            UserManager<ApplicationUser> userManager,
            IRentalRepository<Customer> customers,
            IRentalRepository<MembershipType> memberships,
            IUnitOfWork<RentalDbContext> uow)
        {
            _userManager = userManager;
            _customers = customers;
            _memberships = memberships;
            _uow = uow;
        }

        public async Task<int> GetOrCreateCustomerIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId)
                       ?? throw new InvalidOperationException("Utilisateur introuvable.");

            return await EnsureCustomerAsync(user);
        }

        public async Task<int> EnsureCustomerAsync(ApplicationUser user, string? displayName = null)
        {
            if (user.CustomerId.HasValue)
            {
                var linkedId = user.CustomerId.Value;
                if (await _customers.Query().AnyAsync(c => c.Id == linkedId))
                {
                    return linkedId;
                }
            }

            Customer? customer = null;
            if (!string.IsNullOrEmpty(user.Email))
            {
                customer = await _customers.Query().FirstOrDefaultAsync(c => c.Email == user.Email);
            }

            if (customer == null)
            {
                var membershipId = await _memberships.Query()
                    .OrderBy(m => m.Id)
                    .Select(m => m.Id)
                    .FirstAsync();

                customer = new Customer
                {
                    Name = string.IsNullOrWhiteSpace(displayName) ? (user.Email ?? "Client") : displayName,
                    Email = user.Email,
                    MembershipTypeId = membershipId
                };

                await _customers.AddAsync(customer);
                await _uow.SaveChangesAsync();
            }

            user.CustomerId = customer.Id;
            var update = await _userManager.UpdateAsync(user);
            if (!update.Succeeded)
            {
                throw new InvalidOperationException("Impossible de lier le client à l'utilisateur.");
            }

            return customer.Id;
        }
    }
}
