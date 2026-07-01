using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace Book.Service.Services;

public class WhatsAppService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private const string AiSensyUrl = "https://backend.aisensy.com/campaign/t1/api/v2";

    public WhatsAppService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<bool> SendBookingConfirmationAsync(
        string phoneNumber,
        string clientName,
        DateTime bookingDate,
        TimeSpan startTime,
        TimeSpan endTime,
        Guid bookingId,
        string status)
    {
        // تنظيف الرقم
        var cleanPhone = phoneNumber.Trim().Replace(" ", "");

        // إذا يبدأ بـ 00 بدل +
        if (cleanPhone.StartsWith("00"))
            cleanPhone = "+" + cleanPhone.Substring(2);

        // إذا ما فيه + أضفه
        if (!cleanPhone.StartsWith("+"))
            cleanPhone = "+" + cleanPhone;

        Console.WriteLine($"📱 Phone being sent: {cleanPhone}");

        var payload = new
        {
            apiKey       = _config["AiSensy:ApiKey"],
            campaignName = _config["AiSensy:CampaignName"],
            destination  = cleanPhone,
            userName     = clientName,
            templateParams = new List<string>
            {
                clientName,
                bookingDate.ToString("yyyy-MM-dd"),
                startTime.ToString(@"hh\:mm"),
                endTime.ToString(@"hh\:mm"),
                bookingId.ToString(),
                status
            }
        };

        var json     = JsonSerializer.Serialize(payload);
        var content  = new StringContent(json, Encoding.UTF8, "application/json");

        Console.WriteLine($"📤 Payload sent: {json}");

        var response = await _httpClient.PostAsync(AiSensyUrl, content);

        var responseBody = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"✅ AiSensy Status: {response.StatusCode}");
        Console.WriteLine($"✅ AiSensy Response: {responseBody}");

        return response.IsSuccessStatusCode;
    }
}