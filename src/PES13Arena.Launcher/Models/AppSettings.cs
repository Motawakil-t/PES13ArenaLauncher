using System.Runtime.Serialization;

namespace PES13Arena.Launcher.Models;

[DataContract]
public sealed class AppSettings
{
    [DataMember(Order = 1)]
    public string Theme { get; set; } = "Dark";
    [DataMember(Order = 2)]
    public string Language { get; set; } = "Dari";
    [DataMember(Order = 3, EmitDefaultValue = false)]
    public string? GamePath { get; set; }
    [DataMember(Order = 4)]
    public bool ReduceEffects { get; set; }
}
