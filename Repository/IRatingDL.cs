using System;
using System.Collections.Generic;
using System.Text;
using Entity;
namespace Repository
{
    public interface IRatingDL
    {
        Task<int> SaveRating(Rating rating);
    }
}
