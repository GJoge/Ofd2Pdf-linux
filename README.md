# Ofd2Pdf

> 本项目是基于 [taurusxin/Ofd2Pdf](https://github.com/taurusxin/Ofd2Pdf) 的再开发版本，移除 Windows GUI 部分，专注于 Linux 命令行工具。

Convert OFD files to PDF files on Ubuntu/Linux.

在 Ubuntu/Linux 下将 OFD 文件转换为 PDF 文件。

## 功能特性

- OFD 转 PDF 格式转换
- 支持批量转换多个文件
- 自包含可执行文件，无需安装 .NET 运行时
- 支持中文字体（发票等文档）

## 快速开始

```bash
# 1. 下载最新版本
wget https://github.com/GJoge/Ofd2Pdf/releases/latest/download/ofd2pdf
chmod +x ofd2pdf

# 2. 安装依赖
sudo apt-get update && sudo apt-get install -y libgdiplus fontconfig

# 3. 转换文件
./ofd2pdf invoice.ofd
```

输出文件：`invoice.pdf`

---

## 安装方法

### 方法一：直接使用 Release（推荐）

适合普通用户，无需编译，下载即可使用。

**1. 下载预编译版本**

```bash
# 下载最新版本
wget https://github.com/GJoge/Ofd2Pdf/releases/latest/download/ofd2pdf

# 添加执行权限
chmod +x ofd2pdf

# 移动到系统 PATH（可选，方便全局使用）
sudo mv ofd2pdf /usr/local/bin/
```

**2. 安装系统依赖**

```bash
sudo apt-get update
sudo apt-get install -y libgdiplus fontconfig
```

**3. 安装中文字体**（处理发票必需）

参见下方"中文字体"章节，从 Windows 复制或自行下载字体安装。

---

### 方法二：手动编译安装

适合开发者或需要自定义的用户。

**前置要求：**
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Linux 系统（Ubuntu/Debian 推荐）

**1. 克隆仓库**

```bash
git clone https://github.com/GJoge/Ofd2Pdf.git
cd Ofd2Pdf
```

**2. 安装系统依赖**

```bash
sudo apt-get update
sudo apt-get install -y libgdiplus fontconfig
```

**3. 编译项目**

```bash
# 编译（框架依赖版本，需要系统安装 .NET 8 运行时）
dotnet build Ofd2Pdf.Cli/Ofd2Pdf.Cli.csproj -c Release

# 或者发布自包含版本（推荐，无需 .NET 运行时）
dotnet publish Ofd2Pdf.Cli/Ofd2Pdf.Cli.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -o ./publish

# 复制到 PATH
cp ./publish/Ofd2Pdf.Cli /usr/local/bin/ofd2pdf
chmod +x /usr/local/bin/ofd2pdf
```

**4. 安装中文字体**

参见下方"中文字体"章节。

---

### 方法三：Docker 运行（可选）

如果你已经安装了 Docker，可以使用容器版本。

**1. 下载预编译版本并构建镜像**

```bash
# 下载最新版本
wget https://github.com/GJoge/Ofd2Pdf/releases/latest/download/ofd2pdf
chmod +x ofd2pdf

# 构建 Docker 镜像
docker build -t ofd2pdf .
```

**2. 转换文件**

```bash
# 转换当前目录下的文件
docker run --rm -v $(pwd):/work ofd2pdf document.ofd

# 转换指定目录的文件
docker run --rm -v /path/to/ofd/files:/work ofd2pdf invoice.ofd
```

**注意：** Docker 版本默认不包含中文字体，如需处理发票，请挂载字体目录：

```bash
docker run --rm \
  -v $(pwd):/work \
  -v /usr/local/share/fonts/custom:/usr/local/share/fonts/custom:ro \
  -e FONTCONFIG_PATH=/usr/local/share/fonts/custom \
  ofd2pdf invoice.ofd
```

---

## 使用方法

```bash
# 转换单个文件
./ofd2pdf invoice.ofd

# 转换多个文件
./ofd2pdf doc1.ofd doc2.ofd doc3.ofd

# 如果已安装到 PATH，可直接使用
ofd2pdf invoice.ofd
```

输出 PDF 文件与输入 OFD 文件同名，仅扩展名改为 `.pdf`。

## 系统要求

### 必需依赖

```bash
sudo apt-get update
sudo apt-get install -y libgdiplus fontconfig
```

### 中文字体（发票必需）

由于字体文件较大，项目不再包含字体文件。请根据以下清单自行安装所需字体：

#### 必需字体清单（发票）

| 字体文件名 | 字体名称 | 用途说明 |
|-----------|---------|---------|
| `SIMSUN.ttf` | 宋体 | 发票正文、表格内容 |
| `simhei.ttf` | 黑体 | 标题、加粗文字 |
| `simkai.ttf` | 楷体 | 签名、手写体区域 |
| `simfang.ttf` | 仿宋 | 特定格式文本 |
| `msyh.ttc` | 微软雅黑 | 现代UI文字显示 |
| `msyhbd.ttc` | 微软雅黑 Bold | 加粗标题 |
| `stzhongs.ttf` | 华文宋体 | 中文宋体备选 |
| `方正小标宋简体.ttf` | 方正小标宋简体 | 发票抬头常用字体 |
| `方正小标宋_GBK.ttf` | 方正小标宋 GBK | 发票抬头（GBK编码）|
| `仿宋_GB2312.ttf` | 仿宋_GB2312 | 政府机关公文格式 |
| `楷体_GB2312.ttf` | 楷体_GB2312 | 公文签名区域 |

#### 英文字体（可选）

| 字体文件名 | 字体名称 | 用途说明 |
|-----------|---------|---------|
| `arial.ttf` | Arial | 英文内容 |
| `arialbd.ttf` | Arial Bold | 英文加粗 |
| `times.ttf` | Times New Roman | 英文正式文档 |
| `cour.ttf` | Courier New | 等宽字体（金额数字）|
| `wingdings.ttf` | Wingdings | 特殊符号 |

#### 字体安装方法

**方法一：从 Windows 系统复制**
```bash
# 从 Windows 系统的 C:\Windows\Fonts 目录复制所需字体文件到 Linux
sudo mkdir -p /usr/local/share/fonts/custom
sudo cp /path/to/windows/fonts/*.ttf /usr/local/share/fonts/custom/
sudo cp /path/to/windows/fonts/*.ttc /usr/local/share/fonts/custom/
sudo fc-cache -fv
```

**方法二：手动下载安装**
1. 在网上搜索并下载上述字体文件
2. 将字体文件放入 `/usr/local/share/fonts/custom/` 目录
3. 执行 `sudo fc-cache -fv` 刷新字体缓存

**验证字体安装：**
```bash
fc-list :lang=zh | grep -i "宋体\|黑体\|楷体"
```

## 卸载

如果使用 Release 版本直接安装：

```bash
# 从 PATH 移除
sudo rm /usr/local/bin/ofd2pdf

# 可选：删除字体（如果不再需要）
sudo rm -rf /usr/local/share/fonts/custom/
sudo fc-cache -fv
```

如果使用手动编译版本：

```bash
# 删除编译输出
rm -rf Ofd2Pdf/

# 从 PATH 移除
sudo rm /usr/local/bin/ofd2pdf
```

## 技术说明

- 基于 .NET 8 构建
- 使用 Spire.PDF 进行 OFD 到 PDF 的转换

## 限制

- Spire.PDF 免费版限制：最多 10 页文档

## 许可证

详见 [LICENSE](LICENSE)

本项目采用 MIT 许可证。

- **修改版本**: Copyright (c) 2026 GJoge (https://github.com/GJoge)
- **原项目**: Copyright (c) 2024 TaurusXin (https://github.com/taurusxin)

原项目地址：https://github.com/taurusxin/Ofd2Pdf
