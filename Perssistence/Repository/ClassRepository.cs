using Core.Entatity;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perssistence.Repository
{
    public class ClassRepository : Repository<ClassModel>, IClassRepository
    {
        public ClassRepository(DbContext context) : base (context)
        {
                
        }
    }
}
