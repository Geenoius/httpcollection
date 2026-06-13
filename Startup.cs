using Hangfire;
using HttpCollection.Common;
using HttpCollection.Filter;
using HttpCollection.MiddleWare;
using HttpCollection.Model;
using HttpCollection.Model.Config;
using IGeekFan.AspNetCore.Knife4jUI;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AppSettings = HttpCollection.Common.AppSettings;

namespace HttpCollection
{
    /// <summary>
    /// 
    /// </summary>
    public partial class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //全局静态变量直接绑定对象Appsettings，一旦绑定值之后，只有重启项目才会读取到新的配置信息
            Model.AppSettings.Init();

            //Appsettings 初始化全局访问配置文件对象，按需进行访问，不做默认绑定
            services.AddSingleton(new Common.AppSettings(Configuration));
            //配置读取appsettings.json文件信息
            services.ConfigureStartupConfig<CommonConfig>(Configuration.GetSection("CommonConfig"));
            //配置hangfire
            var enableHangfire = MyTypeConverter.ConvertTo<bool>(AppSettings.appConfig("ServerEnableList:EnableHangfire"));
            if (enableHangfire)
            {
                services.SetHangfire();
            }
            services.AddHealthChecks();
            services.AddControllers(op =>
                {
                    // 全局异常处理,如果是针对405这种错误，就直接被http拦截，而不是系统，统一拦截处理
                    //op.Filters.Add<GlobalExceptionFilter>();
                    op.Conventions.Add(new RouteTokenTransformerConvention(new SlugifyParameterTransformer()));
                })
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(e => e.Value.Errors.Count > 0)
                            .Select(e => new
                            {
                                Field = e.Key,
                                Messages = e.Value.Errors.Select(err => err.ErrorMessage)
                            }).ToList();

