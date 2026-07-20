using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories;
using BusinessObjects.Models;

namespace Services
{
    public interface INewsArticleService
    {
        List<NewsArticle> GetNewsArticles(string? searchQuery, int? categoryId, bool sortByDateDesc);
        NewsArticle? GetNewsArticleById(string id);
        void AddNewsArticle(NewsArticle article);
        void UpdateNewsArticle(NewsArticle article);
        void DeleteNewsArticle(string id);
        List<NewsArticle> GetNewsArticlesByAuthor(short authorId);
    }
}
