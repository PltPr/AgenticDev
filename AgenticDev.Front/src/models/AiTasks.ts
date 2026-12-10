export interface AiTask {
  id: string;
  description: string;
  projectPath: string;
  status: AiTaskStatus;
  plan?: string;
  createdAt: string;
  plannedCompletedAt?: string;
  developerSummary?: string;
  developerChanges?: string;
  developerCompletedAt?: string;
  reviewApproved?: boolean;
  isBuildSuccess?: boolean;
  reviewSummary?: string;
  reviewIssues?: string;
  reviewedAt?: string;
}

export interface CreateTaskRequest {
  description: string;
  projectPath: string;
}
export enum AiTaskStatus {
  Pending = 0,
  Planning = 1,
  AwaitingApproval = 2,
  Rejected = 3,
  Developing = 4,
  Reviewing = 5,
  Completed = 6,
  Failed = 7,
}

export interface ProjectTask {
  id: string;
  description: string;
  status: number;
  createdAt: string;
}

export interface Project {
  projectPath: string;
  tasks: ProjectTask[];
}
