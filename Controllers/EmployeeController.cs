using LeaveManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // View Profile
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            var emp = _context.Employees.FirstOrDefault(e => e.IdentityUserId == user.Id);
            return View(emp);
        }

        // Edit Profile (GET)
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            var emp = _context.Employees.FirstOrDefault(e => e.IdentityUserId == user.Id);
            return View(emp);
        }

        // Edit Profile (POST)
        [HttpPost]
        public IActionResult EditProfile(int employeeId, string department, string designation)
        {
            var emp = _context.Employees.Find(employeeId);

            emp.Department = department;
            emp.Designation = designation;

            _context.SaveChanges();
            return RedirectToAction("Profile");
        }
    }
}
