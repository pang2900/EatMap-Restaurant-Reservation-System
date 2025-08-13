using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using EatMapBackend.Dtos.Member;

namespace EatMapBackend.Services
{
    public class ImageAnalysisResult
    {
        public bool IsRelated { get; set; }
        public string? Description { get; set; }
        public List<string>? ContentTags { get; set; }
        public double Confidence { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public interface IImageAnalysisService
    {
        Task<ImageAnalysisResult> AnalyzeImageAsync(string imageUrl);
        Task<ImageAnalysisResult> AnalyzeImageFromFileAsync(string filePath);
    }

    public class ImageAnalysisService : IImageAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImageAnalysisService> _logger;

        public ImageAnalysisService(HttpClient httpClient, IConfiguration configuration, ILogger<ImageAnalysisService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ImageAnalysisResult> AnalyzeImageAsync(string imageUrl)
        {
            try
            {
                var endpoint = _configuration["AzureAI:ComputerVision:Endpoint"];
                var key = _configuration["AzureAI:ComputerVision:Key"];

                if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
                {
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = "Azure Computer Vision configuration is missing"
                    };
                }

                var requestBody = new
                {
                    url = imageUrl
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", key);

                var apiUrl = $"{endpoint}/vision/v3.2/analyze?visualFeatures=Description,Tags&language=en";
                var response = await _httpClient.PostAsync(apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Computer Vision API error: {StatusCode}, {Error}", response.StatusCode, errorContent);
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = $"API call failed: {response.StatusCode}"
                    };
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                
                ComputerVisionResponse? result = null;
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    result = JsonSerializer.Deserialize<ComputerVisionResponse>(responseContent, options);
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "JSON deserialization failed: {ErrorMessage}", jsonEx.Message);
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = $"JSON deserialization failed: {jsonEx.Message}"
                    };
                }

                if (result == null)
                {
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = "Failed to parse API response"
                    };
                }

                // 判斷是否為食物相關
                var isRelated = IsFoodRelated(result.Description?.Captions?.FirstOrDefault()?.Text, result.Tags);
                
                // 計算信心度（使用標籤的信心度平均值）
                var confidence = result.Tags?.Any() == true ? 
                    result.Tags.Average(t => t.Confidence) : 0.0;

                return new ImageAnalysisResult
                {
                    IsRelated = isRelated,
                    Description = result.Description?.Captions?.FirstOrDefault()?.Text,
                    ContentTags = result.Tags?.Select(t => t.Name).ToList(),
                    Confidence = confidence
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing image with Computer Vision API");
                return new ImageAnalysisResult
                {
                    ErrorMessage = $"Analysis failed: {ex.Message}"
                };
            }
        }

        public async Task<ImageAnalysisResult> AnalyzeImageFromFileAsync(string filePath)
        {
            try
            {
                var endpoint = _configuration["AzureAI:ComputerVision:Endpoint"];
                var key = _configuration["AzureAI:ComputerVision:Key"];

                if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
                {
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = "Azure Computer Vision configuration is missing"
                    };
                }

                if (!File.Exists(filePath))
                {
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = "Image file not found"
                    };
                }

                // 讀取圖片檔案
                var imageBytes = await File.ReadAllBytesAsync(filePath);
                var content = new ByteArrayContent(imageBytes);
                
                // 設置正確的 Content-Type - 使用 application/octet-stream
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", key);

                // 使用與前端相同的請求參數格式
                var apiUrl = $"{endpoint}/vision/v3.2/analyze?visualFeatures=description,tags";
                var response = await _httpClient.PostAsync(apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Computer Vision API error: {StatusCode}, {Error}", response.StatusCode, errorContent);
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = $"API call failed: {response.StatusCode}"
                    };
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                
                ComputerVisionResponse? result = null;
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    result = JsonSerializer.Deserialize<ComputerVisionResponse>(responseContent, options);
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "JSON deserialization failed: {ErrorMessage}", jsonEx.Message);
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = $"JSON deserialization failed: {jsonEx.Message}"
                    };
                }

                if (result == null)
                {
                    return new ImageAnalysisResult
                    {
                        ErrorMessage = "Failed to parse API response"
                    };
                }

                // 判斷是否為食物相關
                var isRelated = IsFoodRelated(result.Description?.Captions?.FirstOrDefault()?.Text, result.Tags);
                
                // 計算信心度（使用標籤的信心度平均值）
                var confidence = result.Tags?.Any() == true ? 
                    result.Tags.Average(t => t.Confidence) : 0.0;

                return new ImageAnalysisResult
                {
                    IsRelated = isRelated,
                    Description = result.Description?.Captions?.FirstOrDefault()?.Text,
                    ContentTags = result.Tags?.Select(t => t.Name).ToList(),
                    Confidence = confidence
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing image file with Computer Vision API");
                return new ImageAnalysisResult
                {
                    ErrorMessage = $"Analysis failed: {ex.Message}"
                };
            }
        }

        private bool IsFoodRelated(string? description, List<VisionTag>? tags)
        {
            if (string.IsNullOrEmpty(description) && (tags == null || !tags.Any()))
            {
                return false;
            }

            // 食物相關關鍵字
            var foodKeywords = new[]
            {
                "food", "meal", "dish", "cuisine", "restaurant", "dining", "eating", "cooking",
                "pasta", "pizza", "burger", "sandwich", "salad", "soup", "rice", "noodles",
                "meat", "chicken", "beef", "pork", "fish", "seafood", "vegetable", "fruit",
                "dessert", "cake", "ice cream", "coffee", "tea", "drink", "beverage",
                "breakfast", "lunch", "dinner", "snack", "appetizer", "main course",
                "side dish", "sauce", "spice", "herb", "ingredient", "recipe"
            };

            // 檢查描述
            if (!string.IsNullOrEmpty(description))
            {
                var descriptionLower = description.ToLower();
                
                foreach (var keyword in foodKeywords)
                {
                    if (descriptionLower.Contains(keyword))
                    {
                        return true;
                    }
                }
            }

            // 檢查標籤
            if (tags != null && tags.Any())
            {
                var tagNames = tags.Select(t => t.Name.ToLower()).ToList();
                
                foreach (var keyword in foodKeywords)
                {
                    foreach (var tag in tagNames)
                    {
                        if (tag.Contains(keyword))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }

    public class ComputerVisionResponse
    {
        [JsonPropertyName("description")]
        public VisionDescription? Description { get; set; }
        
        [JsonPropertyName("tags")]
        public List<VisionTag>? Tags { get; set; }
        
        [JsonPropertyName("requestId")]
        public string? RequestId { get; set; }
        
        [JsonPropertyName("metadata")]
        public VisionMetadata? Metadata { get; set; }
        
        [JsonPropertyName("modelVersion")]
        public string? ModelVersion { get; set; }
    }

    public class VisionDescription
    {
        [JsonPropertyName("tags")]
        public List<string>? Tags { get; set; }
        
        [JsonPropertyName("captions")]
        public List<VisionCaption>? Captions { get; set; }
    }

    public class VisionCaption
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
        
        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }
    }

    public class VisionTag
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }
    }

    public class VisionMetadata
    {
        [JsonPropertyName("height")]
        public int Height { get; set; }
        
        [JsonPropertyName("width")]
        public int Width { get; set; }
        
        [JsonPropertyName("format")]
        public string? Format { get; set; }
    }
} 