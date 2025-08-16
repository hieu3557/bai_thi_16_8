using ComicSystem.Models;
using ComicSystem.Services;
using ComicSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComicSystem.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var customers = await _customerService.GetAllAsync();
            var viewModel = new List<CustomerViewModel>();

            foreach (var customer in customers)
            {
                viewModel.Add(new CustomerViewModel
                {
                    Id = customer.Id,
                    CustomerId = customer.CustomerId,
                    FullName = customer.FullName,
                    PhoneNumber = customer.PhoneNumber,
                    RegistrationDate = customer.RegistrationDate
                });
            }

            return View(viewModel);
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var viewModel = new CustomerViewModel
            {
                Id = customer.Id,
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                RegistrationDate = customer.RegistrationDate
            };

            return View(viewModel);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            // Set default registration date to now
            var viewModel = new CustomerViewModel
            {
                RegistrationDate = DateTime.Now
            };
            return View(viewModel);
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var customer = new Customer
                {
                    FullName = viewModel.FullName,
                    PhoneNumber = viewModel.PhoneNumber,
                    RegistrationDate = DateTime.Now // Always set to current time
                };

                await _customerService.CreateAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var viewModel = new CustomerViewModel
            {
                Id = customer.Id,
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                RegistrationDate = customer.RegistrationDate
            };

            return View(viewModel);
        }

        // POST: Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, CustomerViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var customer = await _customerService.GetByIdAsync(id);
                    if (customer == null)
                    {
                        return NotFound();
                    }

                    // Update only the editable fields
                    customer.FullName = viewModel.FullName;
                    customer.PhoneNumber = viewModel.PhoneNumber;
                    // Keep the original registration date

                    await _customerService.UpdateAsync(id, customer);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Log the error
                    ModelState.AddModelError("", "An error occurred while updating the customer: " + ex.Message);
                }
            }
            return View(viewModel);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var viewModel = new CustomerViewModel
            {
                Id = customer.Id,
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                RegistrationDate = customer.RegistrationDate
            };

            return View(viewModel);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var customer = await _customerService.GetByIdAsync(id);
                if (customer == null)
                {
                    return NotFound();
                }

                await _customerService.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error
                // Possibly check if the customer has associated rentals
                ModelState.AddModelError("", "An error occurred while deleting the customer: " + ex.Message);

                // Reload the customer for the view
                var customer = await _customerService.GetByIdAsync(id);
                if (customer == null)
                {
                    return NotFound();
                }

                var viewModel = new CustomerViewModel
                {
                    Id = customer.Id,
                    CustomerId = customer.CustomerId,
                    FullName = customer.FullName,
                    PhoneNumber = customer.PhoneNumber,
                    RegistrationDate = customer.RegistrationDate
                };

                return View(viewModel);
            }
        }
    }
}