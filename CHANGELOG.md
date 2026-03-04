# 更新日志

## [1.0.0] - 2026-03-03

### 新增
- 初始版本发布
- 支持 OFD 转 PDF 格式转换
- 支持批量转换多个文件
- 自包含可执行文件，无需安装 .NET 运行时
- 支持中文字体（发票等文档）

### 变更
- 基于 [Ofd2Pdf](https://github.com/taurusxin/Ofd2Pdf) 移除 Windows GUI，专注于 Linux 命令行工具
- 使用 .NET 8 构建

### 依赖
- .NET 8
- Spire.PDF 12.2.14
