namespace ThuyTrangRazorPage.ViewModels
{
    public class NavigationItemViewModel
    {
        /// <summary>
        /// ID của danh mục (dùng string để tương thích Guid hoặc short)
        /// </summary>
        public required string Id { get; set; }

        /// <summary>
        /// ID của danh mục cha (null nếu là cấp gốc)
        /// </summary>
        public string? ParentId { get; set; }

        /// <summary>
        /// Tên hiển thị trên menu
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Link dẫn đến trang danh sách (ví dụ: /phim/the-loai/hanh-dong)
        /// </summary>
        public required string Url { get; set; }

        /// <summary>
        /// Danh sách các mục con (đệ quy)
        /// </summary>
        public List<NavigationItemViewModel> Children { get; set; } = new List<NavigationItemViewModel>();

        /// <summary>
        /// Kiểm tra xem có menu con hay không (dùng để hiển thị mũi tên xuống)
        /// </summary>
        public bool HasChildren => Children.Any();
    }
}
