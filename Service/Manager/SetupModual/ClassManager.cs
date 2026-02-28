using AutoMapper;
using Core;
using Core.Entatity;
using Service.ViewModel.Entatity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Manager.SetupModual
{
    public class ClassManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ClassManager(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public ClassViewModel Get(int id)
        {
            var entity = _unitOfWork.ClassInfo.Get(id);
            return _mapper.Map<ClassModel, ClassViewModel>(entity);
        }
        public IEnumerable<ClassViewModel> GetAll()
        {
            return _unitOfWork.ClassInfo
               .Find(c => !c.IsDelete)
               .Select(c => _mapper.Map<ClassViewModel>(c))
               .ToList();
        }

        public IEnumerable<ClassModel> Find(Expression<Func<ClassModel, bool>> predicate)
        {
            return _unitOfWork.ClassInfo.Find(predicate);
        }

        public long Add(ClassViewModel vm)
        {
            var entity = _mapper.Map<ClassModel>(vm);
            entity.CreateDate = DateTime.Now;
            entity.IsDelete = false;

            _unitOfWork.ClassInfo.Add(entity);
            return _unitOfWork.Complete();
        }

        public int Update(int id, ClassViewModel vm)
        {
            var entityInDb = _unitOfWork.ClassInfo.Get(id);
            if (entityInDb == null)
            {
                return 0;
            }

            _mapper.Map(vm, entityInDb);
            entityInDb.UserId = "";
            entityInDb.ActionDate = DateTime.Now;
            entityInDb.ActionDate = DateTime.Now;
            entityInDb.IsDelete = false;
            return _unitOfWork.Complete();
        }

        public int LogicalRemove(int id)
        {
            var entityInDb = _unitOfWork.ClassInfo.Get(id);
            if (entityInDb == null)
            {
                return 0;
            }
            entityInDb.IsDelete = true;
            entityInDb.UserId = "";
            entityInDb.ActionDate = DateTime.Now;
            return _unitOfWork.Complete();
        }

        public void Delete(int id)
        {
            var entity = _unitOfWork.ClassInfo.Get(id);
            if (entity != null)
            {
                _unitOfWork.ClassInfo.Remove(entity);

            }
            _unitOfWork.Complete();
        }




    }
}
