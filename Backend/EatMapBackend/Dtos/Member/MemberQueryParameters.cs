namespace EatMapBackend.Dtos.Member
{
    public class MemberQueryParameters : PagingParameters
    {
        public string? Name { get; set; }
        public string? RoleCode { get; set; } // 新增角色代碼篩選
        public int? Level { get; set; }
        public DateTime? JoinDate { get; set; }
    }
}