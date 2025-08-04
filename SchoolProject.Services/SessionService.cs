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
    public class SessionService : ISessionService
    {
        private IUnitofWork _unitofwork;
        public SessionService(IUnitofWork unitofwork)
        {
            _unitofwork = unitofwork;
        }

        public async Task Add(CreateSessionViewModel vm)
        {
            var model = new CreateSessionViewModel().Convert(vm);
            await _unitofwork.GenericRepository<Session>().AddAsync(model);
            _unitofwork.Save();
        }

        public PagedResult<SessionViewModel> GetAll(int PageNumber, int PageSize)
        {
            int totalCount = 0;
            List<SessionViewModel> vmlist = new List<SessionViewModel>();
            try
            {
                int ExcludeRecords = ((PageSize * PageNumber) - PageSize);
                var modellist = _unitofwork.GenericRepository<Session>().GetAll().Skip(ExcludeRecords).Take(PageSize).ToList();
                totalCount = _unitofwork.GenericRepository<Session>().GetAll().ToList().Count;
                vmlist = ConvertModelToViewModelList(modellist);
            }
            catch (Exception ex)
            {
                throw;
            }

            var result = new PagedResult<SessionViewModel>
            {
                Data = vmlist,
                TotalItems = totalCount,
                PageNumber = PageNumber,
                PageSize = PageSize,
            };
            return result;
        }

        public IEnumerable<SessionViewModel> GetAll()
        {
            var modellist = _unitofwork.GenericRepository<Session>().GetAll();
            var vmlist = ConvertModelToViewModelList(modellist.ToList());
            return vmlist;
        }

        public SessionViewModel GetById(int SessionId)
        {
            return new SessionViewModel();
        }
        private List<SessionViewModel> ConvertModelToViewModelList(List<Session> modellist)
        {
            return modellist.Select(x => new SessionViewModel(x)).ToList();
        }
    }
}
