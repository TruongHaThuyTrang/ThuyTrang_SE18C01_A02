using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Models;

namespace DataAccess
{
    public class NewsArticleDAO
    {
        private readonly FunewsManagementContext _context;

        public NewsArticleDAO(FunewsManagementContext context)
        {
            _context = context;
        }

        public List<NewsArticle> GetNewsArticles(string? searchQuery, int? categoryId, bool sortByDateDesc)
        {
            // Bắt đầu với một truy vấn cơ bản, chưa thực thi
            IQueryable<NewsArticle> query = _context.NewsArticles
                                                    .Include(na => na.Category)
                                                    .Include(na => na.CreatedBy)
                                                    .Where(na => na.NewsStatus == true);

            // 1. Áp dụng Filter theo Category
            if (categoryId.HasValue && categoryId > 0)
            {
                query = query.Where(na => na.CategoryId == categoryId.Value);
            }

            // 2. Áp dụng Search theo Title hoặc Content
            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(na => na.NewsTitle.Contains(searchQuery) ||
                                         na.NewsContent.Contains(searchQuery));
            }

            // 3. Áp dụng Sắp xếp
            if (sortByDateDesc)
            {
                query = query.OrderByDescending(na => na.CreatedDate);
            }
            else
            {
                query = query.OrderBy(na => na.CreatedDate);
            }

            // Cuối cùng, thực thi truy vấn và trả về kết quả
            return query.ToList();
        }

        public NewsArticle? GetNewsArticleById( string id)
        {
            return _context.NewsArticles.Include(na => na.Category)
                                        .Include(na => na.CreatedBy)
                                        .FirstOrDefault(na => na.NewsArticleId == id);
        }

        public void AddNewsArticle(NewsArticle newsArticle)
        {
            _context.NewsArticles.Add(newsArticle);
            _context.SaveChanges();
        }

        public void UpdateNewsArticle(NewsArticle article)
        {
            _context.Entry(article).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteNewsArticle(string id)
        {
            var article = _context.NewsArticles.Find(id);

            if(article != null)
            {
                article.NewsStatus = false;
                _context.Entry(article).State = EntityState.Modified;
                _context.SaveChanges();
            }
        }

        public List<NewsArticle> GetNewsArticlesByAuthor(short authorId)
        {
            return _context.NewsArticles
                           .Include(na => na.Category)
                           .Where(na => na.CreatedById == authorId )
                           .OrderByDescending(na => na.CreatedDate)
                           .ToList();
        }
    }
}
