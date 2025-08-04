using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolProject.Repositories;
using SchoolProject.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolProject.Utilities
{
    public class DbInitialzer:IDbInitialzer
    {
        private UserManager<ApplicationUser> _userManager;
        private RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;


        public DbInitialzer(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }
        public void Initialzer()
        {
            try
            {
                if (_context.Database.GetPendingMigrations().Count() > 0)
                {
                    _context.Database.Migrate();
                }
            }
            catch (Exception)
            {
                throw;
            }
            if(!_roleManager.RoleExistsAsync(websiteRole.website_Admin).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(websiteRole.website_Admin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(websiteRole.website_Employee)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(websiteRole.website_Student)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(websiteRole.website_Teacher)).GetAwaiter().GetResult();
                _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "admin@gmail.com",
                    Email = "admin@gmail.com"
                }, "Admin@123").GetAwaiter().GetResult();
            }
            var appuser = _userManager.Users.Where(x=>x.Email=="admin@gmail.com").FirstOrDefault();
            if(appuser!=null)
            {
                _userManager.AddToRoleAsync(appuser, websiteRole.website_Admin).GetAwaiter().GetResult();
            }
        }
    }
}
