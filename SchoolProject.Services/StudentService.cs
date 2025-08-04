using Microsoft.AspNetCore.Identity;
using SchoolProject.Models;
using SchoolProject.Repositories;
using SchoolProject.Utilities;
using SchoolProject.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Services
{
    public class StudentService:IStudentService
    {
        private IUnitofWork _unitofWork;
        private UserManager<ApplicationUser> _userManager;
        private RoleManager<IdentityRole> _roleManager;
        public StudentService(IUnitofWork unitofWork, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _unitofWork = unitofWork;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task AddStudent(CreateStudentViewModel student)
        {
            ApplicationUser appuser = new ApplicationUser()
            {
                UserName = student.Email,
                Email = student.Email,
            };
            var result = await _userManager.CreateAsync(appuser, student.Password);
            if(result.Succeeded)
            {
                if(!await _roleManager.RoleExistsAsync("Student"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Student"));
                }
                await _userManager.AddToRoleAsync(appuser, "Student");
            }
            student.KeyId = appuser.Id;
            var model = new CreateStudentViewModel().ConvertModel(student);
            await _unitofWork.GenericRepository<Student>().AddAsync(model);
            _unitofWork.Save();
        }
        public PagedResult<StudentViewModel> GetAll(int PageNumber,int PageSize)
        {
            int totalcount = 0;
            List<StudentViewModel> vmlist = new List<StudentViewModel>();
            try
            {
                int ExcludeRecords = (PageSize * PageNumber) - PageSize;
                var modellist = _unitofWork.GenericRepository<Student>().GetAll().Skip(ExcludeRecords).Take(PageSize).ToList();
                totalcount = _unitofWork.GenericRepository<Student>().GetAll().ToList().Count;
                vmlist = ConvertModelToViewModelList(modellist);
            }
            catch(Exception ex)
            {
                throw;
            }
            var result = new PagedResult<StudentViewModel>
            {
                Data = vmlist,
                TotalItems = totalcount,
                PageNumber = PageNumber,
                PageSize = PageSize
            };
            return result;
        }
public int GetAllStudents()
        {
            var totalcount = _unitofWork.GenericRepository<Student>().GetAll().ToList().Count;
            return totalcount;
        }
        private List<StudentViewModel> ConvertModelToViewModelList(List<Student> modellist)
        {
            return modellist.Select(x => new StudentViewModel(x)).ToList();
        }
    }
}
