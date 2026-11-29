namespace Ragged.AiRacing.Api.Features.Example.v1.Models;

using System;
using System.ComponentModel.DataAnnotations;

public class UpdateExampleRequest
{
    [Required]
    public required Guid ExampleId { get; set; }
    
    [Required]
    public required string Name { get; set; }
}