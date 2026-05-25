using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class AsyncOperationQueries
    {
        private readonly CatiDatabaseContext _databaseContext;

        public AsyncOperationQueries (CatiDatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public async Task InsertAsyncOperation(BvAsyncOperationQueue entity)
        {
            _databaseContext.BvAsyncOperationQueue.Add(entity);
            await _databaseContext.SaveChangesAsync();
        }

        public async Task<BvAsyncOperationQueue> GetById(int operationId)
        {
            var operation = await _databaseContext.BvAsyncOperationQueue.FirstOrDefaultAsync(o=>o.Id == operationId);
            return operation;
        }
    }
}