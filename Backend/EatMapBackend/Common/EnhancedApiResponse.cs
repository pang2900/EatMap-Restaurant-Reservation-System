using System.Diagnostics;

namespace EatMapBackend.Common
{
    /// <summary>
    /// 增強版統一 API 回應格式
    /// </summary>
    /// <typeparam name="T">資料類型</typeparam>
    public class EnhancedApiResponse<T>
    {
        /// <summary>
        /// 操作是否成功
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// 回應訊息
        /// </summary>
        public string Message { get; set; } = string.Empty;
        
        /// <summary>
        /// 回應資料
        /// </summary>
        public T? Data { get; set; }
        
        /// <summary>
        /// 錯誤詳細資訊
        /// </summary>
        public object? Errors { get; set; }
        
        /// <summary>
        /// 時間戳記
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 追蹤 ID (用於日誌追蹤)
        /// </summary>
        public string? TraceId { get; set; }
        
        /// <summary>
        /// 建立成功回應
        /// </summary>
        public static EnhancedApiResponse<T> CreateSuccess(T data, string message = "操作成功")
        {
            return new EnhancedApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                TraceId = Activity.Current?.Id
            };
        }
        
        /// <summary>
        /// 建立失敗回應
        /// </summary>
        public static EnhancedApiResponse<T> CreateFailure(string message, object? errors = null)
        {
            return new EnhancedApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors,
                TraceId = Activity.Current?.Id
            };
        }
    }

    /// <summary>
    /// 統一的分頁結果格式
    /// </summary>
    /// <typeparam name="T">資料項目類型</typeparam>
    public class EnhancedPagedResult<T>
    {
        /// <summary>
        /// 資料項目列表
        /// </summary>
        public List<T> Items { get; set; } = new();
        
        /// <summary>
        /// 總筆數
        /// </summary>
        public int TotalCount { get; set; }
        
        /// <summary>
        /// 當前頁碼
        /// </summary>
        public int PageNumber { get; set; }
        
        /// <summary>
        /// 每頁筆數
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// 總頁數
        /// </summary>
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        
        /// <summary>
        /// 是否有上一頁
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;
        
        /// <summary>
        /// 是否有下一頁
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;
        
        /// <summary>
        /// 分頁資訊
        /// </summary>
        public PaginationInfo Pagination => new()
        {
            CurrentPage = PageNumber,
            TotalPages = TotalPages,
            PageSize = PageSize,
            TotalCount = TotalCount,
            HasPrevious = HasPreviousPage,
            HasNext = HasNextPage,
            StartIndex = (PageNumber - 1) * PageSize + 1,
            EndIndex = Math.Min(PageNumber * PageSize, TotalCount)
        };
        
        public EnhancedPagedResult() { }
        
        public EnhancedPagedResult(List<T> items, int totalCount, int pageNumber, int pageSize)
        {
            Items = items;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
    }

    /// <summary>
    /// 分頁資訊
    /// </summary>
    public class PaginationInfo
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }
        public int StartIndex { get; set; }
        public int EndIndex { get; set; }
    }
}