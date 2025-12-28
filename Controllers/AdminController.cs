using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Dashboard
        public IActionResult Dashboard()
        {
            ViewBag.EmployeeCount = _context.Employees.Count();
            ViewBag.LeaveCount = _context.Leaves.Count();
            return View();
        }

        // View Employees
        public IActionResult Employees()
        {
            return View(_context.Employees.ToList());
        }

        // Create Employee (GET)
        public IActionResult CreateEmployee()
        {
            return View();
        }

        // Create Employee (POST)
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            if (_context.Employees.Any(e => e.Email == vm.Email || e.CNIC == vm.CNIC))
            {
                ModelState.AddModelError("", "CNIC or Email already exists");
                return View(vm);
            }

            var user = new IdentityUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, "Admin@123");

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Employee");

            _context.Employees.Add(new EmployeeModel
            {
                Name = vm.Name,
                CNIC = vm.CNIC,
                Email = vm.Email,
                Department = vm.Department,
                Designation = vm.Designation,
                IsActive = true,
                IdentityUserId = user.Id
            });

            _context.SaveChanges();
            return RedirectToAction("Employees");
        }

        // Edit Employee
        public IActionResult EditEmployee(int id)
        {
            var emp = _context.Employees.Find(id);
            return View(emp);
        }
        [HttpPost]
        public IActionResult EditEmployee(EmployeeModel model)
        {
            var emp = _context.Employees.Find(model.EmployeeId);

            emp.Name = model.Name;
            emp.Department = model.Department;
            emp.Designation = model.Designation;
            emp.IsActive = model.IsActive;

            _context.SaveChanges();
            return RedirectToAction("Employees");
        }


        // Activate / Deactivate
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var emp = _context.Employees.Find(id);
            emp.IsActive = !emp.IsActive;

            var user = await _userManager.FindByIdAsync(emp.IdentityUserId);
            user.LockoutEnabled = !emp.IsActive;
            user.LockoutEnd = emp.IsActive ? null : DateTime.MaxValue;

            await _userManager.UpdateAsync(user);
            _context.SaveChanges();

            return RedirectToAction("Employees");
        }
    }
}
