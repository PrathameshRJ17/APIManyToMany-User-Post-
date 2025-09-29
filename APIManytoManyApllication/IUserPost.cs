using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIManytoMany.Application
{
    public  interface IUserPost<TEntity, TKey> where TEntity : class                          // pure generic interface
                                                where TKey : notnull,IEquatable<TKey>
    {
        Task<IEnumerable<TEntity>> gettAll();
        Task<TEntity> GetById(TKey id);
        Task<TEntity> Add(TEntity entity);
        Task update(TKey id, TEntity entity);
        Task Delete(TKey id);
        Task<TEntity> Addpostwithuser(TEntity entity, string username);

    }
}
