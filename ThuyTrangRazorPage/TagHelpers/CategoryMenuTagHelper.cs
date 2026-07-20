using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using BusinessObjects.Models;
using System.Collections.Generic;
using System.Linq;

namespace ThuyTrangRazorPage.TagHelpers  // thay bằng namespace project của bạn
{
    [HtmlTargetElement("category-menu")]
    public class CategoryMenuTagHelper : TagHelper
    {
        [HtmlAttributeName("categories")]
        public IEnumerable<Category> Categories { get; set; } = Enumerable.Empty<Category>();

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "ul";
            output.Attributes.Add("class", "dropdown-menu w-100");

            // Item "No Parent"
            var liNoParent = new TagBuilder("li");
            var aNoParent = new TagBuilder("a");
            aNoParent.AddCssClass("dropdown-item");
            aNoParent.Attributes.Add("href", "#");
            aNoParent.Attributes.Add("data-id", "");
            aNoParent.InnerHtml.Append("-- No Parent (Root Level) --");
            liNoParent.InnerHtml.AppendHtml(aNoParent);
            output.Content.AppendHtml(liNoParent);

            // Render các category đệ quy
            RenderCategories(output.Content, Categories, 0);
        }

        private void RenderCategories(TagHelperContent content, IEnumerable<Category> categories, int level)
        {
            foreach (var cat in categories ?? Enumerable.Empty<Category>())
            {
                bool hasChildren = cat.InverseParentCategory?.Any() == true;

                var li = new TagBuilder("li");
                if (hasChildren)
                {
                    li.AddCssClass("dropdown-submenu");
                }

                var a = new TagBuilder("a");
                a.AddCssClass("dropdown-item");
                if (hasChildren)
                {
                    a.AddCssClass("dropdown-toggle");
                    a.Attributes.Add("data-bs-toggle", "dropdown");
                    a.Attributes.Add("data-bs-display", "static");
                }
                a.Attributes.Add("href", "#");
                a.Attributes.Add("data-id", cat.CategoryId.ToString());
                a.InnerHtml.Append(cat.CategoryName ?? "Unnamed");

                li.InnerHtml.AppendHtml(a);

                if (hasChildren && cat.InverseParentCategory != null)
                {
                    var subUl = new TagBuilder("ul");
                    subUl.AddCssClass("dropdown-menu");

                    // Tạo TagHelperContent tạm để render đệ quy
                    var subContent = new DefaultTagHelperContent();

                    // Render đệ quy vào subContent (không phải InnerHtml)
                    RenderCategories(subContent, cat.InverseParentCategory, level + 1);

                    // Sau khi render xong → append subContent vào InnerHtml của subUl
                    subUl.InnerHtml.AppendHtml(subContent);

                    // Append toàn bộ subUl (đã có nội dung con) vào li
                    li.InnerHtml.AppendHtml(subUl);
                }

                // Append li hoàn chỉnh vào content chính
                content.AppendHtml(li);
            }
        }
    }
}