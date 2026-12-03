export type Severity = 'Sev1' | 'Sev2' | 'Sev3' | 'Sev4';
export const SEVERITIES: readonly Severity[] = ['Sev1', 'Sev2', 'Sev3', 'Sev4'];

export type IncidentStatus =
  | 'Declared'
  | 'Investigating'
  | 'Identified'
  | 'Mitigating'
  | 'Monitoring'
  | 'Resolved'
  | 'Closed';

export type ParticipantRole = 'Commander' | 'CommsLead' | 'Responder';
export type ActionItemStatus = 'Open' | 'InProgress' | 'Done';
export type TimelineEntryType =
  | 'Declared'
  | 'StatusChanged'
  | 'SeverityChanged'
  | 'RoleChanged'
  | 'Note'
  | 'UpdatePosted'
  | 'ActionItemChanged';

export interface Service {
  id: string;
  name: string;
  description: string | null;
  ownerUserId: string | null;
  isActive: boolean;
}

export interface IncidentSummary {
  id: string;
  number: string;
  title: string;
  severity: Severity;
  status: IncidentStatus;
  declaredAtUtc: string;
}

export interface Incident extends IncidentSummary {
  summary: string | null;
  resolvedAtUtc: string | null;
  closedAtUtc: string | null;
  version: number;
  serviceIds: string[];
  nextStatuses: IncidentStatus[];
}

export interface DeclareIncidentRequest {
  title: string;
  summary?: string;
  severity: Severity;
  serviceIds: string[];
}

export interface IncidentFilter {
  status?: IncidentStatus;
  severity?: Severity;
  serviceId?: string;
  search?: string;
}

export interface Participant {
  id: string;
  userId: string;
  role: ParticipantRole;
  joinedAtUtc: string;
  leftAtUtc: string | null;
}

export interface TimelineEntry {
  id: string;
  type: TimelineEntryType;
  message: string;
  actorUserId: string | null;
  createdAtUtc: string;
}

export interface StatusUpdate {
  id: string;
  message: string;
  authorUserId: string;
  createdAtUtc: string;
}

export interface ActionItem {
  id: string;
  title: string;
  assigneeUserId: string | null;
  dueAtUtc: string | null;
  status: ActionItemStatus;
  completedAtUtc: string | null;
}

export interface Postmortem {
  incidentId: string;
  summary: string;
  rootCause: string;
  impact: string;
  lessonsLearned: string;
  isPublished: boolean;
  updatedAtUtc: string;
}

export interface Dashboard {
  openIncidents: number;
  openBySeverity: Partial<Record<Severity, number>>;
  mttrMinutesLast30Days: number | null;
  overdueActionItems: number;
}
