using FreshMartSystem.Models;

namespace FreshMartSystem.Services;

/// <summary>
/// Manages customer accounts.
/// Data structure: Dictionary keyed by NIC, so a lookup by NIC is instant
/// and the same NIC can never be registered twice.
/// </summary>
public class KU2703056_CustomerService
{
    // Case-insensitive keys, so "123456789v" and "123456789V" are the same NIC.
    private readonly Dictionary<string, KU2703056_Customer> customers =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Registers a new customer. Returns false if the NIC is already registered.</summary>
    public bool Register(KU2703056_Customer customer)
    {
        if (customers.ContainsKey(customer.Nic))
            return false;

        customers.Add(customer.Nic, customer);
        return true;
    }

    /// <summary>
    /// Updates the editable details of an existing customer.
    /// The NIC identifies the customer, so it cannot be changed.
    /// </summary>
    public bool UpdateDetails(string nic, string newFullName, string newContactNumber,
                              string newDeliveryAddress, string newEmail)
    {
        KU2703056_Customer? customer = FindByNic(nic);
        if (customer == null)
            return false;

        customer.FullName = newFullName;
        customer.ContactNumber = newContactNumber;
        customer.DeliveryAddress = newDeliveryAddress;
        customer.Email = newEmail;
        return true;
    }

    /// <summary>Finds a customer by NIC. Returns null if not found.</summary>
    public KU2703056_Customer? FindByNic(string nic)
    {
        customers.TryGetValue(nic.Trim(), out KU2703056_Customer? customer);
        return customer;
    }

    /// <summary>Checks whether a NIC is already registered.</summary>
    public bool Exists(string nic)
    {
        return customers.ContainsKey(nic.Trim());
    }
}
