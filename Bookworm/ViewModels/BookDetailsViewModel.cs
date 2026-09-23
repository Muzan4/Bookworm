using System.Collections.Generic;
using System.Security.Cryptography;
using Bookworm.Models;

namespace Bookworm.ViewModels
{
    public class BookDetailsViewModel
    {
        public Book? Book { get; set; }

        public IEnumerable<Book> RecommendedSimilarBooks { get; set; }
            = new List<Book>();

        public bool IsLiked { get; set; }
        public int? UserRating { get; set; }


        public IEnumerable<BookReviewViewModel> Reviews { get; set; }
            = new List<BookReviewViewModel>();

        public bool IsReading { get; set; }

        public int ReadingProgress { get; set; }

        public string ReadingStatus { get; set; } = string.Empty;
    }
}