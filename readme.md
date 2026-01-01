<p align="center">
  <img src="https://readme-typing-svg.herokuapp.com?font=Consolas&size=32&duration=3000&color=20C20E&background=FFFFFF00&center=true&vCenter=true&width=435&lines=网吧管理系统" alt="WBGLXT"/>
</p>

<h1 align="center">🕹️ Internet-Cafe-Management-System</h1>
<p align="center">
  基于 <b>C# WinForms + .NET 8 + Access</b> 的轻量级网吧运营桌面应用<br/>
  课程设计 | 开箱即用 | 一键编译
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet" alt=".NET 8.0"/>
  <img src="https://img.shields.io/badge/language-C%2310-239120?logo=csharp" alt="C# 10"/>
  <img src="https://img.shields.io/badge/database-Access-BA141A?logo=microsoftaccess" alt="Access"/>
  <img src="https://img.shields.io/badge/license-MIT-green.svg" alt="MIT"/>
</p>

---

### ✨ 特性一览

| 模块 | 功能点 |
| ---- | ------ |
| 🔐 登录 | 员工账号 + 门店编号双因子认证 |
| 👤 顾客 | 增删改查、分页浏览、多条件组合查询 |
| 🧑‍💼 员工 | 信息维护、一键保存 |
| 🏆 VIP | 等级、余额管理 |
| 🖥️ 机器 | 区域（A/B/C）+ 占用状态实时显示 |
| ⬆️ 上机 | 身份证校验 + 空闲机位分配 |
| ⬇️ 下机 | 一键结算时长并写入日志 |
| 🗃️ 数据库 | 单文件 `.accdb`，零配置部署 |

---

### 🚀 快速开始

1. **克隆仓库**  
   ```bash
   git clone https://github.com/aspartameer/ICMS.git
   cd ICMS
   ```
安装运行环境
Windows 10/11（WinForms 仅支持 Windows）  
.NET 8 SDK  
Access Database Engine  

双击 WBGLXT.csproj → Visual Studio 2022+ 启动 → F5 即可运行。  
默认登录
用户名	密码	门店编号  
1001	1234	001  
### 📁 项目结构
  ```bash
  WBGLXT/
  ├── WBGLXT.csproj          // 项目文件（双击打开）
  ├── Program.cs             // 入口
  ├── WBGLXT.accdb           // 数据库（单文件）
  ├── Forms/                 // 所有窗体（顾客|员工|VIP|机位）
  └── README.md              // 本文件
  ```
### ⚠️ 常见问题
表格
报错提示	一键解决
“找不到 .accdb” ->	确认数据库文件与 exe 同目录  
“未注册 OLEDB 提供程序” -> 安装 Access Database Engine  
Linux/Mac 无法运行 ->	WinForms 仅支持 Windows
<p align="center">
  <b>⭐ 如果帮到了你，记得点颗 Star ！</b>
</p>
