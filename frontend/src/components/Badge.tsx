import type { ContractStatus } from '../api/client'
import { contractStatusLabels } from '../labels'

type Tone = 'neutral' | 'danger' | 'warning' | 'success'

export function Badge({ tone, children }: { tone: Tone; children: string }) {
  return <span className={`badge ${tone}`}>{children}</span>
}

const contractStatusTones: Record<ContractStatus, Tone> = {
  Draft: 'neutral',
  PendingApproval: 'warning',
  Active: 'success',
  Ended: 'neutral',
}

export function ContractStatusBadge({ status }: { status: ContractStatus }) {
  return <Badge tone={contractStatusTones[status]}>{contractStatusLabels[status]}</Badge>
}

function formatDays(days: number): string {
  return days === 1 ? '1 day' : `${days} days`
}

export function ValidityBadge({ daysRemaining }: { daysRemaining: number }) {
  if (daysRemaining < 0) {
    return <Badge tone="danger">{`Expired ${formatDays(-daysRemaining)} ago`}</Badge>
  }
  if (daysRemaining === 0) {
    return <Badge tone="warning">Expires today</Badge>
  }
  if (daysRemaining > 90) {
    return <Badge tone="neutral">Valid</Badge>
  }
  return <Badge tone={daysRemaining <= 30 ? 'warning' : 'neutral'}>{`${formatDays(daysRemaining)} left`}</Badge>
}
