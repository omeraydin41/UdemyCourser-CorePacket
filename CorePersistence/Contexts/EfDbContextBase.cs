using CoreAbstractions.ContextExecutions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorePersistence.Contexts // Sınıfın bulunduğu namespace alanını belirtir.
{
    public class EfDbContextBase : DbContext, IUnitOfWork // EF Core DbContext sınıfından miras alır ve IUnitOfWork arayüzünü uygular.
    {
        private IDbContextTransaction _transaction; // Açık olan veritabanı transaction işlemini tutar.

        protected EfDbContextBase(DbContextOptions options) : base(options) // DbContext ayarlarını üst sınıfa gönderir.
        {
            System.Diagnostics.Debug.WriteLine($"{GetType().Name}::ctor"); // Sınıfın adını Debug ekranına yazdırır.
        }

        public async Task BeginTransactionAsync(IsolationLevel ısolationLevel, CancellationToken cancellationToken = default) // Yeni bir transaction başlatır.
        {
            _transaction ??= await Database.BeginTransactionAsync(ısolationLevel, cancellationToken); // Daha önce transaction açılmamışsa yeni bir transaction başlatır.
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default) // Transaction işlemini onaylayıp tamamlar.
        {
            try
            {
                await SaveChanges(cancellationToken); // Değişiklikleri veritabanına kaydeder.
                await _transaction.CommitAsync(); // Transaction işlemini kalıcı olarak onaylar.
            }
            catch (Exception) // İşlem sırasında hata oluşursa yakalar.
            {
                await RollbackTransactionAsyc(cancellationToken); // Hata oluştuğunda transaction işlemini geri alır.
                throw; // Yakalanan hatayı üst katmana tekrar fırlatır.
            }
            finally
            {
                _transaction?.Dispose(); // Transaction kaynağını temizler.
                _transaction = null; // Transaction referansını null yapar.
            }
        }

        private async Task SaveChanges(CancellationToken cancellationToken) // Veritabanındaki değişiklikleri kaydetmek için metot tanımlar.
        {
            throw new NotImplementedException(); // Metodun henüz uygulanmadığını belirtir.
        }

        public Task ExecuteTransactionalAsync(Func<Task> action, CancellationToken cancellationToken = default) // Geriye değer döndürmeyen asenkron işlemleri transaction içerisinde çalıştırır.
        {
            var strategy = Database.CreateExecutionStrategy(); // Veritabanı hatalarında yeniden deneme stratejisi oluşturur.

            return strategy.ExecuteAsync(async () => // İşlemi yeniden deneme stratejisi içerisinde asenkron çalıştırır.
            {
                await BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken); // ReadCommitted seviyesinde transaction başlatır.

                try
                {
                    await action(); // Gönderilen işlemi çalıştırır.
                    await CommitTransactionAsync(cancellationToken); // İşlem başarılıysa transaction işlemini onaylar.
                }
                catch (Exception) // İşlem sırasında oluşan hatayı yakalar.
                {
                    await RollbackTransactionAsyc(cancellationToken); // Hata oluştuğunda transaction işlemini geri alır.
                }
            });
        }

        public Task<T> ExecuteTransactionalAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken = default) // Geriye T türünde değer döndüren işlemleri transaction içerisinde çalıştırır.
        {
            var strategy = Database.CreateExecutionStrategy(); // Veritabanı hatalarında yeniden deneme stratejisi oluşturur.

            return strategy.ExecuteAsync(async () => // İşlemi yeniden deneme stratejisi içerisinde asenkron çalıştırır.
            {
                await BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken); // ReadCommitted seviyesinde transaction başlatır.

                try
                {
                    var result = await action(); // Gönderilen işlemi çalıştırır ve sonucunu result değişkenine atar.
                    await CommitTransactionAsync(cancellationToken); // İşlem başarılıysa transaction işlemini onaylar.
                    return result; // İşlem sonucunu çağıran metoda geri döndürür.
                }
                catch (Exception) // İşlem sırasında oluşan hatayı yakalar.
                {
                    await RollbackTransactionAsyc(cancellationToken); // Hata oluştuğunda transaction işlemini geri alır.
                    throw; // Yakalanan hatayı üst katmana tekrar fırlatır.
                }
            });
        }

        public async Task RollbackTransactionAsyc(CancellationToken cancellationToken = default) // Transaction işlemini geri almak için metot tanımlar.
        {
            try
            {
                await _transaction.RollbackAsync(cancellationToken); // Yapılan transaction işlemlerini geri alır.
            }
            finally
            {
                _transaction?.Dispose(); // Transaction kaynağını temizler.
            }
        }
    }
}
