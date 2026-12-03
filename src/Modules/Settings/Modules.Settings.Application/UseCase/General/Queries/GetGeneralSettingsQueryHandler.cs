using Ardalis.Result;
using Framwork.Bus.Query;
using Modules.Settings.Application.Contract.DTOs.General;
using Modules.Settings.Application.Contract.Interface;
using Modules.Settings.Application.Contract.UseCase.General.Queries;

namespace Modules.Settings.Application.UseCase.General.Queries;

public sealed class GetGeneralSettingsQueryHandler(
    IGeneralSettingsQueryRepository queryRepository)
    : IQueryHandler<GetGeneralSettingsQuery, GeneralSettingsDto>
{
    public async Task<Result<GeneralSettingsDto>> Handle(
        GetGeneralSettingsQuery query,
        CancellationToken cancellationToken)
    {
        var settings = await queryRepository.GetAsync(cancellationToken);

        return settings is null
            ? Result<GeneralSettingsDto>.NotFound("تنظیمات عمومی سایت ثبت نشده است.")
            : Result.Success(settings);
    }
}
