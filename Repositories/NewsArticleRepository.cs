using BusinessObjects.Models;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class NewsArticleRepository : INewsArticleRepository
    {
        private readonly NewsArticleDAO _dao;
        
        public NewsArticleRepository(NewsArticleDAO dao)
        {
            _dao = dao;
        }
        public void AddNewsArticle(NewsArticle article) => _dao.AddNewsArticle(article);

        public void DeleteNewsArticle(string id) => _dao.DeleteNewsArticle(id);

        public NewsArticle? GetNewsArticleById(string id) => _dao.GetNewsArticleById(id);

        public List<NewsArticle> GetNewsArticles(string? searchQuery, int? categoryId, bool sortByDateDesc)
        {
            return _dao.GetNewsArticles(searchQuery, categoryId, sortByDateDesc);
        }

        public void UpdateNewsArticle(NewsArticle article) => _dao.UpdateNewsArticle(article);

        public List<NewsArticle> GetNewsArticlesByAuthor(short authorId) => _dao.GetNewsArticlesByAuthor(authorId);
    }
}
