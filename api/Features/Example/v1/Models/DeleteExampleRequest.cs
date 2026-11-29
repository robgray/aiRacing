namespace Ragged.AiRacing.Api.Features.Example.v1.Models;

using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

public class DeleteExampleRequest
{
    [FromRoute]
    [Required]
    public Guid ExampleId { get; set; }
}