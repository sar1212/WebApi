using Entity;

namespace Repository
{
    public interface IRatingDL
    {
        Task<int> SaveRating(Rating rating);
    }
}
