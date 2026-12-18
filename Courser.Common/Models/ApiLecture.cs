using System.Text.Json.Serialization;

namespace Courser.Common.Models;

public class ApiLecture
{
  [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }
  [JsonPropertyName("site")]
    public required string Site { get; init; }
  [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }
  [JsonPropertyName("endTime")]
    public required DateTimeOffset EndTime { get; init; }
  [JsonPropertyName("name")]
    public required string Name { get; init; }
  [JsonPropertyName("type")]
    public required string Type { get; init; } // PRESENCE/ONLINE
  [JsonPropertyName("lecturer")]
    public required string Lecturer { get; init; }
  [JsonPropertyName("rooms")]
    public required string[] Rooms { get; init; }
  [JsonPropertyName("course")]
    public required string Course { get; init; }
  [JsonPropertyName("id")]
    public required int Id { get; init; }
  [JsonPropertyName("raplaReservationId")]
    public required Guid RaplaReservationId { get; init; }
  [JsonPropertyName("raplaAppointmentId")]
    public required Guid RaplaAppointmentId { get; init; }
  [JsonPropertyName("raplaKind")]
    public required string RaplaKind { get; init; }
  [JsonPropertyName("eventNr")]
    public string? EventNr { get; init; } // Used when RaplaKind="Pruefung"
  [JsonPropertyName("moduleCode")]
    public string? ModuleCode { get; init; } // Used when RaplaKind="Pruefung"
  [JsonPropertyName("cancelled")]
    public bool Cancelled { get; init; }
  [JsonPropertyName("unreleased")]
    public bool Unreleased { get; init; }
}


/*
{
    "date": "2026-12-09T23:00:00.000Z",
    "site": "MA",
    "startTime": "2026-12-10T07:30:00.000Z",
    "endTime": "2026-12-10T11:45:00.000Z",
    "name": "Mathematik I",
    "type": "PRESENCE",
    "lecturer": "",
    "rooms": [
      "136.1B VL-Raum Unterrichtsraum"
    ],
    "course": "MA-TINF26IT",
    "id": 2317955,
    "raplaReservationId": "e0248e27-849b-4a58-86eb-d8d275dd4925",
    "raplaAppointmentId": "a51852d4-8c60-4893-aedc-5aadc6907d18",
    "raplaKind": "Lehrveranstaltung",
    "eventNr": null,
    "moduleCode": null,
    "cancelled": false,
    "unreleased": false
  },
  {
    "date": "2026-12-11T23:00:00.000Z",
    "site": "MA",
    "startTime": "2026-12-12T09:00:00.000Z",
    "endTime": "2026-12-12T10:00:00.000Z",
    "name": "Klausur Physik (60 min)",
    "type": "PRESENCE",
    "lecturer": "",
    "rooms": [
      "E 001 Hörsaal Audimax/ SV Auditorium"
    ],
    "course": "MA-TINF26IT",
    "id": 2368114,
    "raplaReservationId": "e9d72786-546c-4d37-8497-9049a964271a",
    "raplaAppointmentId": "a20646e2-6c00-4678-90a9-af721d150541",
    "raplaKind": "Pruefung",
    "eventNr": null,
    "moduleCode": null,
    "cancelled": false,
    "unreleased": false
  }
*/
