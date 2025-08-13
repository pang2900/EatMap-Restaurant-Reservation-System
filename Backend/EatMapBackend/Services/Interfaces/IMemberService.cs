using EatMapBackend.Common;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Models;
using AdminDtos = EatMapBackend.Dtos.Admin;

namespace EatMapBackend.Services.Interfaces
{
    /// <summary>
    /// 會員服務介面
    /// </summary>
    public interface IMemberService
    {
        /// <summary>
        /// 獲取分頁會員列表
        /// </summary>
        Task<EnhancedPagedResult<MemberListItemDto>> GetMembersAsync(MemberQueryParameters queryParameters);
        
        /// <summary>
        /// 根據 ID 獲取會員
        /// </summary>
        Task<Member?> GetMemberByIdAsync(int id);
        
        /// <summary>
        /// 創建會員
        /// </summary>
        Task<Member> CreateMemberAsync(AdminDtos.CreateMemberDto dto);
        
        /// <summary>
        /// 更新會員狀態
        /// </summary>
        Task<Member> UpdateMemberStatusAsync(int id, AdminDtos.UpdateMemberStatusDto dto, int adminId);
        
        /// <summary>
        /// 獲取臨時會員列表
        /// </summary>
        Task<EnhancedPagedResult<Member>> GetTempMembersAsync(int page, int pageSize);
        
        /// <summary>
        /// 刪除會員
        /// </summary>
        Task<bool> DeleteMemberAsync(int id);
        
        /// <summary>
        /// 獲取會員詳細資料（包含登入資訊和操作日誌）
        /// </summary>
        Task<AdminDtos.MemberDetailDto?> GetMemberDetailAsync(int id);
        
        /// <summary>
        /// 獲取會員操作日誌
        /// </summary>
        Task<EnhancedPagedResult<AdminDtos.MemberActionLogDto>> GetMemberActionLogsAsync(AdminDtos.MemberActionLogQueryDto query);
        
        /// <summary>
        /// 獲取會員安全資訊
        /// </summary>
        Task<AdminDtos.MemberSecurityInfoDto?> GetMemberSecurityInfoAsync(int id);
        
        /// <summary>
        /// 重置會員登入狀態
        /// </summary>
        Task<bool> ResetMemberLoginAsync(int memberId, AdminDtos.ResetMemberLoginDto dto, int adminId);
        
        /// <summary>
        /// 解鎖會員帳號
        /// </summary>
        Task<bool> UnlockMemberAccountAsync(int memberId, int adminId);
    }
}