# HttpCollection 项目安全审计报告

> 审计日期：2026-06-13 | 审计范围：全项目源码、配置文件、构建输出

---

## 一、总体评估

**风险等级：🔴 高风险**

项目中存在 **6 个严重安全问题**、2 个中等风险和 2 个低风险项。最严重的问题是数据库凭据以明文形式硬编码在源代码和配置文件中。

---

## 二、🔴 严重问题 (Critical)

### 1. 源代码中硬编码数据库连接字符串

**文件：** `Controllers/HttpRequestController.cs`，第 184 行

```csharp
var constring =
    "Data Source=127.0.0.1;User ID=sa;Password=sa@654321;Initial Catalog=demo;TrustServerCertificate=true";
```

**风险：** 使用 `sa`（系统管理员）账户，密码 `sa@654321` 直接写在源代码中。任何人获取到源码即可获得数据库的最高权限访问。

**建议：** 
- 立即删除硬编码的连接字符串
- 改用 `IConfiguration` 或环境变量注入
- 修改 `sa` 账户密码（该密码已暴露在代码中）

---

### 2. 构建输出目录中泄露真实数据库凭据

以下文件均包含完整的 SQL Server 连接字符串（含 `sa/sa@654321`）：

| 文件路径 | 数据库 |
|---|---|
| `bin/Debug/net10.0/appsettings.json` | `Rongxuan_Jisushop_Sandbox` / `Local_Hangfire_Api` |
| `bin/Debug/netcoreapp3.1/appsettings.json` | 同上 |
| `bin/Release/netcoreapp3.1/appsettings.json` | 同上 |
| `bin/Release/netcoreapp3.1/publish/appsettings.json` | 同上 |
| `obj/Release/netcoreapp3.1/PubTmp/Out/appsettings.json` | 同上 |
| `bin/Debug/net10.0/NLog.config` | 同上 |
| `bin/Debug/netcoreapp3.1/NLog.config` | 同上 |
| `bin/Release/netcoreapp3.1/NLog.config` | 同上 |

**风险：** 虽然 `.gitignore` 声称排除 `bin/` 和 `obj/` 目录，但如果这些目录曾因配置错误被意外提交到 Git 仓库，凭据就永久留在了 Git 历史中。

**建议：**
- 立即使用 `git log --all --full-history -- "**/appsettings.json"` 检查这些文件是否存在于 Git 历史中
- **立即修改 `sa` 账户密码**（该密码已在多处泄露）
- 将 `appsettings.json` 排除出版本控制，改用 `appsettings.template.json` 提供模板

---

### 3. appsettings.json 中包含明文认证凭据

**文件：** `appsettings.json`（源代码根目录），第 38-41 行

```json
"AuthAccount": {
  "Swagger": "admin:123456",
  "Hangfire": "admin:123456"
}
```

**风险：** Swagger UI 和 Hangfire 仪表板的 Basic Auth 凭据以明文形式存储在源码中的 `appsettings.json` 里。

**建议：**
- 将凭据移至环境变量或 User Secrets（`dotnet user-secrets`）
- 在 `appsettings.json` 中使用占位符 `"xxx"` 替代真实值
- 使用更强的密码（`123456` 极易被暴力破解）

---

### 4. appsettings.json 中包含明文 API 密钥

**文件：** `appsettings.json`，第 42-44 行

```json
"ApiKeys": {
  "TEST_APP_001": "EE5DF2BB3E3749028749F171EEE3DFDE"
}
```

**风险：** API 签名密钥直接暴露在配置文件中。

**建议：** 与第 3 项相同，使用环境变量或 User Secrets 存储敏感配置。

---

### 5. 源代码中硬编码签名密钥

**文件：** `Controllers/SignatureDemoController.cs`，第 26、34 行

```csharp
var tmpSign = SignatureUtils.GenerateSign("TEST_APP_001", demo.TimeStamp, tmpJson, "test_secret_key_123456");
var tmpSign = SignatureUtils.ValidateSign("TEST_APP_001", demo.TimeStamp, "2760E106C3A72DB6E779B63B8D4FFE56", tmpJson, "test_secret_key_123456", 3600);
```

