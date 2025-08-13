using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Linq;
using EatMapBackend.Dtos.Member;

namespace EatMapBackend.Services
{
    public class TextAnalysisResult
    {
        public List<string> BlocklistsMatch { get; set; } = new List<string>();
        public List<CategoryAnalysis> CategoriesAnalysis { get; set; } = new List<CategoryAnalysis>();
        public int MaxSeverity { get; set; }
        public List<string> ViolationTypes { get; set; } = new List<string>();
        public string? ErrorMessage { get; set; }
    }

    public class CategoryAnalysis
    {
        [System.Text.Json.Serialization.JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;
        
        [System.Text.Json.Serialization.JsonPropertyName("severity")]
        public int Severity { get; set; }
    }

    public interface ITextAnalysisService
    {
        Task<TextAnalysisResult> AnalyzeTextAsync(string text);
    }

    public class TextAnalysisService : ITextAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TextAnalysisService> _logger;

        public TextAnalysisService(HttpClient httpClient, IConfiguration configuration, ILogger<TextAnalysisService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<TextAnalysisResult> AnalyzeTextAsync(string text)
        {
            try
            {
                var endpoint = _configuration["AzureAI:ContentSafety:Endpoint"];
                var key = _configuration["AzureAI:ContentSafety:Key"];

                if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
                {
                    _logger.LogWarning("Azure Content Safety 設定缺失");
                    return new TextAnalysisResult
                    {
                        ErrorMessage = "Azure Content Safety configuration is missing"
                    };
                }

                var requestBody = new
                {
                    text = text
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", key);

                var apiUrl = $"{endpoint}/contentsafety/text:analyze?api-version=2023-10-01";
                var response = await _httpClient.PostAsync(apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Content Safety API error: {StatusCode}, {Error}", response.StatusCode, errorContent);
                    return new TextAnalysisResult
                    {
                        ErrorMessage = $"API call failed: {response.StatusCode}"
                    };
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                
                var result = JsonSerializer.Deserialize<ContentSafetyResponse>(responseContent);

                if (result == null)
                {
                    _logger.LogError("無法解析 API 回應");
                    return new TextAnalysisResult
                    {
                        ErrorMessage = "Failed to parse API response"
                    };
                }

                var maxSeverity = result.CategoriesAnalysis?.Max(c => c.Severity) ?? 0;
                var violationTypes = result.CategoriesAnalysis?
                    .Where(c => c.Severity > 0)
                    .Select(c => c.Category)
                    .ToList() ?? new List<string>();

                return new TextAnalysisResult
                {
                    BlocklistsMatch = result.BlocklistsMatch ?? new List<string>(),
                    CategoriesAnalysis = result.CategoriesAnalysis ?? new List<CategoryAnalysis>(),
                    MaxSeverity = maxSeverity,
                    ViolationTypes = violationTypes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing text with Content Safety API");
                return new TextAnalysisResult
                {
                    ErrorMessage = $"Analysis failed: {ex.Message}"
                };
            }
        }
    }

    public class ContentSafetyResponse
    {
        [System.Text.Json.Serialization.JsonPropertyName("blocklistsMatch")]
        public List<string>? BlocklistsMatch { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("categoriesAnalysis")]
        public List<CategoryAnalysis>? CategoriesAnalysis { get; set; }
    }
} 