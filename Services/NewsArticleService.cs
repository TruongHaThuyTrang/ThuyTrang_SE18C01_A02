using BusinessObjects.Models;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly INewsArticleRepository _repo;

        public NewsArticleService(INewsArticleRepository repo)
        {
            _repo = repo;
        }

        public void AddNewsArticle(NewsArticle article) => _repo.AddNewsArticle(article);

        public void DeleteNewsArticle(string id) => _repo.DeleteNewsArticle(id);
        public NewsArticle? GetNewsArticleById(string id) => _repo.GetNewsArticleById(id);

        public List<NewsArticle> GetNewsArticles(string? searchQuery, int? categoryId, bool sortByDateDesc)
        {
            return _repo.GetNewsArticles(searchQuery, categoryId, sortByDateDesc);
        }

        public void UpdateNewsArticle(NewsArticle article) => _repo.UpdateNewsArticle(article);
        public List<NewsArticle> GetNewsArticlesByAuthor(short authorId) => _repo.GetNewsArticlesByAuthor(authorId);
    }
}
