using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public LeaveController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //  ADMIN ACTIONS

        [Authorize(Roles = "Admin")]
        public IActionResult All()
        {
            var leaves = _context.Leaves
                .Include(l => l.Employee)
                .OrderByDescending(l => l.CreatedDate)
                .ToList();

            return View(leaves);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Approve(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave != null)
            {
                leave.Status = "Approved";
                _context.SaveChanges();
            }
            return RedirectToAction("All");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Reject(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave != null)
            {
                leave.Status = "Rejected";
                _context.SaveChanges();
            }
            return RedirectToAction("All");
        }

        //  EMPLOYEE ACTIONS 

        [Authorize(Roles = "Employee")]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Apply(LeaveModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Get current logged-in user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            // Find employee record
            var emp = _context.Employees.FirstOrDefault(e => e.IdentityUserId == user.Id);

            if (emp == null)
            {
                ModelState.AddModelError("", "Employee profile not found. Contact Admin.");
                return View(model);
            }

            // Create new Leave object
            var leave = new LeaveModel
            {
                EmployeeId = emp.EmployeeId,      
                LeaveType = model.LeaveType,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Reason = model.Reason,
                Status = "Pending",
                CreatedDate = DateTime.Now
            };

            _context.Leaves.Add(leave);
            _context.SaveChanges(); 

            return RedirectToAction("MyLeaves");
        }

        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> MyLeaves()
        {
            var user = await _userManager.GetUserAsync(User);
            var emp = _context.Employees.FirstOrDefault(e => e.IdentityUserId == user.Id);

            var leaves = _context.Leaves
                .Where(l => l.EmployeeId == emp.EmployeeId)
                .OrderByDescending(l => l.CreatedDate)
                .ToList();

            return View(leaves);
        }

        [Authorize(Roles = "Employee")]
        public IActionResult Edit(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave == null || leave.Status != "Pending")
                return RedirectToAction("MyLeaves");

            return View(leave);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public IActionResult Edit(LeaveModel model)
        {
            var leave = _context.Leaves.Find(model.LeaveId);

            if (leave == null || leave.Status != "Pending")
                return RedirectToAction("MyLeaves");

            leave.LeaveType = model.LeaveType;
            leave.StartDate = model.StartDate;
            leave.EndDate = model.EndDate;
            leave.Reason = model.Reason;

            _context.SaveChanges();
            return RedirectToAction("MyLeaves");
        }

        [Authorize(Roles = "Employee")]
        public IActionResult Cancel(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave != null && leave.Status == "Pending")
            {
                _context.Leaves.Remove(leave);
                _context.SaveChanges();
            }

            return RedirectToAction("MyLeaves");
        }
    }

}
