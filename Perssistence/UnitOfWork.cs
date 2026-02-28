using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Perssistence.Repository;
using System;

namespace Core
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DbContext _context;

        public UnitOfWork(DbContext context)
        {
            _context = context;
            ClassInfo = new ClassRepository(_context);  // ClassInfo রিপোজিটরি ইনিশিয়ালাইজ করা
        }

        public IClassRepository ClassInfo { get; }  // ClassInfo প্রপার্টি

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
