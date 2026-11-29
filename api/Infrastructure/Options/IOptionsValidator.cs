namespace Ragged.AiRacing.Api.Infrastructure.Options;

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;

public interface IOptionsValidator
{
	IEnumerable<(Type optionsType, ValidateOptionsResult validateResult)> Validate();
}