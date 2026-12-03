using Framwork.Bus.Query;
using Modules.Settings.Application.Contract.DTOs.General;

namespace Modules.Settings.Application.Contract.UseCase.General.Queries;

public sealed record GetGeneralSettingsQuery : IQuery<GeneralSettingsDto>;
