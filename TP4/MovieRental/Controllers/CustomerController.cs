using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

[Authorize(Roles = Roles.Admin)]
public class CustomerController : Controller
{
    private readonly ICustomerService _customers;

    public CustomerController(ICustomerService customers) => _customers = customers;

    public async Task<IActionResult> Index() => View(await _customers.GetListAsync());

    public async Task<IActionResult> Create()
    {
        await LoadMembershipsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Email,MembershipTypeId")] Customer customer)
    {
        if (ModelState.IsValid)
        {
            var result = await _customers.CreateAsync(customer);
            if (result.Success) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(nameof(Customer.MembershipTypeId), result.Error!);
        }

        await LoadMembershipsAsync();
        return View(customer);
    }

    private async Task LoadMembershipsAsync()
        => ViewBag.Memberships = new SelectList(await _customers.GetMembershipTypesAsync(), "Id", "Name");
}
