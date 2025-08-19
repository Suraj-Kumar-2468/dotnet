using System.ComponentModel.DataAnnotations;

namespace mynewapi.Models
{
    public class Mongodriver
    {
        [Required] public string? ConnectionString { get; set; }
        [Required] public string? DatabaseName     { get; set; }
        [Required] public string? CollectionName   { get; set; }
    }
}