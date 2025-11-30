#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ICommunicationService _commService;

        public ChatHub(ICommunicationService commService)
        {
            _commService = commService;
        }

        /// <summary>
        /// Called when a new client connects.
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            // Lấy UserId từ token
            string? userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                // Thêm user này vào một "Group" (phòng) riêng
                // Tên Group = UserId của họ
                // Điều này cho phép chúng ta gửi tin nhắn cho 1 UserId cụ thể
                await Groups.AddToGroupAsync(Context.ConnectionId, userId);
            }

            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Method for a client to call to send a message to another user.
        /// </summary>
        /// <param name="receiverId">The User ID of the recipient.</param>
        /// <param name="content">The message content.</param>
        public async Task SendMessage(string receiverId, string content, string type = "Text", string? fileUrl = null)
        {
            string? senderId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId)) return;

            // Gọi hàm SaveMessage mới
            var savedMessage = await _commService.SaveMessageAsync(senderId, receiverId, content, type, fileUrl);

            await Clients.Group(receiverId).SendAsync("ReceiveMessage", savedMessage);
            await Clients.Caller.SendAsync("ReceiveMessage", savedMessage);
        }

        // THÊM HÀM: Sửa tin nhắn
        public async Task EditMessage(string messageId, string newContent, string receiverId)
        {
            string? senderId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(senderId)) return;

            var updatedMsg = await _commService.EditMessageAsync(messageId, senderId, newContent);
            if (updatedMsg != null)
            {
                // Gửi sự kiện "MessageUpdated" cho cả 2 bên
                await Clients.Group(receiverId).SendAsync("MessageUpdated", updatedMsg);
                await Clients.Caller.SendAsync("MessageUpdated", updatedMsg);
            }
        }

        // THÊM HÀM: Xóa tin nhắn
        public async Task DeleteMessage(string messageId, string receiverId)
        {
            string? senderId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(senderId)) return;

            var deletedMsg = await _commService.DeleteMessageAsync(messageId, senderId);
            if (deletedMsg != null)
            {
                // Gửi sự kiện "MessageDeleted" cho cả 2 bên
                await Clients.Group(receiverId).SendAsync("MessageDeleted", deletedMsg);
                await Clients.Caller.SendAsync("MessageDeleted", deletedMsg);
            }
        }
    }
}