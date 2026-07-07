// 全局 using：Application 层通用命名空间。
// 集中在此声明，避免在每个 Command/Handler 文件里重复写 using。

global using CleanArch.Ddd.Application.Common;
global using CleanArch.Ddd.Domain.Abstractions;
global using CleanArch.Ddd.Domain.Repositories;
global using MediatR;
global using Microsoft.Extensions.Logging;
