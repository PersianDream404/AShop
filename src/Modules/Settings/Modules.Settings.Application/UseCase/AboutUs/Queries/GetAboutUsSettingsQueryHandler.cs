using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Settings.Application.Contract.DTOs.AboutUs;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Application.Contract.UseCase.AboutUs.Queries;

namespace Modules.Settings.Application.UseCase.AboutUs.Queries;

public sealed class GetAboutUsSettingsQueryHandler(
    IAboutUsSettingsQueryRepository queryRepository)
    : IQueryHandler<GetAboutUsSettingsQuery, AboutUsSettingsDto>
{
    public async Task<Result<AboutUsSettingsDto>> Handle(
        GetAboutUsSettingsQuery query,
        CancellationToken cancellationToken)
    {
        var settings = await queryRepository.GetAsync(cancellationToken);

        return settings is null
            ? Result<AboutUsSettingsDto>.NotFound("اطلاعات صفحه درباره ما ثبت نشده است.")
            : Result.Success(settings);
    }
}
