# http-collection
整体的工具类可以参考**Masuit.Tools.Core** 开源的工具箱

## 介绍
整理http相关的使用信息

## 内容更新
- [X] 2026年5月20日15:48:42，跨域配置，支持静态资源文件路径以及指定控制器或者action允许跨域访问配置，增加了前端界面通过url文件链接的下载处理方式
[跨域配置](#cors跨域配置)
- [X] 【🚩】都用这个方式读取配置文件，增加Common.Appsettings 配置文件读取，可按需读取，支持json文件直接更改之后，重新获取最新数据

## 内容更新
- [X] httpclient
- [X] webapi实体映射关系对应处理
- [X] 日志记录系统：**Nlog->Common->LogUtil**
- [X] 统一接口定义：驼峰拆分规则， GetData->get-data **SlugifyParameterTransformer**
- [X] 全局统一api响应格式->正常请求和异常捕捉，其实已经实现了
- [X] 全局统一异常返回处理，中间件或者异常过滤器实现，基于内置的exceptionHandler，UseCustomExceptionHandler
- [ ] 采用一些中间件进行同步操作
- [X] 集成swagger,并且使用knife4UI,加上基本的验证：登录验证通过之后，才能访问api文档
- [X] Stream流请求和响应处理
- [X] appsettings读取操作**ConfigurationController**,基于GetSection进行实体类自动映射
- [X] 接口幂等性处理，简单中间件实现方案**IdempotencyMiddleware**
- [X] 增加jsonnet的全局序列化调用处理
- [X] 增加获取IP地址的方法（包括可以获取到代理ip地址，比如nginx）**GetRealRemoteIP**

### 2025-09-15
- 增加Aes加密解密方法，用于敏感数据加解密处理


## 其他功能集成
- [X] 集成gitee的接口基本信息调用
## 软件架构
软件架构说明

## appsettings读取
默认情况下， **appsettins会自动reload文件更改保存之后，就会自动刷新数据内容**
，适用于（实时读取解析的场景，改了就直接生效，不用重启）
，如果是静态变量存储的（自然就不会更新了）

另一个是整体的appsettings.json直接全部挂载到对象上，参考实体类**Appsettings.cs**

## swagger登录认证

```csharp
	app.UseAuthentication();
	// 中间件，注意位置，一定处于认证授权之间，useSwagger之前，进行拦截校验
	// 默认配置的账号 doc 123456
	app.UseSwaggerAuthorized();

	app.UseAuthorization();

	app.UseSwagger();

	app.UseKnife4UI(c =>
	{
		c.RoutePrefix = ""; // serve the UI at root
		c.SwaggerEndpoint("/v1/api-docs", "V1 Docs");
	});
```

## 日志记录配置

1. 引入包：Nlog
**这个对应的是DBProvider，不同的DB需要对应的Provider**<PackageReference Include="Microsoft.Data.SqlClient" Version="5.2.1" />
<PackageReference Include="NLog" Version="5.3.2" />
<PackageReference Include="NLog.Database" Version="5.3.2" />
<PackageReference Include="NLog.Extensions.Logging" Version="5.3.11" />
<PackageReference Include="NLog.Web.AspNetCore" Version="5.3.11" />
2. Progam.cs , 进行基本配置
3. 全局定义使用Nlog, Common->NlogUtil.cs 

## 全局异常捕捉

两种方式都可以，目前的话，采用filter简单些，写的代码少
```csharp
// 全局异常处理,如果是针对405这种错误，就直接被http拦截，而不是系统，统一拦截处理
op.Filters.Add<GlobalExceptionFilter>();

// 全局异常，中间件捕捉
//app.UseExceptionHandlerMiddleware();

```

## 增加jsonnet的全局序列化调用处理

```charp
// startup
 services.AddControllers(op =>
            {
                // 全局异常处理,如果是针对405这种错误，就直接被http拦截，而不是系统，统一拦截处理
                //op.Filters.Add<GlobalExceptionFilter>();
                op.Conventions.Add(new RouteTokenTransformerConvention(new SlugifyParameterTransformer()));
            })
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                //options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;
            });
//controller
// 需要先注入
 private readonly IOptions<MvcNewtonsoftJsonOptions> _optionsJson;

        public ConfigurationController(IOptions<MvcNewtonsoftJsonOptions> optionsJson )
        {
            _optionsJson = optionsJson;
        }
//手动指定，返回字符串的情况
[HttpGet]
        public string TestJsonDateTimeFormat()
        {
            var x = new Model.JsonDateTimeFormatDemo
            {
                NickName="jack",
                BirthDay = DateTime.Now
            };
            return JsonConvert.SerializeObject(x,_optionsJson.Value.SerializerSettings);
        }
//默认返回，不进行明确指定，默认调用配置的格式进行显示
[HttpGet]
        public Model.JsonDateTimeFormatDemo TestJsonDateTimeFormat()
        {
            var x = new Model.JsonDateTimeFormatDemo
            {
                NickName="jack",
                BirthDay = DateTime.Now
            };
            return x;
        }
```

## mermaid功能测试

```mermaid
flowchart TD
    A[Hard edge] --> B(Round edge)
    B --> C{Decision}
    C -->|One| D[Result one]
    C -->|Two| E[Result two]
```

## CORS跨域配置

本项目提供两种 CORS 跨域处理方式，分别针对 **API 控制器** 和 **静态文件**，可按需独立启用。

### 1. API 控制器跨域

基于 ASP.NET Core 内置的 CORS 策略，通过 `[AllowCors]` 特性按需启用。

#### 配置说明

在 `appsettings.json` 中配置：

```json
"CorsConfig": {
  "EnableCors": true,
  "AllowedOrigins": [
    "http://localhost:3000",
    "http://localhost:8080",
    "https://yourdomain.com"
  ],
  "AllowedMethods": [
    "GET", "POST", "PUT", "DELETE", "OPTIONS", "PATCH"
  ],
  "AllowedHeaders": ["*"],
  "AllowCredentials": true
}
```

#### 使用方式

```csharp
// 整个控制器启用 CORS
[AllowCors]
[ApiController]
public class MyController : ControllerBase { }

// 单个 Action 启用 CORS
[HttpGet]
[AllowCors]
public IActionResult MyAction() { }

// 使用原生特性指定策略名
[EnableCors("DefaultCorsPolicy")]
public IActionResult AnotherAction() { }

// 禁用 CORS
[DisableCors]
public IActionResult NoCorsAction() { }
```

#### 核心文件

- `Model/Config/CorsConfig.cs` - CORS 配置模型
- `Common/AllowCorsAttribute.cs` - 自定义 CORS 特性（简化使用）
- `Startup.cs` - 注册 CORS 策略服务 + 中间件

---

### 2. 静态文件跨域

自定义中间件 `StaticFileCorsMiddleware`，针对 `wwwroot` 下指定路径的静态文件添加 CORS 响应头。

> **注意**：`UseStaticFiles()` 不走 MVC 路由，因此 `[EnableCors]` 特性对静态文件无效。

#### 配置说明

在 `appsettings.json` 中配置允许跨域的静态文件路径，匹配前置路径标识：

```json
"CorsConfig": {
  "EnableCors": true,
  "AllowedOrigins": ["http://localhost:3000", "http://localhost:8080"],
  "StaticFileCorsPaths": [
    "/uploads",
    "/images",
    "/files"
  ]
}
```

#### 工作原理

- 只有匹配 `StaticFileCorsPaths` 前缀路径的静态文件才会添加 CORS 响应头
- 支持的请求方法：`GET`, `HEAD`, `OPTIONS`（预检请求返回 204）
- 使用与 API 相同的 `AllowedOrigins` 配置进行来源校验

#### 访问示例

| 请求路径 | 是否启用 CORS | 原因 |
|----------|--------------|------|
| `/uploads/avatar.jpg` | ✅ 是 | 匹配 `/uploads` |
| `/images/logo.png` | ✅ 是 | 匹配 `/images` |
| `/css/site.css` | ❌ 否 | 未配置 |
| `/js/app.js` | ❌ 否 | 未配置 |

#### 核心文件

- `MiddleWare/StaticFileCorsMiddleware.cs` - 静态文件 CORS 中间件
- `MiddleWare/MiddlewareHelper.cs` - `UseStaticFileCors` 扩展方法
- `Startup.cs` - 在 `UseStaticFiles()` 前注册中间件

---

### 3. 中间件注册顺序

```csharp
app.UseRouting();

// API CORS（使用命名策略，配合 [EnableCors] 特性按需启用）
app.UseCors("DefaultCorsPolicy");

// ... 其他中间件 ...

// 静态文件 CORS（在 UseStaticFiles 之前）
app.UseStaticFileCors(corsConfig.AllowedOrigins, corsConfig.StaticFileCorsPaths);
app.UseStaticFiles();
```

### 4. 常见问题

**Q: 只需要静态文件跨域，API 不需要，可以移除 API CORS 配置吗？**

A: 可以。移除以下内容：
- `Startup.ConfigureServices` 中的 `services.AddCors(...)`
- `Startup.Configure` 中的 `app.UseCors("DefaultCorsPolicy")`
- 控制器上的 `[AllowCors]` 特性

**Q: 静态文件 CORS 和 API CORS 是否冲突？**

A: 不冲突。两者处理不同的请求管道：
- API CORS 处理 MVC 路由匹配的请求
- 静态文件 CORS 处理 `wwwroot` 下的物理文件请求

**Q: 如何允许所有来源访问静态文件？**

A: 修改 `StaticFileCorsMiddleware.cs`，将来源校验改为 `AllowAnyOrigin()` 逻辑，或在配置中设置 `"AllowedOrigins": ["*"]` 并调整中间件判断逻辑。