import client from "./client";
import type { AiTask, CreateTaskRequest, Project } from "../models/AiTasks";

export const tasksApi = {
  getById: async (id: string): Promise<AiTask> => {
    const response = await client.get<AiTask>(`/Task/${id}`);
    return response.data;
  },

  create: async (request: CreateTaskRequest): Promise<AiTask> => {
    const response = await client.post<AiTask>("/Task", request);
    return response.data;
  },

  approvePlan: async (id: string): Promise<void> => {
    await client.post(`/Task/${id}/approve`);
  },

  rejectPlan: async (id: string): Promise<void> => {
    await client.post(`/Task/${id}/reject`);
  },

  getProjects: async (): Promise<Project[]> => {
    const response = await client.get<Project[]>("/Task/projects");
    return response.data;
  },
};

export default tasksApi;
