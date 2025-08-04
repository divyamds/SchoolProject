using Microsoft.EntityFrameworkCore;
using SchoolProject.Models;
using SchoolProject.Repositories;
using SchoolProject.Utilities;
using SchoolProject.ViewModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Services
{
    public class GradeService : IGradeService
    {
        private IUnitofWork _unitofwork;
        public GradeService(IUnitofWork unitofwork)
        {
            _unitofwork = unitofwork;
        }

        public async Task Add(CreateGradeViewModel vm)
        {
           var model = new CreateGradeViewModel().Convert(vm);
            await _unitofwork.GenericRepository<Grade>().AddAsync(model);
            _unitofwork.Save();
        }

        public int AddGradewithStudent(GradeViewModel grade, int sessionId, List<int> studentlist)
        {
            int count = 0;
            var model = new GradeViewModel().Convert(grade);
            foreach(var item in studentlist)
            {
                if(!_unitofwork.GenericRepository<Enroll>().Exists(x=>x.SessionId==sessionId && x.StudentId==item))
                {
                    model.Enrolls.Add(new Enroll()
                    {
                        StudentId = item,
                        GradeId = grade.Id,
                        SessionId = sessionId,
                    });
                    count++;
                }
            }
            _unitofwork.GenericRepository<Grade>().Update(model);
            _unitofwork.Save();
            return count;
        }

        public PagedResult<GradeViewModel> GetAll(int PageNumber, int PageSize)
        {
            int totalCount = 0;
            List<GradeViewModel> vmlist= new List<GradeViewModel>();
            try
            {
                int ExcludeRecords = ((PageSize * PageNumber) - PageSize);
                var modellist = _unitofwork.GenericRepository<Grade>().GetAll().Skip(ExcludeRecords).Take(PageSize).ToList();
                totalCount = _unitofwork.GenericRepository<Grade>().GetAll().ToList().Count;
                vmlist = ConvertModelToViewModelList(modellist);
            }
            catch (Exception ex)
            {
                throw;
            }

            var result = new PagedResult<GradeViewModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = PageNumber,
                PageSize = PageSize,
            };
            return result;
        }

        public IEnumerable<GradeViewModel> GetAll()
        {
            var modellist = _unitofwork.GenericRepository<Grade>().GetAll();
          var vmlist = ConvertModelToViewModelList(modellist.ToList());
            return vmlist;

        }

        public GradeViewModel GetById(int gradeId)
        {
           var model = _unitofwork.GenericRepository<Grade>().GetByIdAsync(x=>x.Id == gradeId,include:y=>y.Include(a=>a.Enrolls));
            var vm = new GradeViewModel(model);
            return vm;
        }
        private List<GradeViewModel> ConvertModelToViewModelList(List<Grade> modellist)
        {
            return modellist.Select(x => new GradeViewModel(x)).ToList();
        }
    }
}
