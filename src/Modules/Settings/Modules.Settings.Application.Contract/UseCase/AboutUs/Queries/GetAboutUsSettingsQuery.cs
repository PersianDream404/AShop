using Framwork.Bus.Query;
using Modules.Settings.Application.Contract.DTOs.AboutUs;

namespace Modules.Settings.Application.Contract.UseCase.AboutUs.Queries;

public sealed record GetAboutUsSettingsQuery : IQuery<AboutUsSettingsDto>;
