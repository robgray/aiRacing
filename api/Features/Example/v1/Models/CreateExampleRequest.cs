namespace Ragged.AiRacing.Api.Features.Example.v1.Models;

using System;
using System.ComponentModel.DataAnnotations;

public class CreateExampleRequest
{
    [Required]
    public Guid Id { get; set; }
    
    [Required]
    public string? Name { get; set; }
}