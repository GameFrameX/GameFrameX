<div align="center">

![GameFrameX Logo](https://download.alianblank.com/gameframex/gameframex_logo_320.png)

# GameFrameX Server

[![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)](https://dotnet.microsoft.com)
[![License](https://img.shields.io/badge/license-Apache%202.0-orange.svg)](LICENSE.md)
[![Documentation](https://img.shields.io/badge/docs-gameframex.doc.alianblank.com-brightgreen.svg)](https://gameframex.doc.alianblank.com)

**独立游戏前后端一体化解决方案 · 独立游戏开发者的圆梦大使**

[📖 文档](https://gameframex.doc.alianblank.com) · [🚀 快速开始](#快速开始) · [💬 QQ群: 467608841](https://qm.qq.com/cgi-bin/qm/qr?k=sYFd1nv6m2KZIWFLorZ5pBR0AE5ZhbuL&jump_from=webapi&authKey=oCu+uoL3n35fT5SEt7iLgGtROPxh31n/rHUxRlp0w1f+j38W4tKBuWyRH3KEdwHN)

---

🌐 **语言**: [English](README.md) | **简体中文** | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

---

</div>

## 项目简介

**用 GameFrameX 做一个游戏** —— 本仓是 GameFrameX 官方游戏仓：以 2.0 NuGet 包消费框架能力，内置「开服 → 匹配 → 对局 → 结算 → 排行榜」最短闭环的活演示（四子棋接 Online 能力桥），同时是你用 GameFrameX 起一个自己游戏的起点模板。框架本体（分发包）在 [Server.Source](https://github.com/GameFrameX/GameFrameX.Server.Source) 框架仓演进；本仓以 Issue / 示例需求反向驱动框架仓 backlog，禁止代码反向拷贝。

> 设计理念：大道至简，以简化繁

## 核心特性

- **Actor 模型** — 基于 TPL DataFlow 的无锁高并发架构，通过消息传递避免传统锁竞争
- **状态-逻辑分离** — 持久化数据（Apps 层）与可热更业务逻辑（Hotfix 层）严格分离
- **零停机热更新** — 运行时替换业务逻辑程序集，无需重启服务器
- **多协议网络** — 支持 TCP、WebSocket、HTTP 协议，内置消息编解码与压缩
- **MongoDB 持久化** — 基于 CacheState 的透明 ORM 映射，自动序列化/反序列化
- **源码生成器** — 基于 Roslyn 的 Agent 代码生成，自动处理 Actor 消息队列调度
- **配置表系统** — 集成 Luban 配置生成，支持 JSON 热加载
- **OpenTelemetry** — 内置 Prometheus 指标导出、健康检查、性能监控

## 架构概览

```
┌──────────────────────────────────────────────────────────────┐
│                         客户端层                              │
├──────────────────────────────────────────────────────────────┤
│                         网络层                                │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐    │
│  │   TCP    │  │WebSocket │  │   HTTP   │  │   KCP    │    │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘    │
├──────────────────────────────────────────────────────────────┤
│                     Hotfix 层（可热更）                       │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  ComponentAgent  │  HttpHandler  │  EventHandler     │   │
│  └──────────────────────────────────────────────────────┘   │
├──────────────────────────────────────────────────────────────┤
│                      Apps 层（不可热更）                      │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐                  │
│  │  State   │  │Component │  │ActorType │                  │
│  └──────────┘  └──────────┘  └──────────┘                  │
├──────────────────────────────────────────────────────────────┤
│                    框架层（NuGet 包）                         │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐    │
│  │  Core    │  │ NetWork  │  │ DataBase │  │ Monitor  │    │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘    │
├──────────────────────────────────────────────────────────────┤
│                      数据库层                                │
│  ┌──────────────────────────────────────────────────────────┐ │
│  │                      MongoDB                             │ │
│  └──────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────┘
```

## 快速开始

### 环境要求

| 依赖 | 版本要求 |
| :--- | :--- |
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0+ |
| [MongoDB](https://www.mongodb.com/try/download/community) | 4.x+ |
| IDE | Visual Studio 2022 / JetBrains Rider / VS Code |

### 安装与运行

本地开发默认规则：

- 优先打开 `Server.slnx`。它更简洁、更容易审查；如果 IDE 不支持 `.slnx`，再打开 `Server.sln`。
- 普通本地调试时 `Program arguments` / `Command line arguments` 留空。默认配置在 `GameFrameX.Launcher/StartUp/AppStartUpGame.cs`。
- 只有需要覆盖默认值时才传启动参数，例如换端口或连接其它 MongoDB。

#### 方式 1：Docker 一键启动

```bash
git clone https://github.com/GameFrameX/Server_main.git
cd Server_main
docker compose up -d --build
```

#### 方式 2：命令行本地启动

先启动 MongoDB：

```bash
docker compose up -d mongodb
```

再编译并从输出目录启动 Launcher：

> 依赖还原会从 nuget.org 下载公开的 GameFrameX `2.0.0-preview.2` 包。

```bash
git clone https://github.com/GameFrameX/Server_main.git
cd Server_main
dotnet restore
dotnet build Server.sln
cd bin/app_debug
dotnet GameFrameX.Launcher.dll \
    --ServerId=1000 \
    --ServerType=Game \
    --IsEnableTcp=true \
    --InnerPort=29100 \
    --MetricsPort=29090 \
    --IsEnableHttp=true \
    --HttpPort=28080 \
    --IsEnableWebSocket=true \
    --WsPort=29110 \
    --HttpIsDevelopment=true \
    --MinModuleId=10 \
    --MaxModuleId=9999 \
    --TagName=GameFrameX \
    --DatabaseProvider=Sqlite \
    --DataBaseUrl="Data Source=data/gameframex.db"
```

#### 方式 3：Rider 调试

1. 打开 `Server.slnx`；如果 Rider 版本不支持 `.slnx`，再打开 `Server.sln`。
2. 启动 MongoDB：`docker compose up -d mongodb`。
3. 创建或编辑 `GameFrameX.Launcher` 的 `.NET Project` 运行配置。
4. `Working directory` 设置为 `$SolutionDir$/bin/app_debug`。
5. `Program arguments` 留空。
6. 点击 Debug。第一次调试前如果 `bin/app_debug` 不存在，先执行一次 `dotnet build Server.sln`。

#### 方式 4：Visual Studio 调试

1. 打开 `Server.slnx`；如果 Visual Studio 版本不支持 `.slnx`，再打开 `Server.sln`。
2. 将 `GameFrameX.Launcher` 设为启动项目。
3. 启动 MongoDB：`docker compose up -d mongodb`。
4. `Working directory` 设置为解决方案目录下的 `bin\app_debug`。
5. `Command line arguments` 留空。
6. 按 F5 启动调试。第一次调试前如果输出目录不存在，先执行一次 Build Solution。

#### 需要时覆盖默认配置

```bash
dotnet GameFrameX.Launcher.dll \
    --ServerId=1000 \
    --ServerType=Game \
    --IsEnableTcp=true \
    --InnerPort=29100 \
    --MetricsPort=29090 \
    --IsEnableHttp=true \
    --HttpPort=28080 \
    --IsEnableWebSocket=true \
    --WsPort=29110 \
    --HttpIsDevelopment=true \
    --MinModuleId=10 \
    --MaxModuleId=9999 \
    --TagName=GameFrameX \
    --DatabaseProvider=Sqlite \
    --DataBaseUrl="Data Source=data/gameframex.db"
```

### 验证部署

| 端点 | 地址 | 说明 |
| :--- | :--- | :--- |
| 健康检查 | `http://localhost:29090/health` | 服务健康状态 |
| 指标监控 | `http://localhost:29090/metrics` | Prometheus 指标 |
| 测试接口 | `http://localhost:28080/game/api/test` | HTTP 连通性测试 |
| Online 管理面 | `http://localhost:28090/online/admin/{action}` | Online 能力管理面（`Configs/app_config.json` 经 `Online.EnableAdminApi` 默认开启） |

> **安全说明**：Online 管理面当前**没有鉴权**，且默认监听**所有网卡**（`0.0.0.0`，端口取 `OnlineAdminPort`）。请仅保留在受信任的内网——用防火墙/安全组加以限制，或在把服务器暴露到不可信网络前将 `Online.EnableAdminApi` 置为 `false`。

## 项目结构

```
Server_main/
├── GameFrameX.Launcher/         # 应用入口点（可执行程序）
│   ├── Program.cs               # 启动引导：注册状态类型与协议消息
│   └── StartUp/
│       └── AppStartUpGame.cs    # 游戏服务器启动流程
│
├── GameFrameX.Hotfix/           # 热更新层（业务逻辑，可运行时替换）
│   ├── Logic/
│   │   ├── Http/                # HTTP 请求处理器
│   │   │   ├── TestHttpHandler.cs
│   │   │   ├── ReloadHttpHandler.cs
│   │   │   ├── Player/          # 账户登录、在线查询
│   │   │   └── Bag/             # 道具发放
│   │   ├── Player/
│   │   │   ├── Bag/             # 背包组件代理
│   │   │   ├── Login/           # 登录/登出逻辑
│   │   │   └── Pet/             # 宠物组件代理
│   │   ├── Account/             # 账号组件代理
│   │   └── Server/              # 服务器全局组件代理
│   └── StartUp/                 # 热更新启动流程
│       ├── AppStartUpHotfixGameByEntry.cs    # 加载入口
│       ├── AppStartUpHotfixGameByMain.cs     # 网络/连接管理
│       ├── AppStartUpHotfixGameByHeart.cs    # 心跳处理
│       └── AppStartUpHotfixGameByGateWay.cs  # 网关通信
│
├── GameFrameX.Apps/             # 应用状态层（不可热更）
│   ├── ActorType.cs             # Actor 类型枚举定义
│   ├── Account/Login/           # 登录状态 + 组件
│   ├── Player/
│   │   ├── Bag/                 # 背包状态 + 组件
│   │   ├── Player/              # 玩家状态 + 组件
│   │   └── Pet/                 # 宠物状态 + 组件
│   ├── Server/                  # 服务器全局状态 + 组件
│   └── Common/
│       ├── Session/             # 会话管理（SessionManager）
│       ├── Event/               # 事件 ID 定义
│       └── EventData/           # 事件参数
│
├── GameFrameX.Config/           # 配置表系统（Luban 生成）
│   ├── ConfigComponent.cs       # 配置加载单例
│   ├── Tables/                  # 生成的配置表类
│   ├── TablesItem/              # 配置数据模型
│   └── json/                    # JSON 配置数据文件
│
├── GameFrameX.Proto/            # 网络协议定义
│   ├── Basic_10.cs              # 基础协议（心跳等）
│   ├── Bag_100.cs               # 背包协议
│   ├── User_300.cs              # 用户/账号协议
│   └── BuiltIn/                 # 内置系统协议
│
├── GameFrameX.Architecture.Analyzers/        # 编译期架构规则检查器
│
├── Server.slnx                  # 新版本 IDE 推荐使用的解决方案文件
├── Server.sln                   # 不支持 .slnx 的 IDE 备用解决方案
├── Dockerfile                   # Docker 多阶段构建
├── docker-compose.yml           # Docker Compose 编排
└── LICENSE.md                   # Apache License 2.0
```

## 使用示例

### 核心模式：状态-组件-代理

GameFrameX 采用三层分离的开发模式，确保业务逻辑可以在不停服的情况下热更新。

```
┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│   State      │────▶│  Component   │◀────│ ComponentAgent│
│  （数据定义）  │     │  （组件外壳） │     │  （业务逻辑）  │
│   Apps 层    │     │   Apps 层    │     │  Hotfix 层   │
│  不可热更    │     │  不可热更    │     │   可热更      │
└──────────────┘     └──────────────┘     └──────────────┘
```

#### 第 1 步：定义状态（Apps 层）

继承 `CacheState`，定义持久化数据结构。框架自动处理 MongoDB 序列化。

```csharp
// GameFrameX.Apps/Player/Bag/Entity/BagState.cs
public sealed class BagState : CacheState
{
    public Dictionary<int, BagItemState> List { get; set; } = new();
}

public sealed class BagItemState
{
    public long ItemId { get; set; }
    public long Count { get; set; }
}
```

#### 第 2 步：创建组件（Apps 层）

继承 `StateComponent<TState>`，作为状态和逻辑的桥梁。

```csharp
// GameFrameX.Apps/Player/Bag/Component/BagComponent.cs
[ComponentType(GlobalConst.ActorTypePlayer)]
public class BagComponent : StateComponent<BagState> { }
```

#### 第 3 步：实现业务逻辑（Hotfix 层）

继承 `StateComponentAgent<TComponent, TState>`，编写可热更的业务代码。

```csharp
// GameFrameX.Hotfix/Logic/Player/Bag/BagComponentAgent.cs
public class BagComponentAgent : StateComponentAgent<BagComponent, BagState>
{
    public async Task OnAddBagItem(INetWorkChannel netWorkChannel,
        ReqAddItem message, RespAddItem response)
    {
        // 校验物品配置是否存在
        foreach (var item in message.ItemDic)
        {
            if (!ConfigComponent.Instance.GetConfig<TbItemConfig>()
                .TryGet(item.Key, out var _))
            {
                response.ErrorCode = (int)OperationStatusCode.NotFound;
                return;
            }
        }

        await UpdateChanged(netWorkChannel, message.ItemDic);
    }

    public async Task<BagState> UpdateChanged(INetWorkChannel netWorkChannel,
        Dictionary<int, long> itemDic)
    {
        var bagState = OwnerComponent.State;
        var notify = new NotifyBagInfoChanged();

        foreach (var item in itemDic)
        {
            if (bagState.List.TryGetValue(item.Key, out var value))
            {
                value.Count += item.Value;
            }
            else
            {
                bagState.List[item.Key] = new BagItemState
                {
                    Count = item.Value, ItemId = item.Key
                };
            }
        }

        await netWorkChannel.WriteAsync(notify);
        await OwnerComponent.WriteStateAsync(); // 自动持久化到 MongoDB
        return bagState;
    }
}
```

### HTTP 处理器

继承 `BaseHttpHandler`，使用 `[HttpMessageMapping]` 注册路由。

```csharp
// GameFrameX.Hotfix/Logic/Http/TestHttpHandler.cs
[HttpMessageMapping(typeof(TestHttpHandler))]
[HttpMessageResponse(typeof(HttpTestResponse))]
[Description("测试通讯接口")]
public sealed class TestHttpHandler : BaseHttpHandler
{
    public override Task<string> Action(string ip, string url,
        Dictionary<string, object> parameters)
    {
        var response = new HttpTestResponse { Message = "hello" };
        return Task.FromResult(HttpJsonResult.SuccessString(response));
    }
}
```

### RPC 消息处理器

框架提供两种 RPC 处理器基类，自动注入 ComponentAgent：

```csharp
// 玩家级别消息（绑定特定玩家 Actor）
[MessageMapping(typeof(ReqAddItem))]
internal sealed class AddItemHandler
    : PlayerRpcComponentHandler<BagComponentAgent, ReqAddItem, RespAddItem>
{
    protected override async Task ActionAsync(ReqAddItem request, RespAddItem response)
    {
        await ComponentAgent.OnAddBagItem(NetWorkChannel, request, response);
    }
}

// 全局级别消息（绑定服务器 Actor）
[MessageMapping(typeof(ReqHeartBeat))]
internal sealed class HeartBeatHandler
    : GlobalRpcComponentHandler<ServerComponentAgent, ReqHeartBeat, RespHeartBeat>
{
    protected override Task ActionAsync(ReqHeartBeat request, RespHeartBeat response)
    {
        return Task.CompletedTask;
    }
}
```

### 事件处理

使用 `[Event]` 特性绑定事件参数类型，框架自动分发给对应的 ComponentAgent。

```csharp
[Event(typeof(OnRoleOnlineEventArgs))]
internal sealed class PlayerOnlineEventListener : EventListener<PlayerComponentAgent>
{
    protected override Task HandleEventAsync(PlayerComponentAgent agent, GameEventArgs gameEventArgs)
    {
        return Task.CompletedTask;
    }
}
```

### Agent 方法标注

使用 Roslyn 源码生成器自动处理 Actor 消息队列调度。通过特性标注控制调用行为：

| 特性 | 说明 | 适用场景 |
| :--- | :--- | :--- |
| `[Service]` | 默认模式，方法调用进入 Actor 消息队列排队执行 | 所有业务方法 |
| `[ThreadSafe]` | 跳过消息队列，直接调用（要求方法线程安全） | 纯读操作、无状态计算 |
| `[Discard]` | 即发即弃，不等待返回值 | 日志、统计等不需要结果的场景 |
| `[TimeOut(ms)]` | 为消息队列调用设置超时时间 | 需要超时控制的长操作 |

```csharp
public class ServerComponentAgent : StateComponentAgent<ServerComponent, ServerState>
{
    // 进入 Actor 消息队列排队执行
    [Service]
    public virtual Task<bool> IsOnline(long roleId) { ... }

    // 跳过消息队列，线程安全直接调用
    [Service]
    [ThreadSafe]
    public virtual long FirstStartTime()
    {
        return State.FirstStartTime;
    }

    // 即发即弃，不阻塞调用方
    [Service]
    [Discard]
    public virtual ValueTask AddOnlineRole(long roleId)
    {
        OwnerComponent.OnlineSet.Add(roleId);
        return ValueTask.CompletedTask;
    }
}
```

### 配置表访问

使用 `ConfigComponent` 单例访问 Luban 生成的配置表：

```csharp
var config = ConfigComponent.Instance.GetConfig<TbItemConfig>();

// 使用 TryGet 安全查询
if (config.TryGet(itemId, out var itemConfig))
{
    // 使用 itemConfig.Name, itemConfig.Type 等
}
```

### 数据库操作

通过 `GameDb` 静态类进行 MongoDB CRUD 操作：

```csharp
// 查询
var state = await GameDb.FindAsync<LoginState>(
    m => m.UserName == userName && m.Password == password);

// 新增/更新
await GameDb.AddOrUpdateAsync(loginState);

// 列表查询
var list = await GameDb.FindListAsync<LoginState>(m => m.Id != 0);

// 删除
var count = await GameDb.DeleteAsync(state);
```

### 热更新机制

热更新系统允许在不停服的情况下替换业务逻辑。

- **Apps 层**（`GameFrameX.Apps`）：包含状态定义和组件外壳，**不可热更**
- **Hotfix 层**（`GameFrameX.Hotfix`）：包含所有业务逻辑，**可热更**
- **Hotfix 程序集**输出到 `hotfix/` 目录，运行时由 `HotfixManager` 加载

```bash
# 通过 HTTP 接口触发（指定版本号）
curl "http://localhost:28080/game/api/Reload?version=1.0.1"
```

### 架构分析器

`GameFrameX.Architecture.Analyzers` 是 Roslyn 分析器项目，用于在编译期强制约束 Apps/Hotfix 分层架构。它只作为 analyzer 引用到 `GameFrameX.Apps`、`GameFrameX.Hotfix` 和 `GameFrameX.Launcher`；`GameFrameX.Config`、`GameFrameX.Proto` 和测试程序集会按设计忽略。

| ID | 规则 |
| :--- | :--- |
| `GFX0001` | `BaseCacheState` 子类必须定义在 `GameFrameX.Apps`。 |
| `GFX0002` | `StateComponent<TState>` 子类必须定义在 `GameFrameX.Apps`。 |
| `GFX0003` | `BaseHttpHandler` 子类必须定义在 `GameFrameX.Hotfix`。 |
| `GFX0004` | `IHotfixBridge` 实现类必须定义在 `GameFrameX.Hotfix`。 |
| `GFX0005` | `IComponentAgent` 实现类必须定义在 `GameFrameX.Hotfix`。 |
| `GFX0006` | `[MessageMapping]` 处理器必须定义在 `GameFrameX.Hotfix`。 |
| `GFX0007` | `[MessageRpcMapping]` 处理器必须定义在 `GameFrameX.Hotfix`。 |
| `GFX0008` | `IEventListener` 实现类必须定义在 `GameFrameX.Hotfix`。 |
| `GFX0009` | `ITimerHandler` 实现类必须定义在 `GameFrameX.Hotfix`。 |
| `GFX0010` | `[MessageMapping]` 处理器必须标记为 `sealed`。 |
| `GFX0011` | `IEventListener` 实现类必须标记为 `sealed`。 |
| `GFX0012` | `[MessageMapping]` 处理器类型名必须以 `Handler` 结尾。 |
| `GFX0013` | `IEventListener` 实现类类型名必须以 `EventListener` 结尾。 |
| `GFX0014` | `IComponentAgent` 实现类类型名必须以 `ComponentAgent` 结尾。 |

## 生态架构

GameFrameX 由以下仓库组成：构建期工具链生成协议与配置代码，运行时由游戏客户端、游戏服务器与运营后台协作。

```mermaid
%%{init: {"flowchart": {"curve": "linear", "nodeSpacing": 30, "rankSpacing": 50}}}%%
flowchart TB
    subgraph Toolchain["Build-time toolchain"]
        direction TB
        Luban["luban<br/>Luban fork"] -- "Luban.dll · daily sync" --> Config["Config<br/>Excel tables"]
        Tools["Tools<br/>ProtoExport"] -- "ProtoExport.dll · weekly sync" --> Protobuf["Protobuf<br/>proto3 definitions"]
        FairyGUI["FairyGUIProject<br/>UI source"]
    end
    subgraph Runtime["Runtime"]
        direction TB
        subgraph Clients["Game clients"]
            direction TB
            Unity["Unity<br/>Unity 2019.4.40+ · C#"]
            Godot["Godot<br/>Godot 4.7 · C#"]
            Cocos["CocosCreator<br/>Cocos 3.8 · TS"]
            Laya["LayaBox<br/>LayaAir · TS"]
        end
        subgraph Backend["Backend"]
            direction TB
            Admin["Admin<br/>Admin · Client · Hub API"]
            subgraph GameServers["Game servers"]
                direction TB
                Server["Server<br/>official game repo (this repo)"]
                ServerSource["Server.Source<br/>framework repo (NuGet)"]
            end
        end
    end
    subgraph Infrastructure["Infrastructure"]
        direction TB
        subgraph Storage["Storage"]
            direction TB
            Mongo[("MongoDB<br/>game servers")]
            Postgres[("PostgreSQL<br/>Admin")]
        end
        subgraph Libraries["Base libraries · NuGet"]
            direction TB
            Foundation["Foundation<br/>.NET base libraries"]
            SuperSocket["SuperSocket<br/>socket framework"]
        end
    end
    Toolchain -- "generated code · config data · UI packages" --> Runtime
    Clients -- "TCP / WebSocket / HTTP" --> Backend
    Admin -- "HTTP management API" --> GameServers
    Runtime -- "data storage · NuGet packages" --> Infrastructure
```

### 核心项目

| 项目 | 作用 | 技术栈 | 产物与对接 |
|------|------|------|------|
| [Unity](https://github.com/GameFrameX/GameFrameX.Unity) | Unity 客户端工程：从 GameFrameX UPM 源按需组装 90+ 框架组件，HybridCLR 热更新，内置登录、背包、房间等示例 | Unity 2019.4.40+, HybridCLR, YooAsset, FairyGUI, UniTask | 消费 Protobuf / Config / FairyGUIProject 产物；TCP 29100 + HTTP 28080 连 Server，HTTP 20808 连 Admin Client API |
| [Server](https://github.com/GameFrameX/GameFrameX.Server)（本仓） | **官方游戏仓 / 用户起点模板**：以 GameFrameX 2.0 NuGet 包消费框架能力，四子棋接 Online 能力桥演示「开服→匹配→对局→结算→排行榜」最短闭环 | .NET 10, MongoDB, Docker | 监听 TCP 29100 / WebSocket 29110 / HTTP 28080；以 Issue / 示例需求反向驱动框架仓 backlog |
| [Admin](https://github.com/GameFrameX/GameFrameX.Admin) | 多租户运营后台：Admin（20802）/ Client（20808）/ Hub（20806）三个 host + Vue 管理端，覆盖区服、公告、邮件、订单支付、远程配置、在线运营 | .NET 10, SqlSugar, PostgreSQL, Vue 3.5, PrimeVue | 按区服 `HttpManageUrl` 调用 Server；Client API 为游戏客户端提供全局信息、登录与支付回调 |
| [luban](https://github.com/GameFrameX/luban) | Luban 配置工具的 GameFrameX 分支：合入官方 v5.1.0，增加 `gameframex` 表导入器与 `cs-dotnet-json` / `cs-dotnet-bin` 等生成目标 | .NET 10, Scriban | 发布 Luban tar.gz 与 Docker 镜像；每日同步进 Config 的 `Tools/` |
| [Config](https://github.com/GameFrameX/GameFrameX.Config) | 配置表仓：Excel 数据表 + schema + 本地化表，一键脚本生成前后端代码与数据 | Excel, Luban | `gen-client-*` → Unity; `gen-server-json` → Server; `gen-server-bin` → Server.Source; `gen-godot-json` / `gen-cocos-json` / `gen-laya-json` → Godot / CocosCreator / LayaBox |
| [Protobuf](https://github.com/GameFrameX/GameFrameX.Protobuf) | 统一网络协议定义：proto3，按文件名中的数字模块 ID 组织消息与错误码（正数为客户端↔服务器，负数为服务器内部） | proto3 | `Proto2CsExport_Server` → Server; `Proto2CsExport_Client` → Unity; `Proto2CsExport_Godot` / `Proto2TsExport_CocosCreator` / `Proto2TsExport_LayaBox` → 其他客户端；每次 push 由 CI 发布六种语言的 Release |
| [Tools](https://github.com/GameFrameX/GameFrameX.Tools) | ProtoExport 协议代码生成器：C# / TypeScript / C++ / Lua / Go 五种语言，提供 CLI、Avalonia GUI 与 Docker 三种形态 | .NET 10, Avalonia 12 | `ProtoExport.dll` 每周同步进 Protobuf 的 `Tools/`；Docker 镜像 `gameframex/gameframex-tools` |

### 周边系统

| 项目 | 作用 | 技术栈 | 产物与对接 |
|------|------|------|------|
| [Foundation](https://github.com/GameFrameX/GameFrameX.Foundation) | 模块化 .NET 类库合集：本地化、JSON、命令行参数、日志、HTTP、加密、哈希、ORM 基类实体、幂等性 | .NET | 以 NuGet 包被 Server、Server.Source、Admin、Tools 引用 |
| [SuperSocket](https://github.com/GameFrameX/GameFrameX.SuperSocket) | SuperSocket 的 GameFrameX 分支：.NET 10 构建目标、依赖注入支持、面向弱网游戏流量的 KCP / ReliableSession | .NET 10 | NuGet：Server（ClientEngine）、Server.Source（Server / Kcp / Udp / WebSocket） |
| [Server.Source](https://github.com/GameFrameX/GameFrameX.Server.Source) | **框架仓（GameFrameX 分发本体）**：L0–L5 单调分层的框架源码 + Online 能力族，产出 2.0 NuGet 分发包 | .NET 10, MongoDB, Docker | 2.0 NuGet 包供本仓（Server）消费；接收 Config `gen-server-bin` 产物；多进程部署 |
| [Godot](https://github.com/GameFrameX/GameFrameX.Godot) | Godot .NET 客户端：可复用运行时模块、编辑器插件、热更新程序集 | Godot 4.7, C# | Config `gen-godot-json`, Protobuf `Proto2CsExport_Godot`；TCP 29100 / WebSocket 29110 连 Server |
| [CocosCreator](https://github.com/GameFrameX/GameFrameX.CocosCreator) | Cocos Creator 客户端，以 Unity 版为基准迁移 | Cocos Creator 3.8, TypeScript | `npm run gen:proto` / `gen:config` 调用 Protobuf / Config 脚本；WebSocket 连 Server |
| [LayaBox](https://github.com/GameFrameX/GameFrameX.LayaBox) | LayaBox 客户端 | LayaAir, TypeScript | Config `gen-laya-json`, Protobuf `Proto2TsExport_LayaBox`；WebSocket 连 Server |
| [FairyGUIProject](https://github.com/GameFrameX/GameFrameX.FairyGUIProject) | FairyGUI 编辑器工程：所有游戏界面的设计源文件 | FairyGUI Editor | 发布 UI 包到 Unity `Assets/Bundles/UI`，代码到 `Assets/Hotfix/UI/FairyGUI/` |

## 文档与资源

### 配置覆盖参数

| 配置项 | 说明 | 默认值 | 示例 |
| :--- | :--- | :--- | :--- |
| `ServerType` | 服务器类型 | — | `Game` |
| `ServerId` | 服务器唯一标识 | — | `1000` |
| `IsEnableTcp` | 是否启用 TCP 服务 | `false` | `true` |
| `InnerPort` | TCP 内部通信端口 | — | `29100` |
| `IsEnableHttp` | 是否启用 HTTP 服务 | `false` | `true` |
| `HttpPort` | HTTP 服务端口 | `0` | `28080` |
| `IsEnableWebSocket` | 是否启用 WebSocket 服务 | `false` | `true` |
| `WsPort` | WebSocket 服务端口 | `0` | `29110` |
| `MetricsPort` | Prometheus 指标端口 | `0` | `29090` |
| `HttpIsDevelopment` | 是否启用 HTTP 开发模式 | `false` | `true` |
| `MinModuleId` | 游戏服务器处理的最小模块 ID | — | `10` |
| `MaxModuleId` | 游戏服务器处理的最大模块 ID | — | `9999` |
| `TagName` | 运行时标签名称 | — | `GameFrameX` |
| `DataBaseUrl` | MongoDB 连接字符串 | — | `mongodb://localhost:27017` |
| `DataBaseName` | 数据库名称 | — | `gameframex` |

> **[!NOTE]**
> 本地调试可以直接使用 `GameFrameX.Launcher/StartUp/AppStartUpGame.cs` 中的默认配置，不需要传参。上表列出的是常见覆盖参数。完整配置项（网络、日志、Actor、监控、安全等）请查阅 **[Configuration Management — GameFrameX.Server.Source](https://github.com/GameFrameX/GameFrameX.Server.Source#configuration-management)**。

```bash
dotnet GameFrameX.Launcher.dll \
    --ServerId=1000 \
    --ServerType=Game \
    --IsEnableTcp=true \
    --InnerPort=29100 \
    --MetricsPort=29090 \
    --IsEnableHttp=true \
    --HttpPort=28080 \
    --IsEnableWebSocket=true \
    --WsPort=29110 \
    --HttpIsDevelopment=true \
    --MinModuleId=10 \
    --MaxModuleId=9999 \
    --TagName=GameFrameX \
    --DatabaseProvider=Sqlite \
    --DataBaseUrl="Data Source=data/gameframex.db"
```

### Docker 部署

```bash
docker-compose up --build
```

| 端口 | 协议 | 说明 |
| :--- | :--- | :--- |
| `29090` | HTTP | APM 指标 / 健康检查 |
| `29100` | TCP | 游戏客户端连接 |
| `29110` | WebSocket | WebSocket 连接 |
| `28080` | HTTP | HTTP API |

### 消息协议

消息 ID 由模块 ID 位移计算：`(moduleId << 16) + seqId`

| 模块 | ID 范围 | 文件 | 说明 |
| :--- | :--- | :--- | :--- |
| 系统 | -10 ~ -1 | `Player_-10.cs`, `Service_-3.cs` | 内置系统协议 |
| 基础 | 10 | `Basic_10.cs` | 心跳、服务器就绪通知 |
| 背包 | 100 | `Bag_100.cs` | 物品增删改查、使用、合成 |
| 用户 | 300 | `User_300.cs` | 登录、注册、角色列表 |

### 技术栈

| 组件 | 技术 |
| :--- | :--- |
| 运行时 | .NET 10.0 |
| 数据库 | MongoDB |
| 网络框架 | SuperSocket |
| 序列化 | protobuf-net |
| 配置生成 | Luban |
| 代码生成 | Roslyn Source Generator |
| 监控 | OpenTelemetry + Prometheus |
| 对象映射 | Mapster |
| 容器化 | Docker + Docker Compose |

## 社区与支持

- [官方文档](https://gameframex.doc.alianblank.com)
- [GitHub 组织](https://github.com/GameFrameX)
- [Gitee 镜像](https://gitee.com/GameFrameX)
- [问题反馈](https://github.com/GameFrameX/GameFrameX/issues)
- [社区讨论](https://github.com/GameFrameX/GameFrameX/discussions)

### 贡献指南

1. Fork 本仓库
2. 创建功能分支（`git checkout -b feature/amazing-feature`）
3. 提交更改（`git commit -m 'feat: 添加某个功能'`）
4. 推送到分支（`git push origin feature/amazing-feature`）
5. 创建 Pull Request

## 开源协议

本项目采用 [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0) 分发。详见 [LICENSE.md](LICENSE.md) 文件。
