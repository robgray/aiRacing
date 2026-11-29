namespace Ragged.AiRacing.Api.Infrastructure.Mediator;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Ragged.AiRacing.Core.Infrastructure.Mediator;

public class TranslateResultToActionResultAttribute : ActionFilterAttribute
{
	public override void OnActionExecuted(ActionExecutedContext context)
	{
		if (!((context.Result as ObjectResult)?.Value is IResult result)) return;

		if (!(context.Controller is ControllerBase controller)) return;

		context.Result = controller.ToActionResult(result);
	}
}