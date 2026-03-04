# 中文字体清单

本项目处理 OFD 发票文件转换为 PDF 时需要以下中文字体支持。由于字体文件较大，请按需自行安装。

## 发票必需字体

### 基础中文字体

| 序号 | 文件名 | 字体名 | 用途 | 优先级 |
|-----|--------|-------|------|-------|
| 1 | `SIMSUN.ttf` | 宋体 (SimSun) | 发票正文、表格数字 | 必需 |
| 2 | `simhei.ttf` | 黑体 (SimHei) | 标题、强调文字 | 必需 |
| 3 | `simkai.ttf` | 楷体 (KaiTi) | 签名、手写区域 | 推荐 |
| 4 | `simfang.ttf` | 仿宋 (FangSong) | 备注、说明文字 | 推荐 |
| 5 | `stzhongs.ttf` | 华文宋体 (STZhongSong) | 中文宋体备选 | 推荐 |

### 微软雅黑系列

| 序号 | 文件名 | 字体名 | 用途 |
|-----|--------|-------|------|
| 6 | `msyh.ttc` | 微软雅黑 | 现代UI显示 |
| 7 | `msyhbd.ttc` | 微软雅黑 Bold | 粗体标题 |
| 8 | `msyhl.ttc` | 微软雅黑 Light | 细体文字 |

### 发票专用字体（重要）

| 序号 | 文件名 | 字体名 | 用途 |
|-----|--------|-------|------|
| 9 | `方正小标宋简体.ttf` | 方正小标宋简体 | **发票抬头（最常用）** |
| 10 | `方正小标宋_GBK.ttf` | 方正小标宋 GBK | 发票抬头（GBK编码） |
| 11 | `仿宋_GB2312.ttf` | 仿宋_GB2312 | 政府机关发票格式 |
| 12 | `楷体_GB2312.ttf` | 楷体_GB2312 | 发票签名区域 |

## 英文字体（可选）

| 序号 | 文件名 | 字体名 | 用途 |
|-----|--------|-------|------|
| 13 | `arial.ttf` | Arial | 英文内容 |
| 14 | `arialbd.ttf` | Arial Bold | 英文加粗 |
| 15 | `arialbi.ttf` | Arial Bold Italic | 英文斜体加粗 |
| 16 | `ariali.ttf` | Arial Italic | 英文斜体 |
| 17 | `times.ttf` | Times New Roman | 正式文档英文 |
| 18 | `timesbd.ttf` | Times New Roman Bold | 英文标题 |
| 19 | `cour.ttf` | Courier New | 等宽字体（金额对齐） |
| 20 | `wingdings.ttf` | Wingdings | 特殊符号 |
| 21 | `Wingdings 2.ttf` | Wingdings 2 | 特殊符号 |

## 获取字体的途径

### 方法一：从 Windows 系统复制（推荐）

如果你有一台 Windows 电脑，可以直接从 `C:\Windows\Fonts` 目录复制所需字体：

```bash
# 在 Windows 上打包字体
# 复制以下文件到U盘或共享文件夹：
# - simsun.ttc 或 SIMSUN.ttf
# - simhei.ttf
# - simkai.ttf
# - simfang.ttf
# - msyh.ttc, msyhbd.ttc
# - 方正相关字体

# 在 Linux 上安装
sudo mkdir -p /usr/local/share/fonts/custom
sudo cp /mnt/windows/fonts/*.ttf /usr/local/share/fonts/custom/
sudo cp /mnt/windows/fonts/*.ttc /usr/local/share/fonts/custom/
sudo fc-cache -fv
```

### 方法二：在线下载

部分字体可在以下网站下载：

- **Google Fonts**: https://fonts.google.com (Noto Sans CJK 系列)
- **Adobe Fonts**: https://fonts.adobe.com (Source Han Sans)
- **方正字体**: 方正字库官网或授权渠道

**注意**：方正字体需要购买授权，请确保合法使用。

### 方法三：使用替代字体

如果无法获取某些字体，可以使用开源替代方案：

| 原字体 | 开源替代 | 下载地址 |
|-------|---------|---------|
| 宋体 | Noto Serif CJK SC | Google Fonts |
| 黑体 | Noto Sans CJK SC | Google Fonts |
| 楷体 | AR PL UKai | 系统仓库 |
| 仿宋 | AR PL UMing | 系统仓库 |

安装开源字体：
```bash
sudo apt-get install fonts-noto-cjk fonts-arphic-uming fonts-arphic-ukai
```

## 验证字体安装

```bash
# 查看已安装的中文字体
fc-list :lang=zh

# 查看特定字体
fc-list | grep -i "simsun\|宋体"
fc-list | grep -i "simhei\|黑体"

# 刷新字体缓存
sudo fc-cache -fv
```

## 字体文件大小参考

| 字体 | 大约大小 |
|-----|---------|
| SIMSUN.ttf | ~10 MB |
| msyh.ttc | ~20 MB |
| 方正小标宋_GBK.ttf | ~14 MB |
| 全部字体合计 | ~120 MB |

## 最小字体集（仅基础功能）

如果只需要基本功能，最少安装以下字体：

1. `SIMSUN.ttf` - 宋体（必需）
2. `simhei.ttf` - 黑体（必需）

安装命令：
```bash
sudo mkdir -p /usr/local/share/fonts/custom
sudo cp SIMSUN.ttf simhei.ttf /usr/local/share/fonts/custom/
sudo fc-cache -fv
```

**注意**：最小字体集可能无法完美显示某些发票格式，建议至少安装"发票必需字体"列表中的字体。

## 许可证说明

- **Windows 字体**（宋体、黑体等）：Microsoft 版权，仅限个人使用
- **方正字体**：需要购买商业授权
- **Noto CJK**：SIL Open Font License，可免费商用
- **AR PL 字体**：开源字体，可自由使用

请确保您使用的字体符合相应许可证要求。
