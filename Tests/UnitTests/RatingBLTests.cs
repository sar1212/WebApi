using Entity;
using Moq;
using Repository;
using Services;

namespace Tests.UnitTests
{
    public class RatingBLTests
    {
        [Fact]
        public async Task SaveRating_SavesTheRatingAndReturnsTheAffectedRows()
        {
            Rating rating = new Rating { Path = "/api/Products" };
            Mock<IRatingDL> ratingDL = new(MockBehavior.Strict);
            ratingDL.Setup(dl => dl.SaveRating(rating)).ReturnsAsync(1);

            int affectedRows = await new RatingBL(ratingDL.Object).SaveRating(rating);

            Assert.Equal(1, affectedRows);
            ratingDL.Verify(dl => dl.SaveRating(rating), Times.Once);
        }
    }
}
