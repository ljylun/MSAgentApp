# MSAgentApp

一个基于 Microsoft Agent Framework 的 .NET 控制台应用程序，用于与 AI 模型进行交互。

## 项目简介

MSAgentApp 是一个简单的控制台应用程序，它使用 Microsoft Agent Framework 和 OpenAI API 来创建 AI 代理并与之交互。该应用程序目前配置为使用 DeepSeek-V3 模型，通过 SiliconFlow API 端点进行通信。

## 功能特点

- 使用 Microsoft Agent Framework 创建 AI 代理
- 通过 OpenAI API 与 DeepSeek-V3 模型交互
- 支持自定义 API 端点配置
- 简单的控制台界面

## 技术栈

- .NET 8.0
- Microsoft Agent Framework
- Azure.AI.OpenAI
- OpenAI API

## 快速开始

### 前提条件

- .NET 8.0 SDK 或更高版本
- 有效的 OpenAI API 密钥

### 安装

1. 克隆仓库：

```bash
git clone https://gitee.com/your-username/MSAgentApp.git
cd MSAgentApp
```

2. 设置 API 密钥：

在 `Properties/launchSettings.json` 文件中设置您的 API 密钥：

```json
{
  "profiles": {
    "MSAgentApp": {
      "commandName": "Project",
      "environmentVariables": {
        "OPENAPI_KEY": "your-api-key-here"
      }
    }
  }
}
```

或者，您可以通过环境变量设置 API 密钥：

```bash
# Windows
set OPENAPI_KEY=your-api-key-here

# Linux/macOS
export OPENAPI_KEY=your-api-key-here
```

### 运行

```bash
dotnet run
```

## 配置

您可以在 `Program.cs` 文件中修改以下配置：

- API 端点 URL
- 模型名称
- 代理指令

## 项目结构

- `Program.cs`: 应用程序入口点和主要逻辑
- `MSAgentApp.csproj`: 项目文件，包含依赖项信息
- `Properties/launchSettings.json`: 启动配置和环境变量

## 依赖项

- Azure.AI.OpenAI (2.1.0)
- Azure.Identity (1.17.0)
- Microsoft.Agents.AI.OpenAI (1.0.0-preview.251009.1)

## 许可证

[添加您的许可证信息]

## 贡献指南

[添加贡献指南]