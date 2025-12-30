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

## ✨ 特性

| 模块 | 功能 |
| ---- | ---- |
| 🔐 登录 | 员工账号 + 门店编号双因子认证 |
| 👤 顾客 | 增删改查、分页浏览、多条件组合查询 |
| 🧑‍💼 员工 | 信息维护、一键保存 |
| 🏆 VIP | 等级、余额管理 |
| 🖥️ 机器 | 区域（A/B/C）+ 占用状态实时显示 |
| ⬆️ 上机 | 身份证校验 → 分配空闲机位 |
| ⬇️ 下机 | 自动结算时长并写入日志 |
| 🗃️ 数据库 | 单文件 `.accdb`，零配置部署 |

---

## 🚀 快速开始

### 1) 绿色运行
1. 下载 [最新 Release](https://github.com/YOUR_NAME/WBGLXT/releases)
2. 解压后双击 `WBGLXT.exe`
3. 同目录放置 `WBGLXT.accdb` 即可运行

### 2) 源码编译
```bash
git clone https://github.com/YOUR_NAME/WBGLXT.git
cd WBGLXT
dotnet build -c Release
dotnet run --project WBGLXT
需 .NET 8.0 SDK + Access Database Engine