using MicroService.Applicationn.Interfaces;
using MicroService.Infrastructure.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicroService.Infrastructure.Repositorys
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MicroServiceDbContext _dbContext;

        public UnitOfWork(MicroServiceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
