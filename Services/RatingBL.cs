using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using Repository;

namespace Services
{
    public class RatingBL : IRatingBL
    {
        IRatingDL _ratingDL;
        public RatingBL(IRatingDL ratingDL)
        {
            _ratingDL = ratingDL;
        }

        public async Task<int> SaveRating(Rating rating)
        {
           return await _ratingDL.SaveRating(rating);
        }
    }
}
