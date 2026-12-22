using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    // Properties instead of a positional record, so that a value missing from the query string keeps its default.
    public record ProductFilterDTO
    {
        private const int MaxPosition = 1_000_000;
        private const int MaxPageSize = 100;
        private const int DefaultPageSize = 20;

        /// <summary>Page number, starting from 1.</summary>
        [Range(1, MaxPosition)]
        public int Position { get; init; } = 1;

        /// <summary>Number of products in a page.</summary>
        [Range(1, MaxPageSize)]
        public int Skip { get; init; } = DefaultPageSize;

        public double? MinPrice { get; init; }

        public double? MaxPrice { get; init; }

        public string? Desc { get; init; }

        public int[] CategoryIds { get; init; } = [];
    }
}
