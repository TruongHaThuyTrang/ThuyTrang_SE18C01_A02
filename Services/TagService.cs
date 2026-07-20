using BusinessObjects.Models;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TagService: ITagService
    {
        private readonly ITagRepository _repo;

        public TagService(ITagRepository repo)
        {
            _repo = repo;
        }

        public void AddTag(Tag tag) => _repo.AddTag(tag);
        public void DeleteTag(int id) => _repo.DeleteTag(id);
        public Tag? GetTagById(int id) => _repo.GetTagById(id);
        public List<Tag> GetTags() => _repo.GetTags();
        public void UpdateTag(Tag tag) => _repo.UpdateTag(tag);
    }
}