**风险：** 签名密钥 `test_secret_key_123456` 硬编码在控制器代码中。此外，第 34 行的 MD5 签名值 `2760E106C3A72DB6E779B63B8D4FFE56` 也暴露在代码中。

**建议：** 密钥应从配置服务获取，不要硬编码。此 Demo 控制器如果仅用于开发测试，建议添加 `#if DEBUG` 条件编译或在文档中明确标注。

---

### 6. SQL 注入漏洞

**文件：** `Controllers/HttpRequestController.cs`，第 189 行

```csharp
cmd.CommandText = $"select * from [dbo].[Category] where Id={id}";
```

**风险：** 使用字符串插值将用户输入 `id` 直接拼接到 SQL 语句中，存在 SQL 注入风险。攻击者可通过构造恶意 `id` 参数执行任意 SQL 命令。

**建议：**
```csharp
cmd.CommandText = "select * from [dbo].[Category] where Id=@id";
cmd.Parameters.AddWithValue("@id", id);
```

---

## 三、🟡 中等风险 (Medium)

### 7. NLog.config 示例注释中包含真实凭据

**文件：** `NLog.config`，第 13、16 行（注释中）

```xml
<!-- MYSQL:
connectionString="server=localhost;database=BaseMIS;user=root;password=123456"
MSSQL:
connectionString="Server=127.0.0.1;Database=BaseMIS;User ID=sa;Password=123456"
-->
```

**风险：** 虽然当前生效的 `connectionString` 已是 `"xxx"` 占位符，但注释中的凭据示例容易被误用或复制到其他环境。

**建议：** 将示例中的密码改为 `your_password` 或 `******`。

---

### 8. DemoHttpClient 中硬编码 Token

**文件：** `Common/DemoHttpClient.cs`，第 50 行

```csharp
_httpClient.DefaultRequestHeaders.Add("KToken", "123456");
```

**风险：** 虽然这是 Demo 性质的代码，但 `123456` 这样的值可能被复制到生产代码中形成安全隐患。

**建议：** 添加注释标注此仅为演示用途，或将 token 值改为明显的占位符。

---

## 四、🟢 低风险 (Low)

### 9. GiteeController 中的 access_token 占位符

**文件：** `Controllers/GiteeController.cs`，第 28 行

```csharp
$"&sort=created&access_token=xx"
```

**风险：** `access_token=xx` 目前是占位符，但如果被误填为真实 token 则存在泄露风险。

**建议：** 将 token 移至配置或环境变量。

---

### 10. HttpCollection.csproj.user 文件

**文件：** `HttpCollection.csproj.user`（被 `.gitignore` 覆盖）

**风险：** `.csproj.user` 文件通常被 `.gitignore` 排除，但需确认没有意外提交。该文件可能包含用户特定的调试配置。

---

## 五、紧急修复建议（优先级排序）

### 立即执行：

1. ⚠️ **修改所有已泄露的数据库密码**（`sa/sa@654321`、`root/123456`）
2. 🔍 **检查 Git 历史**：确认 `bin/` 和 `obj/` 中的敏感文件是否曾在 Git 中提交
3. 🔧 **修复 SQL 注入**（`HttpRequestController.cs:189`）

### 短期修复（1-2 天）：

4. 删除 `HttpRequestController.cs:184` 的硬编码连接字符串
5. 将 `appsettings.json` 中的凭据迁移到 User Secrets 或环境变量
6. 清理 `NLog.config` 注释中的示例密码
7. 清理 `SignatureDemoController.cs` 中的硬编码密钥

### 长期改进：

8. 引入密钥管理方案（Azure Key Vault / HashiCorp Vault / 环境变量加密）
9. 添加 pre-commit hook 检测敏感信息（如 `git-secrets`、`truffleHog`）
10. 将 `appsettings.json` 加入 `.gitignore`，仅保留 `appsettings.template.json` 作为模板
