using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessObjects.Models;

public partial class Category
{

    public Category()
    {
        InverseParentCategory = new HashSet<Category>();
        NewsArticles = new HashSet<NewsArticle>();
    }
    [Required(ErrorMessage = "Vui lòng chọn một danh mục")]
    [Range(1, short.MaxValue, ErrorMessage = "Vui lòng chọn một danh mục hợp lệ")]
    public short CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string CategoryDesciption { get; set; } = null!;

    public short? ParentCategoryId { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ICollection<Category> InverseParentCategory { get; set; } = new List<Category>();

    public virtual ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();


    public virtual Category? ParentCategory { get; set; }
}
