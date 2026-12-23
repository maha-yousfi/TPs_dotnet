using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;

    public CustomerController(RentalDbContext db) => _db = db;

    // /Customer : Select vers un ViewModel. /Customer?useInclude=true : Include.
    public async Task<IActionResult> Index(bool useInclude = false)
    {
        List<CustomerRowViewModel> rows;
        string sql;

        if (useInclude)
        {
            // Méthode 1 : charge les entités complètes (toutes les colonnes des deux tables).
            var query = _db.Customers
                .AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name);
            sql = query.ToQueryString();
            rows = (await query.ToListAsync()).Select(c => new CustomerRowViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType.DiscountPercent
            }).ToList();
        }
        else
        {
            // Méthode 2 : ne lit que les colonnes affichées. Include et AsNoTracking sont inutiles.
            var query = _db.Customers
                .OrderBy(c => c.Name)
                .Select(c => new CustomerRowViewModel
                {
                    Name = c.Name,
                    Email = c.Email,
                    MembershipName = c.MembershipType!.Name,
                    DiscountPercent = c.MembershipType.DiscountPercent
                });
            sql = query.ToQueryString();
            rows = await query.ToListAsync();
        }

        return View(new CustomerIndexViewModel { Customers = rows, UseInclude = useInclude, Sql = sql });
    }

    public async Task<IActionResult> Create()
    {
        await LoadMembershipsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Email,MembershipTypeId")] Customer customer)
    {
        if (!await _db.MembershipTypes.AnyAsync(m => m.Id == customer.MembershipTypeId))
            ModelState.AddModelError(nameof(Customer.MembershipTypeId), "Choisissez un type d'abonnement.");

        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            await LoadMembershipsAsync();
            return View(customer);
        }

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembershipsAsync()
        => ViewBag.Memberships = await _db.MembershipTypes
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
            .ToListAsync();
}
