using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Settings.Application.Contract.DTOs.Footer;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Application.Contract.UseCase.Footer.Queries;

namespace Modules.Settings.Application.UseCase.Footer.Queries;

public sealed class GetFooterSettingsQueryHandler(
    IFooterSettingsQueryRepository queryRepository)
    : IQueryHandler<GetFooterSettingsQuery, FooterSettingsDto>
{
    public async Task<Result<FooterSettingsDto>> Handle(
        GetFooterSettingsQuery query,
        CancellationToken cancellationToken)
    {
        var settings = await queryRepository.GetAsync(
            query.IncludeInactive,
            cancellationToken);

        if (settings is null)
            return Result<FooterSettingsDto>.NotFound("تنظیمات فوتر ثبت نشده است.");

        return Result.Success(settings);
    }
}
