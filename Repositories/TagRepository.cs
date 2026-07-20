using BusinessObjects.Models;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly TagDAO _dao;

        public TagRepository(TagDAO dao)
        {
            _dao = dao;
        }

        public void AddTag(Tag tag) => _dao.AddTag(tag);
        public void DeleteTag(int id) => _dao.DeleteTag(id);
        public Tag? GetTagById(int id) => _dao.GetTagById(id);
        public List<Tag> GetTags() => _dao.GetTags();
        public void UpdateTag(Tag tag) => _dao.UpdateTag(tag);
    }
}
