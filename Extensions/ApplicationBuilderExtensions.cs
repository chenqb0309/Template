using FastEndpoints;
using FastEndpoints.Swagger;
using Template.Middleware;

namespace Template.Extensions;

/// <summary>
/// 應用程式管道配置擴充方法
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// 配置中介軟體管道
    /// </summary>
    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        // Development 環境配置
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            
            // Swagger UI
            app.UseSwaggerGen();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        // 全域異常處理中介軟體
        app.UseMiddleware<GlobalExceptionMiddleware>();

        // HTTPS 重定向
        app.UseHttpsRedirection();

        // 靜態檔案
        app.UseStaticFiles();

        // 路由
        app.UseRouting();

        // 認證 & 授權
        app.UseAuthentication();
        app.UseAuthorization();

        // FastEndpoints
        app.UseFastEndpoints();

        // Blazor
        app.MapBlazorHub();
        app.MapFallbackToPage("/_Host");

        return app;
    }
}
