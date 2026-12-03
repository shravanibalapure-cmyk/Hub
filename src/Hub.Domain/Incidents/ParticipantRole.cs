namespace Hub.Domain.Incidents;

/// <summary>Per-incident role. Exactly one active Commander per incident.</summary>
public enum ParticipantRole { Commander, CommsLead, Responder }
