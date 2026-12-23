import type { AssignmentRole, CertificateType, ContractStatus, HazardClass } from './api/client'

export const hazardClassLabels: Record<HazardClass, string> = {
  LowHazard: 'Low hazard',
  Hazardous: 'Hazardous',
  VeryHazardous: 'Very hazardous',
}

export const contractStatusLabels: Record<ContractStatus, string> = {
  Draft: 'Draft',
  PendingApproval: 'Pending approval',
  Active: 'Active',
  Ended: 'Ended',
}

export const assignmentRoleLabels: Record<AssignmentRole, string> = {
  SafetySpecialist: 'Safety specialist',
  OccupationalPhysician: 'Occupational physician',
  OtherHealthPersonnel: 'Other health personnel',
}

export const certificateTypeLabels: Record<CertificateType, string> = {
  OccupationalPhysician: 'Occupational physician',
  SafetySpecialist: 'Safety specialist',
  OtherHealthPersonnel: 'Other health personnel',
}

export function toOptions(labels: Record<string, string>) {
  return Object.entries(labels).map(([value, label]) => ({ value, label }))
}
