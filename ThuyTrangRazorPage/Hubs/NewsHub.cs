using Microsoft.AspNetCore.SignalR;

namespace ThuyTrangRazorPage.Hubs
{
    public class NewsHub : Hub
    {
        // Hàm này có thể để trống, hoặc dùng để thông báo khi có người kết nối
        public async Task SendNewsUpdate()
        {
            await Clients.All.SendAsync("ReceiveNewsUpdate");
        }
    }
}