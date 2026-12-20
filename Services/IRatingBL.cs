using Entity;

namespace Services
{
    public interface IRatingBL
    {
        Task<int> SaveRating(Rating rating);
    }
}