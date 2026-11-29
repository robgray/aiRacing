namespace Ragged.AiRacing.Core.Infrastructure.KeyVault;

using System.ComponentModel.DataAnnotations;

public class KeyVaultOptions
{
    public static string Key => "KeyVault";
    
    [Required]   
    public required string StorageEncryptionKeyName { get; set; }
    
    [Required]  
    public required string KeyVaultName { get; set; }
}