                        //读取缓存的内容信息--注意一般是json字符串，不处理文件上传的信息
                        var body = context.HttpContext.Items["RequestBody"] as string;
                        var rps = new
                        {
                            isSuccess = false,
                            message = $"参数校验失败",
                            requestBody = body
                        };
                        return new OkObjectResult(rps);
                    };
                })
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                    options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                    //options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                    options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;
                });
            services.AddHttpClient();
            services.AddHttpClient<DemoHttpClient>();

            var corsConfig = new CorsConfig();
            Configuration.GetSection("CorsConfig").Bind(corsConfig);
            if (corsConfig.EnableCors)
            {
                services.AddCors(options =>
                {
                    options.AddPolicy("DefaultCorsPolicy", builder =>
                    {
                        if (corsConfig.AllowedOrigins != null && corsConfig.AllowedOrigins.Length > 0)
                        {
                            builder.WithOrigins(corsConfig.AllowedOrigins);
                        }
                        else
                        {
                            builder.AllowAnyOrigin();
                        }

                        if (corsConfig.AllowedMethods != null && corsConfig.AllowedMethods.Length > 0)
                        {
                            builder.WithMethods(corsConfig.AllowedMethods);
                        }
                        else
                        {
                            builder.AllowAnyMethod();
                        }

                        if (corsConfig.AllowedHeaders != null && corsConfig.AllowedHeaders.Length > 0)
                        {
                            if (corsConfig.AllowedHeaders.Contains("*"))
                            {
                                builder.AllowAnyHeader();
                            }
                            else
                            {
                                builder.WithHeaders(corsConfig.AllowedHeaders);
                            }
                        }
                        else
                        {
                            builder.AllowAnyHeader();
                        }

                        if (corsConfig.AllowCredentials)
                        {
                            builder.AllowCredentials();
                        }
                        else
                        {
                            builder.DisallowCredentials();
                        }
                    });
                });
            }

            //配置swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "API V1", Version = "v1" });
                c.AddServer(new OpenApiServer()
                {
                    Url = "",
                    Description = "vvv"
                });
                c.CustomOperationIds(apiDesc =>
                {
                    var controllerAction = apiDesc.ActionDescriptor as ControllerActionDescriptor;
                    return controllerAction.ControllerName + "-" + controllerAction.ActionName;
                });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //统一的错误页面展示，或者可以根据指定的其他方式进行处理
            //error对应的一个控制器路由地址就行了,当然也可以是页面的错误提示了
            // app.UseExceptionHandler("/error");

            //用于记录所有body里的内容信息，便于处理modelValidate导致无法获取到请求的数据信息处理，同样集成到全局异常捕捉里记录
            //app.Use(async (context, next) =>
            //{
            //    context.Request.EnableBuffering();
            //    context.Request.Body.Position = 0;
            //    using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8,
            //               detectEncodingFromByteOrderMarks: false, leaveOpen: true))
            //    {
            //        var body = await reader.ReadToEndAsync();
            //        context.Items["RequestBody"] = body;
            //        context.Request.Body.Position = 0;
            //    }

            //    await next();
            //});

            // 全局异常处理中间件
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "application/json";

                    var feature = context.Features.Get<IExceptionHandlerPathFeature>();
                    var exception = feature?.Error;
                    //读取缓存的内容信息--注意一般是json字符串，不处理文件上传的信息
                    var body = context.Items["RequestBody"] as string;
                    await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                    {
                        StatusCode = 500,
                        Message = "内部服务器错误",
                        ErrorDetails = env.IsDevelopment() ? exception?.ToString() : "请联系管理员"
                    }));
                });
            });

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                  ForwardedHeaders.XForwardedProto |
                  ForwardedHeaders.XForwardedHost,

                // 可选：限制可信代理（安全加固）一般配置内网ip或者127.0.0.1
                // KnownNetworks = { new IPNetwork(IPAddress.Parse("172.16.0.0"), 12) },
                KnownProxies = { IPAddress.Parse("127.0.0.1") }
            });
            // 注册请求日志中间件（关键：放在UseRouting之前）
            app.UseRequestLogging();

            var tmpAuthSwagger = Common.AppSettings.appConfig("AuthAccount", "Swagger").Split(':');
            var tmpAuthHangfire = Common.AppSettings.appConfig("AuthAccount", "Hangfire").Split(':');

            app.UseHttpsRedirection();

            // 启用Hangfire监控面板,并且加上登录验证
            var enableHangfire = MyTypeConverter.ConvertTo<bool>(AppSettings.appConfig("ServerEnableList:EnableHangfire"));
            if (enableHangfire)
            {
                app.UseHangfireDashboard("/job", new DashboardOptions
                {
                    Authorization = new[] { new HangfireDashboardAuthFilter(tmpAuthHangfire[0], tmpAuthHangfire[1]) }
                });
            }
            

            app.UseRouting();

            var corsConfig = new CorsConfig();
            Configuration.GetSection("CorsConfig").Bind(corsConfig);
            if (corsConfig.EnableCors)
            {
                app.UseCors("DefaultCorsPolicy");
            }

            //引入接口签名校验
            app.UseSignatureValidation();

            app.UseAuthentication();

            app.UseBasicAuthMiddleware("/index.html", tmpAuthSwagger[0], tmpAuthSwagger[1]);

            app.UseAuthorization();

            app.UseSwagger();

            app.UseKnife4UI(c =>
            {
                c.RoutePrefix = ""; // serve the UI at root
                c.SwaggerEndpoint("/v1/api-docs", "V1 Docs");
            });

            // 全局异常，中间件捕捉
            //app.UseExceptionHandlerMiddleware();
            //app.UseCustomExceptionHandler();

            //幂等性中间件
            //app.UseIdempotencyMiddleware();
            if (corsConfig.EnableCors && corsConfig.StaticFileCorsPaths != null && corsConfig.StaticFileCorsPaths.Length > 0)
            {
                app.UseStaticFileCors(corsConfig.AllowedOrigins, corsConfig.StaticFileCorsPaths);
            }
            app.UseStaticFiles();
            
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHealthChecks("healthz");
                endpoints.MapSwagger("{documentName}/api-docs");
            });
        }
    }

    //建一个类
    public class SlugifyParameterTransformer : IOutboundParameterTransformer
    {
        public string TransformOutbound(object value)
        {
            if (value == null)
            {
                return null;
            }

            return Regex.Replace(value.ToString()!,
                "([a-z])([A-Z])",
                "$1-$2",
                RegexOptions.CultureInvariant,
                TimeSpan.FromMilliseconds(100)).ToLowerInvariant();
        }
    }
}