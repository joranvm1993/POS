using POS.Application.Commons.Bases.Request;

namespace POS.Infraestructure.Helpers
{
    public static class PaginateQuery
    {
        public static IQueryable<T> Paginate<T>(this IQueryable<T> queryable, BasePaginationRequest request) where T : class 
        { 
            return queryable.Skip((request.NumPage - 1) * request.Records).Take(request.Records);
        }
    }
}
