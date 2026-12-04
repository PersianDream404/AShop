using Framwork.PagedList;
using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel.Models;

namespace Modules.Product.Application.Contract.DTOs.Categorys.GetAll;

public class GetAllCategoryRequestDto : PagedParamData
{
    public string? Q { get; set; }
}
public class GetAllCategoryResponseDto
{

    public long Id { get; set; }
    /// <summary>
    /// شناسه دسته‌بندی والد
    /// </summary>
    public long? ParentId { get; set; }

    /// <summary>
    /// عنوان دسته‌بندی
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// تصویر دسته‌بندی
    /// </summary>
    public FileReference? Image { get; set; }

    /// <summary>
    /// نام مورد استفاده در آدرس URL
    /// </summary>
    public string UrlName { get; set; } = null!;

    /// <summary>
    /// آیکون دسته‌بندی
    /// </summary>
    public string? Icon { get; set; }

    public bool Status { get; set; }
}
