namespace Modules.Product.Application.Contract.DTOs.Products.Create;
using SharedKernel.Models;

/// <summary>
/// تصویر گالری محصول
/// </summary>
public class CreateProductGalleryRequestDto 
{


    /// <summary>
    /// اولویت نمایش تصویر در گالری
    /// </summary>
    public int DisplayPriority { get; set; }

    /// <summary>
    /// نام فایل تصویر
    /// </summary>
    public FileReference? Image { get; set; }
}
