
using SharedKernel.Base;
using SharedKernel.Models;

namespace Modules.Product.Application.Contract.DTOs.Products.Create;

public class CreateProductRequestDto
{
    /// <summary>
    /// نام محصول
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// کد محصول
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// قیمت محصول
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// توضیحات کوتاه محصول
    /// </summary>
    public string? ShortDescription { get; set; }

    /// <summary>
    /// توضیحات کامل محصول
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// تصویر اصلی محصول
    /// </summary>
    public FileReference? Image { get; set; }



    /// <summary>
    /// دسته‌بندی‌های انتخاب شده محصول
    /// </summary>
    public List<CreateProductGalleryRequestDto> ProductGalleries { get; set; } = [];
    public List<CreateProductSelectedFeaturesRequestDto> ProductFeatures { get; set; } = [];
    public List<int> ColorsIds { get; set; } = [];
    public List<int> CategoriesIds { get; set; } = [];
    public List<int> BrandsIds { get; set; } = [];
    //public List<int> DiscountsIds { get; set; } = [];
}
