namespace EventManager.Web.Components.Features.Event.Enums;

using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter<LocationType>))]
public enum LocationType
{
    Physical,
    Virtual
}