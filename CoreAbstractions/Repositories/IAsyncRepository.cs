using CoreAbstractions.Paging;
using CoreDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CoreAbstractions.Repositories
{
    public interface IAsyncRepository<TEntity, TEntityId> : IQuery<TEntity> where TEntity : BaseEntity<TEntityId>
        //ilerde iki tür gelecek ve isimleri TEntity, TEntityId
        //where şartı konuldu = TEntityId değişkeni BaseEntity sınıfından türemeli : base entitiy içiersi ise ID ceratedate delete date update date
        //:TEntityId değişkenı burayı temsil eder 
    {
        //Task ile şarta uyan ilk entitiy denecek ve geriye TEntity tipinde bir nesne dönecek
        Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> //task ile geriye method işi bittiğinde geriye TEntity tipinde bir nesne dönecek : task asenkro programlama 
                                                                //Expression : ifadeyi parçalara ayırır : Func<TEntity, bool> Func<TEntity, bool> ise delegate fonksiyon . method ve BOOL DOĞRU YANLIŞ ifadeleri değişejkn olarak saklar 
            predicate, bool withDeleted = false, bool asNoTracking = false, bool useSplitQuery = false, 
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? customize = null, CancellationToken cancellationToken = default);
        //FUNC : Değer döndüren metotlar 

        //task ile işlem bittiğinde gerye TEntity turnde liste donecek  : expression ağaç yapısı : Func<TEntity, bool>> delegate fonksionu : geri kalanlar ilerde doldurulacak 
        Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate = null, bool withDeleted = false, bool asNoTracking = false, bool useSplitQuery = false, Func<IQueryable<TEntity>, IQueryable<TEntity>>? customize = null, CancellationToken cancellationToken = default);

        Task<IPaginate<TEntity>> GetPaginatedAsync(Expression<Func<TEntity, bool>> predicate, int pageIndex, int pageSize, bool withDeleted = false, bool asNoTracking = false, Func<IQueryable<TEntity>, IQueryable<TEntity>>? customize = null, CancellationToken cancellationToken = default); // Koşula uyan kayıtları sayfalama (sayfa numarası ve sayfa boyutu) bilgisiyle birlikte getirir.
        Task<TResult?> GetProjectedAsync<TResult>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, TResult>> selector, bool withDeleted = false, Func<IQueryable<TEntity>, IQueryable<TEntity>>? customize = null, CancellationToken cancellationToken = default); // Koşula uyan tek bir kaydı alır ve selector ile başka bir tipe (ör. DTO) dönüştürür.

        Task<List<TResult>> GetListProjectedAsync<TResult>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, TResult>> selector, bool withDeleted = false, Func<IQueryable<TEntity>, IQueryable<TEntity>>? customize = null, CancellationToken cancellationToken = default); // Koşula uyan kayıtları alır ve selector kullanarak dönüştürülmüş bir liste (List<TResult>) döner.

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate = null, bool withDeleted = false, CancellationToken cancellationToken = default); // Verilen koşula uyan en az bir kayıt olup olmadığını kontrol eder ve true/false döner.

        Task<TEntity> AddAsync(TEntity entity); // Veritabanına tek bir yeni varlık (entity) ekler ve eklenen kaydı döner.

        Task<ICollection<TEntity>> AddRangeAsync(ICollection<TEntity> entities); // Veritabanına birden fazla yeni varlığı toplu olarak ekler ve eklenen koleksiyonu döner.

        Task<TEntity> UpdateAsync(TEntity entity); // Mevcut bir varlığı günceller ve güncellenmiş kaydı döner.

        Task<ICollection<TEntity>> UpdateRangeAsync(ICollection<TEntity> entities); // Birden fazla mevcut varlığı toplu olarak günceller ve güncellenen koleksiyonu döner.

        Task<TEntity> DeleteAsync(TEntity entity, bool permanent = false, CancellationToken cancellationToken = default); // Bir varlığı siler (permanent false ise soft delete/yumuşak silme, true ise kalıcı silme uygular).

        Task<ICollection<TEntity>> DeleteRangeAsync(ICollection<TEntity> entities, bool permanent = false, CancellationToken cancellationToken = default); // Birden fazla varlığı toplu olarak siler (soft delete veya kalıcı silme seçeneğiyle).

    }
}
