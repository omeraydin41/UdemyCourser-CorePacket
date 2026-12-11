using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreAbstractions.ContextExecutions
{
    public interface IUnitOfWork
    {
        Task BeginTransactionAsync(IsolationLevel ısolationLevel,CancellationToken cancellationToken =default);//IsolationLevel : transactionların diğer transactionlardan ne kadar izloe
                                                                                                               //CancellationToken iptal tokenı.
    
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);   //açıkk olan bir transactionu commit eder . 

        Task RollbackTransactionAsyc(CancellationToken cancellationToken = default);  //açıkk olan bir transactionu rollback eder.

        Task ExecuteTransactionalAsync(Func<Task> action,CancellationToken cancellationToken = default);
        Task<T> ExecuteTransactionalAsync<T>(Func<Task<T>> action,CancellationToken cancellationToken = default);//generic olarak geriye değer dondurur

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default); //veritabanına değişiklikleri kaydeder.

        
    }
}
